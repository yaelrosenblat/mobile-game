
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;

// The only script in the Bootstrap scene, the first scene in the Scene List.
public class Bootstrap : MonoBehaviour
{
    [SerializeField] private EconomyConfig economyConfig;

    async void Awake()
    {
        DontDestroyOnLoad(gameObject);
        Application.targetFrameRate = 30;

        // Initialize existing game services
        Services.Save = new PlayerPrefsSaveService();
        if (economyConfig == null)
        {
            Debug.LogError("EconomyConfig is missing in Bootstrap!");
            return;
        }

        Services.Config = new ConfigService(economyConfig);
        Debug.Log("Economy reward: " + Services.Config.Economy.coinsPerLevel);

        Services.Settings = new PlayerPrefsSettingsService();

        // Initialize Unity Gaming Services and sign in
        bool online = await Ugs.StartAsync();

        Debug.Log("UGS online: " + online);

        if (online)
        {
            var cloudSave = new CloudSaveGameService();

            await cloudSave.LoadAsync();

            Services.Save = cloudSave;
        }

        // Load the first screen after authentication attempt
        SceneManager.LoadScene("home");
    }
}
