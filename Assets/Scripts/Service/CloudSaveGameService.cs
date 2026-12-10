
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Unity.Services.CloudSave;

public class CloudSaveGameService : ISaveService
{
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
        // Start with locally saved progress.
        foreach (string key in SaveKeys)
        {
            data[key] = localSave.GetInt(key, DefaultValue(key));
        }

        try
        {
            var cloudData =
                await Unity.Services.CloudSave.CloudSaveService.Instance
                    .Data.Player.LoadAsync(SaveKeys);

            var valuesToUpload = new Dictionary<string, object>();

            foreach (string key in SaveKeys)
            {
                bool hasCloudValue = cloudData.TryGetValue(key, out var item);
                bool hasLocalChanges = localSave.IsDirty(key);

                if (hasCloudValue && !hasLocalChanges)
                {
                    // No offline changes: use cloud progress.
                    data[key] = item.Value.GetAs<int>();
                    localSave.SetInt(key, data[key]);
                }

                // Upload local progress if it changed offline,
                // or if this key does not exist in the cloud.
                valuesToUpload[key] = data[key];
            }

            // Upload the merged progress.
            await Unity.Services.CloudSave.CloudSaveService.Instance
                .Data.Player.SaveAsync(valuesToUpload);

            // Clear dirty flags only after successful upload.
            foreach (string key in SaveKeys)
            {
                localSave.ClearDirty(key);
            }

            cloudReady = true;

            Debug.Log("Cloud Save loaded and synchronized!");
        }
        catch (Exception e)
        {
            cloudReady = false;
            Debug.LogWarning(
                "Cloud Save unavailable. Using local progress: " + e.Message
            );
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
            await Unity.Services.CloudSave.CloudSaveService.Instance
                .Data.Player.SaveAsync(
                    new Dictionary<string, object> { { key, value } }
                );

            localSave.ClearDirty(key);
        }
        catch (Exception e)
        {
            Debug.LogWarning("Cloud Save failed: " + e.Message);
        }
    }

    private int DefaultValue(string key)
    {
        return key == "Level" ? 1 : 0;
    }
}
