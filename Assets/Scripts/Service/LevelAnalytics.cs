
using UnityEngine;

public class LevelAnalytics : MonoBehaviour
{
    private IAnalyticsService analytics;

    private void Awake()
    {
        analytics = new UnityAnalyticsService();
    }

    public void CompleteLevel()
    {
        analytics.RecordLevelCompleted(
            levelIndex: 4,
            result: "won",
            timeSeconds: 73f
        );

        analytics.RecordTutorialCompleted();
    }
}
