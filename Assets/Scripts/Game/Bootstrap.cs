
using UnityEngine;
using UnityEngine.SceneManagement;

public class Bootstrap : MonoBehaviour
{
    [SerializeField] private EconomyConfig economyConfig;

    // Analytics consent: false by default.
    [SerializeField] private bool analyticsConsentGranted = false;

    async void Awake()
    {
        DontDestroyOnLoad(gameObject);
        Application.targetFrameRate = 30;

        // Initialize local saving and settings
        Services.Save = new PlayerPrefsSaveService();
        Services.Settings = new PlayerPrefsSettingsService();
        Services.Haptics = new AndroidHapticsService();

        #if UNITY_ANDROID && !UNITY_EDITOR
            Services.Ads = new AdMobAdsService();
        #else
            Services.Ads = new DummyAdsService();
        #endif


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
            // Initialize Analytics after UGS
            Services.Analytics = new UnityAnalyticsService();

            Services.Analytics.Initialize();
            Services.Analytics.SetConsent(analyticsConsentGranted);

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

    private float nextSync;
    private bool syncing;



    private async void Update()
    {
        if (syncing || Ugs.Busy || Time.unscaledTime < nextSync)
            return;

        nextSync = Time.unscaledTime + 15f;

        var save = Services.Save as CloudSaveGameService;

        if (save == null)
            return;

        syncing = true;

        try
        {
            if (save.CloudReady)
                await save.FlushAsync();
            else
                await save.LoadAsync();
        }
        finally
        {
            syncing = false;
        }
    }



    private void OnApplicationPause(bool paused)
    {
        if (paused)
        {
            SaveProgress("Application paused");
        }
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            SaveProgress("Application lost focus");
        }
    }

    private void OnApplicationQuit()
    {
        SaveProgress("Application quitting");
    }

    private void SaveProgress(string reason)
    {
        // Save local progress immediately.
        PlayerPrefs.Save();

        Debug.Log("Progress saved: " + reason);

        // Also attempt to synchronize with Cloud Save.
        var cloudSave = Services.Save as CloudSaveGameService;

        if (cloudSave != null && cloudSave.CloudReady)
        {
            _ = cloudSave.FlushAsync();
        }
    }

}
