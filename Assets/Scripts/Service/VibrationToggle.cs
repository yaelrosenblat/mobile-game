using UnityEngine;
using UnityEngine.UI;

public class VibrationToggle : MonoBehaviour
{
    [SerializeField] private Toggle vibrationToggle;

    private void Start()
    {
        vibrationToggle.isOn = Services.Settings.VibrationOn;
        vibrationToggle.onValueChanged.AddListener(OnVibrationChanged);
    }

    private void OnVibrationChanged(bool isOn)
    {
        Services.Settings.VibrationOn = isOn;
    }

    private void OnDestroy()
    {
        vibrationToggle.onValueChanged.RemoveListener(OnVibrationChanged);
    }
}