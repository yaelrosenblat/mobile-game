
using UnityEngine;

public class PlayerPrefsSettingsService : ISettingsService
{
    private const string SoundKey = "SoundOn";
    private const string VibrationKey = "VibrationOn";

    private const int Enabled = 1;
    private const int Disabled = 0;

    public bool SoundOn
    {
        get => PlayerPrefs.GetInt(SoundKey, Enabled) == Enabled;

        set
        {
            PlayerPrefs.SetInt(
                SoundKey,
                value ? Enabled : Disabled
            );

            PlayerPrefs.Save();
        }
    }

    public bool VibrationOn
    {
        get => PlayerPrefs.GetInt(VibrationKey, Enabled) == Enabled;

        set
        {
            PlayerPrefs.SetInt(
                VibrationKey,
                value ? Enabled : Disabled
            );

            PlayerPrefs.Save();
        }
    }
}
