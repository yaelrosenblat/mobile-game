
using UnityEngine;
using UnityEngine.SceneManagement;

// The only script in the Bootstrap scene, the first scene in the Scene List.
public class Bootstrap : MonoBehaviour
{
    [SerializeField] private EconomyConfig economyConfig;

    void Awake()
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

        // Load the first screen
        SceneManager.LoadScene("home");
    }
}
