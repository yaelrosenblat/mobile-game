
using UnityEngine;
using UnityEngine.SceneManagement;

public class Bootstrap : MonoBehaviour
{
    [SerializeField] private EconomyConfig economyConfig;

    async void Awake()
    {
        DontDestroyOnLoad(gameObject);
        Application.targetFrameRate = 30;

        // Initialize local saving and settings
        Services.Save = new PlayerPrefsSaveService();
        Services.Settings = new PlayerPrefsSettingsService();

        if (economyConfig == null)
        {
            Debug.LogError("EconomyConfig is missing in Bootstrap!");
            return;
        }

        // Initialize Unity Gaming Services and sign in
        bool online = await Ugs.StartAsync();

        Debug.Log("UGS online: " + online);

        if (online)
        {
            // Load and synchronize player progress
            var cloudSave = new CloudSaveGameService();

            await cloudSave.LoadAsync();

            Services.Save = cloudSave;

            // Fetch remote economy settings
            await RemoteConfigManager.FetchAsync(economyConfig);
        }

        // Initialize game configuration AFTER Remote Config
        Services.Config = new ConfigService(economyConfig);

        Debug.Log(
            "Economy reward: " +
            Services.Config.Economy.coinsPerLevel
        );

        // Load the first screen
        SceneManager.LoadScene("home");
    }
}
