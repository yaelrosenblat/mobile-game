
using UnityEngine;
using Unity.Services.Analytics;

public class UnityAnalyticsService : IAnalyticsService
{
    private bool isInitialized = false;
    private bool hasConsent = false;

    // UGS is initialized by Bootstrap before this method is called.
    public void Initialize()
    {
        isInitialized = true;

        if (hasConsent)
        {
            AnalyticsService.Instance.StartDataCollection();
        }

        Debug.Log("Analytics initialized successfully.");
    }

    public void SetConsent(bool consentGranted)
    {
        hasConsent = consentGranted;

        if (!isInitialized)
            return;

        if (consentGranted)
        {
            AnalyticsService.Instance.StartDataCollection();
        }
        else
        {
            AnalyticsService.Instance.StopDataCollection();
        }
    }

    public void RecordLevelCompleted(
        int levelIndex,
        string result,
        float timeSeconds)
    {
        if (!CanRecord())
            return;

        AnalyticsService.Instance.RecordEvent(
            new CustomEvent("level_completed")
            {
                { "level_index", levelIndex },
                { "result", result },
                { "time_sec", timeSeconds }
            }
        );
    }

    public void RecordTutorialCompleted()
    {
        if (!CanRecord())
            return;

        AnalyticsService.Instance.RecordEvent("tutorial_completed");
    }

    public void RecordEvent(string eventName)
    {
        if (!CanRecord())
            return;

        AnalyticsService.Instance.RecordEvent(eventName);
    }

    private bool CanRecord()
    {
        return isInitialized && hasConsent;
    }
}
