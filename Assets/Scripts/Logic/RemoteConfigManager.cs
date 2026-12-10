
using System;
using System.Threading.Tasks;
using UnityEngine;
using Unity.Services.RemoteConfig;

public static class RemoteConfigManager
{
    public struct UserAttributes { }
    public struct AppAttributes { }

    public static async Task<bool> FetchAsync(EconomyConfig config)
    {
        if (config == null)
        {
            Debug.LogError("Remote Config: EconomyConfig is missing.");
            return false;
        }

        // Keep ScriptableObject values as defaults.
        try
        {
            await RemoteConfigService.Instance.FetchConfigsAsync(
                new UserAttributes(),
                new AppAttributes()
            );

            var remote = RemoteConfigService.Instance.appConfig;

            config.coinsPerLevel =
                remote.GetInt("coinsPerLevel", config.coinsPerLevel);

            config.dailyGift =
                remote.GetInt("dailyGift", config.dailyGift);

            config.customersPerUpgrade =
                remote.GetInt("customersPerUpgrade", config.customersPerUpgrade);

            Debug.Log("Remote Config fetched successfully!");
            Debug.Log("Coins per level: " + config.coinsPerLevel);
            Debug.Log("Daily gift: " + config.dailyGift);
            Debug.Log("Customers per upgrade: " + config.customersPerUpgrade);

            return true;
        }
        catch (Exception e)
        {
            Debug.LogWarning(
                "Remote Config unavailable. Using default values: " + e.Message
            );

            return false;
        }
    }
}
