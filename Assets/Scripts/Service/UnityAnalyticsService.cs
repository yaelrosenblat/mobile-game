
using UnityEngine;
using Unity.Services.Analytics;

public class UnityAnalyticsService : IAnalyticsService
{
    private bool isInitialized = false;
    private bool hasConsent = false;

    public void Initialize()
    {
        isInitialized = true;

        if (hasConsent)
            AnalyticsService.Instance.StartDataCollection();

        Debug.Log("Analytics initialized.");
    }

    public void SetConsent(bool consentGranted)
    {
        hasConsent = consentGranted;

        if (!isInitialized)
            return;

        if (consentGranted)
            AnalyticsService.Instance.StartDataCollection();
        else
            AnalyticsService.Instance.StopDataCollection();
    }

    // 1. Game started
    public void RecordGameStarted(int playerLevel, string sessionId)
    {
        if (!CanRecord()) return;

        AnalyticsService.Instance.RecordEvent(
            new CustomEvent("game_started")
            {
                { "player_level", playerLevel },
                { "session_id", sessionId }
            }
        );
    }

    // 2. Minigame started
    public void RecordMinigameStarted(string minigameId, int playerLevel)
    {
        if (!CanRecord()) return;

        AnalyticsService.Instance.RecordEvent(
            new CustomEvent("minigame_started")
            {
                { "minigame_id", minigameId },
                { "player_level", playerLevel }
            }
        );
    }

    // 3. Minigame completed
    public void RecordMinigameCompleted(
        string minigameId,
        bool success,
        float durationSeconds)
    {
        if (!CanRecord()) return;

        AnalyticsService.Instance.RecordEvent(
            new CustomEvent("minigame_completed")
            {
                { "minigame_id", minigameId },
                { "success", success },
                { "duration_seconds", durationSeconds }
            }
        );
    }

    // 4. Shelf restocked
    public void RecordShelfRestocked(string productId, int quantity)
    {
        if (!CanRecord()) return;

        AnalyticsService.Instance.RecordEvent(
            new CustomEvent("shelf_restocked")
            {
                { "product_id", productId },
                { "quantity", quantity }
            }
        );
    }

    // 5. Level up
    public void RecordLevelUp(int newLevel, int xpTotal)
    {
        if (!CanRecord()) return;

        AnalyticsService.Instance.RecordEvent(
            new CustomEvent("level_up")
            {
                { "new_level", newLevel },
                { "xp_total", xpTotal }
            }
        );
    }

    // 6. Daily reward claimed
    public void RecordDailyRewardClaimed(string rewardType, int rewardAmount)
    {
        if (!CanRecord()) return;

        AnalyticsService.Instance.RecordEvent(
            new CustomEvent("daily_reward_claimed")
            {
                { "reward_type", rewardType },
                { "reward_amount", rewardAmount }
            }
        );
    }

    // Existing events
    public void RecordLevelCompleted(
        int levelIndex,
        string result,
        float timeSeconds)
    {
        if (!CanRecord()) return;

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
        if (!CanRecord()) return;

        AnalyticsService.Instance.RecordEvent("tutorial_completed");
    }

    public void RecordEvent(string eventName)
    {
        if (!CanRecord()) return;

        AnalyticsService.Instance.RecordEvent(eventName);
    }

    private bool CanRecord()
    {
        return isInitialized && hasConsent;
    }


    public void RecordDayStarted(int dayNumber)
    {
        if (!CanRecord()) return;

        AnalyticsService.Instance.RecordEvent(
            new CustomEvent("day_started")
            {
            { "day_number", dayNumber }
            }
        );
    }

    public void RecordDayCompleted(
        int dayNumber,
        bool success,
        float durationSeconds)
    {
        if (!CanRecord()) return;

        AnalyticsService.Instance.RecordEvent(
            new CustomEvent("day_completed")
            {
            { "day_number", dayNumber },
            { "success", success },
            { "duration_seconds", durationSeconds }
            }
        );
    }

}
