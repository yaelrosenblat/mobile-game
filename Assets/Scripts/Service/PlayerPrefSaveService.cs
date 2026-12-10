
using UnityEngine;

public class PlayerPrefsSaveService : ISaveService
{
    public int GetInt(string key, int fallback = 0)
    {
        return PlayerPrefs.GetInt(key, fallback);
    }

    public void SetInt(string key, int value)
    {
        PlayerPrefs.SetInt(key, value);

        // Remember that this key changed locally.
        PlayerPrefs.SetInt("dirty_" + key, 1);

        PlayerPrefs.Save();
    }

    public bool IsDirty(string key)
    {
        return PlayerPrefs.GetInt("dirty_" + key, 0) == 1;
    }

    public void ClearDirty(string key)
    {
        PlayerPrefs.SetInt("dirty_" + key, 0);
        PlayerPrefs.Save();
    }
}
