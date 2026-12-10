using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Bootstrap : MonoBehaviour
{
    [SerializeField] private EconomyConfig economyConfig;

    private IEnumerator Start()
    {
        DontDestroyOnLoad(gameObject);
        Application.targetFrameRate = 30;
        var save = new CloudProgressSaveService();
        var economy = Instantiate(economyConfig);
        Services.Save = save;
        Services.Settings = new PlayerPrefsSettingsService();
        Services.Config = new ConfigService(economy);
        Services.Backend = new GameBackend(save, economyConfig, economy);
        save.ProgressReplaced += RefreshScene;

        Task startup = Services.Backend.RefreshAsync();
        float deadline = Time.realtimeSinceStartup + 4f;
        while (!startup.IsCompleted && Time.realtimeSinceStartup < deadline)
            yield return null;
        SceneManager.LoadScene("home");

        while (true)
        {
            yield return new WaitForSecondsRealtime(4f);
            Task sync = Services.Backend.RefreshAsync();
            while (!sync.IsCompleted)
                yield return null;
        }
    }

    private static void RefreshScene()
    {
        if (SceneManager.GetActiveScene().name == "Level")
            SceneManager.LoadScene("Level");
        else
            foreach (var counter in FindObjectsByType<CoinCounter>(FindObjectsSortMode.None))
                counter.Show();
    }
}
