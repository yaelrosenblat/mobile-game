
using UnityEngine;
using UnityEngine.SceneManagement;

public class Bootstrap : MonoBehaviour
{
    [SerializeField] private EconomyConfig economyConfig;

    private bool choosing;
    private bool granted;

    private void OnGUI()
    {
        if (!choosing) return;
        var previous = GUI.matrix;
        float scale = Mathf.Min(Screen.width / 360f, Screen.height / 260f);
        GUI.matrix = Matrix4x4.TRS(new Vector3(Screen.width / 2f, Screen.height / 2f, 0),
            Quaternion.identity, new Vector3(scale, scale, 1));
        GUI.Box(new Rect(-170, -110, 340, 220), "Optional analytics");
        var label = new GUIStyle(GUI.skin.label) { wordWrap = true, alignment = TextAnchor.MiddleCenter, fontSize = 15 };
        GUI.Label(new Rect(-152, -86, 304, 116),
            "Share gameplay, reward and experiment data with Unity Analytics for this session to help improve the game? You can play either way.", label);
        if (GUI.Button(new Rect(-151, 42, 142, 48), "No thanks")) choosing = false;
        if (GUI.Button(new Rect(9, 42, 142, 48), "Allow"))
        {
            granted = true;
            choosing = false;
        }
        GUI.matrix = previous;
    }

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

        economyConfig = Instantiate(economyConfig);
        Services.Analytics = new UnityAnalyticsService();
        choosing = true;
        while (this && choosing) await System.Threading.Tasks.Task.Yield();
        if (!this) return;
        Services.Analytics.SetConsent(granted);

        bool online = await Ugs.StartAsync();

        Debug.Log("UGS online: " + online);

        if (online)
        {
            // Initialize Analytics after UGS
            Services.Analytics.Initialize();

            // Load and synchronize player progress
            var cloudSave = new CloudSaveGameService();

            await cloudSave.LoadAsync();

            Services.Save = cloudSave;

            Services.Analytics.RecordGameStarted(Services.Save.GetInt("Level", 1), System.Guid.NewGuid().ToString("N"));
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
}
