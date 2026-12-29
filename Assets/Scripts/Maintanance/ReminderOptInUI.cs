
using UnityEngine;
using Unity.Notifications.Android;

public class ReminderOptInUI : MonoBehaviour
{
    [SerializeField] private GameObject reminderOptInPanel;
    [SerializeField] private ReminderNotificationManager notificationManager;

    private const string ReminderChoiceKey = "ReminderChoiceMade";

    private void Start()
    {
        int choice = PlayerPrefs.GetInt(ReminderChoiceKey, 0);

        if (choice == 0 && reminderOptInPanel != null)
        {
            reminderOptInPanel.SetActive(true);
        }
    }

    public void ChooseYes()
    {
        PlayerPrefs.SetInt(ReminderChoiceKey, 2);
        PlayerPrefs.Save();

        reminderOptInPanel.SetActive(false);

        if (notificationManager != null)
        {
            notificationManager.RequestNotificationPermission();
        }
        else
        {
            Debug.LogError("ReminderNotificationManager is not assigned!");
        }
    }

    public void ChooseNo()
    {
        PlayerPrefs.SetInt(ReminderChoiceKey, 1);
        PlayerPrefs.Save();

        reminderOptInPanel.SetActive(false);

        Debug.Log("Player declined reminders.");
    }
}
