using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using Unity.Services.Authentication;
using Unity.Services.CloudSave;

public class CloudSaveGameService : ISaveService
{
    private readonly PlayerPrefsSaveService localSave;
    private readonly string playerId;
    private readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
    private bool suspended;
    public bool CloudReady { get; private set; }
    private static readonly string[] Keys = { "coins", "level_reward_claimed", "upgrade_level", "Level" };
    public CloudSaveGameService()
    {
        playerId = AuthenticationService.Instance.PlayerId;
        localSave = new PlayerPrefsSaveService(playerId);
    }
    private bool OwnsSession => !suspended && AuthenticationService.Instance.IsSignedIn
        && AuthenticationService.Instance.PlayerId == playerId;
    public int GetInt(string key, int fallback = 0) => localSave.GetInt(key, fallback);
    public void SetInt(string key, int value)
    {
        localSave.SetInt(key, value);
        if (CloudReady && OwnsSession) _ = FlushAsync();
    }
    public async Task LoadAsync()
    {
        await gate.WaitAsync();
        try
        {
            if (!OwnsSession) return;
            CloudReady = false;
            var cloud = await CloudSaveService.Instance.Data.Player.LoadAsync(new HashSet<string>(Keys));
            if (!OwnsSession) return;
            foreach (string key in Keys)
            {
                if (cloud.TryGetValue(key, out var item) && !localSave.IsDirty(key))
                {
                    localSave.SetInt(key, item.Value.GetAs<int>());
                    localSave.ClearDirty(key);
                }
                else if (!cloud.ContainsKey(key) && !localSave.IsDirty(key))
                    localSave.SetInt(key, localSave.GetInt(key, key == "Level" ? 1 : 0));
            }
            await UploadDirtyAsync();
            CloudReady = true;
        }
        catch (Exception) { Debug.LogWarning("Cloud Save unavailable; progress is saved locally for this player."); }
        finally { gate.Release(); }
    }
    private async Task UploadDirtyAsync()
    {
        var snapshot = new Dictionary<string, object>();
        foreach (string key in Keys)
            if (localSave.IsDirty(key)) snapshot[key] = localSave.GetInt(key);
        if (snapshot.Count == 0 || !OwnsSession) return;
        await CloudSaveService.Instance.Data.Player.SaveAsync(snapshot);
        foreach (var pair in snapshot)
            if (localSave.GetInt(pair.Key) == (int)pair.Value) localSave.ClearDirty(pair.Key);
    }
    public async Task FlushAsync()
    {
        await gate.WaitAsync();
        try { if (OwnsSession && CloudReady) await UploadDirtyAsync(); }
        catch (Exception) { CloudReady = false; Debug.LogWarning("Cloud upload pending; local progress retained."); }
        finally { gate.Release(); }
    }
    // Stop new requests and finish any current request before changing authentication.
    public async Task SuspendAsync()
    {
        suspended = true;
        await gate.WaitAsync();
        gate.Release();
    }
    public void Resume() { suspended = false; }
}
