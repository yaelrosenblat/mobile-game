using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using Unity.Services.Authentication;

public static class Ugs
{
    public static string PlayerId => UnityServices.State == ServicesInitializationState.Initialized
        && AuthenticationService.Instance.IsSignedIn ? AuthenticationService.Instance.PlayerId : "Offline";
    public static bool Busy { get; private set; }
    private static async Task InitializeAsync()
    {
        if (UnityServices.State != ServicesInitializationState.Initialized)
            await UnityServices.InitializeAsync(new InitializationOptions().SetEnvironmentName("development"));
    }
    public static async Task<bool> StartAsync()
    {
        try
        {
            await InitializeAsync();
            if (!AuthenticationService.Instance.IsSignedIn)
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
            PlayerPrefsSaveService.SelectPlayer(PlayerId, true);
            return true;
        }
        catch (Exception) { Debug.LogWarning("UGS unavailable; using local progress."); return false; }
    }
    public static async Task<string> UseAccountAsync(string username, string password, bool register)
    {
        if (Busy) return "Please wait for the current request.";
        username = (username ?? "").Trim();
        if (!System.Text.RegularExpressions.Regex.IsMatch(username, @"^[a-zA-Z0-9.@_-]{3,20}$"))
            return "Username: 3–20 letters, numbers, or . @ _ -";
        if (string.IsNullOrEmpty(password)) return "Enter a password.";
        if (register && (password.Length < 8 || password.Length > 30
            || !System.Text.RegularExpressions.Regex.IsMatch(password, "[a-z]")
            || !System.Text.RegularExpressions.Regex.IsMatch(password, "[A-Z]")
            || !System.Text.RegularExpressions.Regex.IsMatch(password, "[0-9]")
            || !System.Text.RegularExpressions.Regex.IsMatch(password, @"[^a-zA-Z0-9]")))
            return "Password: 8–30 characters, uppercase, lowercase, number and symbol.";
        Busy = true;
        var previous = Services.Save as CloudSaveGameService;
        bool switched = false;
        try
        {
            await InitializeAsync();
            var auth = AuthenticationService.Instance;
            if (previous != null) { await previous.FlushAsync(); await previous.SuspendAsync(); }
            if (register)
            {
                if (!auth.IsSignedIn && !await StartAsync()) return "Connect to the internet and try again.";
                // Link the guest; creating an unrelated player would lose their progress.
                await auth.AddUsernamePasswordAsync(username, password);
            }
            else
            {
                if (auth.IsSignedIn) auth.SignOut(); // Keep the old session token for failed-login recovery.
                await auth.SignInWithUsernamePasswordAsync(username, password);
            }
            switched = true;
            PlayerPrefsSaveService.SelectPlayer(auth.PlayerId, false);
            var save = new CloudSaveGameService();
            Services.Save = save;
            await save.LoadAsync();
            // Recreate counters and settings labels from the newly selected account.
            SceneManager.LoadScene("home");
            return save.CloudReady ? "Account ready. Progress synchronized." : "Account ready. Cloud sync pending.";
        }
        catch (RequestFailedException e)
        {
            return "Account request failed (" + e.ErrorCode + "). Check credentials, connection and the Username & Password provider.";
        }
        catch (Exception) { return "Could not finish signing in. Try again when connected."; }
        finally
        {
            if (!switched)
            {
                try
                {
                    if (UnityServices.State == ServicesInitializationState.Initialized
                        && !AuthenticationService.Instance.IsSignedIn && AuthenticationService.Instance.SessionTokenExists)
                        await AuthenticationService.Instance.SignInAnonymouslyAsync();
                }
                catch (Exception) { /* Keep the previous local save; do not create a new guest. */ }
                previous?.Resume();
            }
            Busy = false;
        }
    }
}
