
using UnityEngine;
using Unity.Services.Analytics;

public class UnityAnalyticsService : IAnalyticsService
{
    public void RecordLevelCompleted(int levelIndex, string result, float timeSeconds)
    {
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
        AnalyticsService.Instance.RecordEvent("tutorial_completed");
    }

    public void RecordEvent(string eventName)
    {
        AnalyticsService.Instance.RecordEvent(eventName);
    }
}
