
using UnityEngine;
using Unity.Notifications.Android;

public class ReminderNotificationManager : MonoBehaviour
{

    public GameObject reminderPopUp;
    private const string ChannelId = "game_reminders";
    private int scheduledNotificationId = -1;
    private bool isInBackground;
    private const string ReminderChoiceKey = "ReminderChoiceMade";
    private const string NotificationIdKey = "ScheduledReminderId";

    private void Awake()
    {
        CreateNotificationChannel();
    }

    private void CreateNotificationChannel()
    {
        var channel = new AndroidNotificationChannel()
        {
            Id = ChannelId,
            Name = "Game Reminders",
            Importance = Importance.Default,
            Description = "Reminders to return to Little Grocery Store."
        };

        AndroidNotificationCenter.RegisterNotificationChannel(channel);
    }

    private void OnApplicationPause(bool paused)
    {
        HandleApplicationState(paused);
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        HandleApplicationState(!hasFocus);
    }

    private void HandleApplicationState(bool inBackground)
    {
        if (inBackground == isInBackground)
            return;

        isInBackground = inBackground;

        if (inBackground)
        {
            // Only schedule if the player agreed.
            if (PlayerPrefs.GetInt(ReminderChoiceKey, 0) == 2)
            {
                ScheduleReminder();
            }
        }
        else
        {
            CancelReminder();
        }
    }

    public void ScheduleReminder()
    {
#if UNITY_ANDROID
        int choice = PlayerPrefs.GetInt(ReminderChoiceKey, 0);

        if (choice != 2)
            return;

        // Cancel any previously scheduled reminder.
        CancelReminder();

        System.DateTime fireTime = System.DateTime.Now.AddHours(2);

        // Keep reminders within awake hours: 8 AM to 8 PM.
        if (fireTime.Hour < 8 || fireTime.Hour >= 20)
        {
            fireTime = fireTime.Date.AddDays(1).AddHours(10);
        }

        var notification = new AndroidNotification()
        {
            Title = "Little Grocery Store",
            Text = "Your store is waiting! Come back and play.",
            FireTime = fireTime
        };

        int id = AndroidNotificationCenter.SendNotification(
            notification,
            ChannelId
        );

        scheduledNotificationId = id;

        PlayerPrefs.SetInt(NotificationIdKey, id);
        PlayerPrefs.Save();

        Debug.Log("Return reminder scheduled for: " + fireTime);
#endif
    }

    public void CancelReminder()
    {
#if UNITY_ANDROID
        scheduledNotificationId =
            PlayerPrefs.GetInt(NotificationIdKey, -1);

        if (scheduledNotificationId != -1)
        {
            AndroidNotificationCenter.CancelNotification(
                scheduledNotificationId
            );

            PlayerPrefs.DeleteKey(NotificationIdKey);
            PlayerPrefs.Save();

            scheduledNotificationId = -1;

            Debug.Log("Return reminder cancelled.");
        }
#endif
    }

    public void RequestNotificationPermission()
    {
#if UNITY_ANDROID
        var permissionRequest =
            new PermissionRequest();

        Debug.Log("Notification permission requested after player opted in.");
#endif
    }



    public void ClosePopUp()
    {
        reminderPopUp.SetActive(false);
    }
    public void OpenPopUp()
    {
        reminderPopUp.SetActive(true);
    }
}
