
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Unity.Services.CloudSave;
using Unity.Services.CloudSave.Models;

public class CloudSaveGameService : ISaveService{
    private readonly Dictionary<string, int> data =
        new Dictionary<string, int>();

    private readonly PlayerPrefsSaveService localSave =
        new PlayerPrefsSaveService();

    private bool cloudReady = false;

    private static readonly HashSet<string> SaveKeys =
        new HashSet<string>
        {
            "coins",
            "level_reward_claimed",
            "upgrade_level",
            "Level"
        };

    public async Task LoadAsync()
    {
        // Start with local progress as the offline backup.
        foreach (string key in SaveKeys)
        {
            data[key] = localSave.GetInt(key, DefaultValue(key));
        }

        try
        {
            var cloudData =
                await Unity.Services.CloudSave.CloudSaveService.Instance.Data.Player.LoadAsync(SaveKeys);

            foreach (string key in SaveKeys)
            {
                if (cloudData.TryGetValue(key, out var item))
                {
                    data[key] = item.Value.GetAs<int>();
                    localSave.SetInt(key, data[key]);
                }
            }

            cloudReady = true;

            // Upload local values for keys not yet in the cloud.
            await SaveAllAsync();

            Debug.Log("Cloud Save loaded successfully.");
        }
        catch (Exception e)
        {
            cloudReady = false;
            Debug.LogWarning("Cloud Save unavailable. Using local progress: " + e.Message);
        }
    }

    public int GetInt(string key, int fallback = 0)
    {
        return data.TryGetValue(key, out int value)
            ? value
            : localSave.GetInt(key, fallback);
    }

    public void SetInt(string key, int value)
    {
        data[key] = value;
        localSave.SetInt(key, value);

        if (cloudReady)
        {
            _ = SaveKeyAsync(key, value);
        }
    }

    private async Task SaveKeyAsync(string key, int value)
    {
        try
        {
            await Unity.Services.CloudSave.CloudSaveService.Instance.Data.Player.SaveAsync(
                new Dictionary<string, object> { { key, value } }
            );
        }
        catch (Exception e)
        {
            Debug.LogWarning("Cloud Save failed: " + e.Message);
        }
    }

    private async Task SaveAllAsync()
    {
        var cloudValues = new Dictionary<string, object>();

        foreach (string key in SaveKeys)
        {
            cloudValues[key] = data[key];
        }

        await Unity.Services.CloudSave.CloudSaveService.Instance.Data.Player.SaveAsync(cloudValues);
    }

    private int DefaultValue(string key)
    {
        return key == "Level" ? 1 : 0;
    }
}
