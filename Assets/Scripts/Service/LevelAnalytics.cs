using UnityEngine;
using Unity.Services.Analytics;

public class LevelAnalytics : MonoBehaviour
{
    public void CompleteLevel()
    {
        AnalyticsService.Instance.RecordEvent(
            new CustomEvent("level_completed")
            {
                { "level_index", 4 },
                { "result", "won" },
                { "time_sec", 73 }
            }
        );

        AnalyticsService.Instance.RecordEvent("tutorial_completed");
    }
}