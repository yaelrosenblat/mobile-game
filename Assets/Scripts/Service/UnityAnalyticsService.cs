
using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Analytics;
using System.Threading.Tasks;

public class UnityAnalyticsService : IAnalyticsService
{
    private bool isInitialized = false;
    private bool hasConsent = false;

    public async void Initialize()
    {
        try
        {
            await UnityServices.InitializeAsync();
            isInitialized = true;

            if (hasConsent)
            {
                AnalyticsService.Instance.StartDataCollection();
            }

            Debug.Log("Analytics initialized successfully.");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Analytics initialization failed: " + e.Message);
        }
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

    public void RecordLevelCompleted(int levelIndex, string result, float timeSeconds)
    {
        if (!isInitialized || !hasConsent)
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
        if (!isInitialized || !hasConsent)
            return;

        AnalyticsService.Instance.RecordEvent("tutorial_completed");
    }

    public void RecordEvent(string eventName)
    {
        if (!isInitialized || !hasConsent)
            return;

        AnalyticsService.Instance.RecordEvent(eventName);
    }
}
