using UnityEngine;

// Each instance stays bound to one player, including outstanding async saves.
public class PlayerPrefsSaveService : ISaveService
{
    private const string ActiveKey = "account.activePlayer";
    private readonly string prefix;
    public PlayerPrefsSaveService() : this(PlayerPrefs.GetString(ActiveKey, "")) { }
    public PlayerPrefsSaveService(string playerId)
    {
        prefix = string.IsNullOrEmpty(playerId) ? "" : "player." + playerId + ".";
    }
    public static void SelectPlayer(string playerId, bool migrateLegacy)
    {
        // Legacy progress belongs only to the first automatically restored player.
        if (migrateLegacy && !PlayerPrefs.HasKey(ActiveKey))
        {
            var target = new PlayerPrefsSaveService(playerId);
            foreach (string key in new[] { "coins", "Level", "upgrade_level", "level_reward_claimed" })
                if (PlayerPrefs.HasKey(key)) target.SetInt(key, PlayerPrefs.GetInt(key));
        }
        PlayerPrefs.SetString(ActiveKey, playerId);
        PlayerPrefs.Save();
    }
    public int GetInt(string key, int fallback = 0) => PlayerPrefs.GetInt(prefix + key, fallback);
    public void SetInt(string key, int value)
    {
        PlayerPrefs.SetInt(prefix + key, value);
        PlayerPrefs.SetInt(prefix + "dirty_" + key, 1);
        PlayerPrefs.Save();
    }
    public bool IsDirty(string key) => PlayerPrefs.GetInt(prefix + "dirty_" + key, 0) == 1;
    public void ClearDirty(string key)
    {
        PlayerPrefs.SetInt(prefix + "dirty_" + key, 0);
        PlayerPrefs.Save();
    }
}
