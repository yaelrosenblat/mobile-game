using System;
using System.Threading;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using Unity.Services.RemoteConfig;
using UnityEngine;

public sealed class GameBackend
{
    private struct Attributes { }
    private readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
    private readonly CloudProgressSaveService save;
    private readonly EconomyConfig defaults;
    private readonly EconomyConfig economy;
    private string configPlayer;
    private float nextCloudRead;
    private float nextConfigAttempt;

    public event Action EconomyUpdated;

    public string PlayerId => save.PlayerId;
    public string Status { get; private set; } = "Saved on this device";
    public string SaveStatus => save.HasPendingChanges ? "Saved on this device · sync pending" : Status;

    public GameBackend(CloudProgressSaveService save, EconomyConfig defaults, EconomyConfig economy)
    {
        this.save = save;
        this.defaults = defaults;
        this.economy = economy;
    }

    public async Task RefreshAsync()
    {
        if (!gate.Wait(0))
            return;
        try
        {
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                Status = "Offline · saved on this device";
                nextCloudRead = 0f;
                return;
            }
            await ConnectAsync();
            await RefreshPlayerAsync();
        }
        catch (Exception ex)
        {
            Status = "Cloud unavailable · retrying";
            nextCloudRead = 0f;
            Debug.LogWarning("Grocery cloud sync: " + ex.GetType().Name);
        }
        finally { gate.Release(); }
    }

    private async Task ConnectAsync()
    {
        if (UnityServices.State != ServicesInitializationState.Initialized)
            await UnityServices.InitializeAsync(new InitializationOptions().SetEnvironmentName("development"));

        var auth = AuthenticationService.Instance;
        if (!auth.IsAuthorized)
            await auth.SignInAnonymouslyAsync();
        save.SelectPlayer(auth.PlayerId);
    }

    private Task RefreshPlayerAsync() => Task.WhenAll(SyncProgressAsync(), FetchEconomyAsync());

    private async Task SyncProgressAsync()
    {
        if (save.HasPendingChanges || Time.realtimeSinceStartup >= nextCloudRead)
        {
            await save.SynchronizeAsync();
            nextCloudRead = Time.realtimeSinceStartup + 30f;
            Status = "Cloud up to date";
        }
    }

    private async Task FetchEconomyAsync()
    {
        if (configPlayer == save.PlayerId || Time.realtimeSinceStartup < nextConfigAttempt)
            return;

        nextConfigAttempt = Time.realtimeSinceStartup + 30f;
        try
        {
            var config = await RemoteConfigService.Instance.FetchConfigsAsync(new Attributes(), new Attributes());
            economy.coinsPerLevel = Mathf.Max(0, config.GetInt("coinsPerLevel", defaults.coinsPerLevel));
            economy.dailyGift = Mathf.Max(0, config.GetInt("dailyGift", defaults.dailyGift));
            economy.upgradeBaseCost = Mathf.Max(1, config.GetInt("upgradeBaseCost", defaults.upgradeBaseCost));
            EconomyUpdated?.Invoke();
            if (config.origin == ConfigOrigin.Remote)
                configPlayer = save.PlayerId;
        }
        catch (Exception ex)
        {
            Debug.LogWarning("Grocery Remote Config: " + ex.GetType().Name);
        }
    }

    public async Task<string> UseAccountAsync(string username, string password, bool register)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            return "Enter a username and password.";
        if (Application.internetReachability == NetworkReachability.NotReachable)
            return "Connect to the internet to use an account.";

        await gate.WaitAsync();
        try
        {
            await ConnectAsync();
            var auth = AuthenticationService.Instance;
            if (register)
                await auth.AddUsernamePasswordAsync(username.Trim(), password);
            else
            {
                // Keep the previous session token in case the credentials are rejected.
                auth.SignOut();
                await auth.SignInWithUsernamePasswordAsync(username.Trim(), password);
            }
            save.SelectPlayer(auth.PlayerId);
            nextCloudRead = 0f;
            nextConfigAttempt = 0f;
            Status = "Sync pending";
            try { await RefreshPlayerAsync(); }
            catch (Exception) { return "Account connected. Cloud sync will retry."; }
            return register ? "Account created. Keep your login for a reinstall." : "Signed in.";
        }
        catch (RequestFailedException ex)
        {
            return "Account request failed (" + ex.ErrorCode + "). Check your connection and credentials.";
        }
        catch (Exception) { return "Could not connect. Try again."; }
        finally { gate.Release(); }
    }
}
