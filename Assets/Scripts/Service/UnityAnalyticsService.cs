using System;
using UnityEngine;
using UnityEngine.UnityConsent;
using Unity.Services.Analytics;

public sealed class UnityAnalyticsService : IAnalyticsService
{
    private bool initialized;
    private bool allowed;

    public void Initialize() => initialized = true;

    public void SetConsent(bool granted)
    {
        allowed = false;
        var state = EndUserConsent.GetConsentState();
        state.AnalyticsIntent = granted ? ConsentStatus.Granted : ConsentStatus.Denied;
        EndUserConsent.SetConsentState(state);
        allowed = granted;
    }

    public void Track(string eventName, int playerLevel, string parameter = null, int value = 0)
    {
        Send(eventName, playerLevel, parameter, value, null);
    }

    public void RecordAssignment(string assignmentId, int playerLevel, int coinsPerLevel)
    {
        if (!string.IsNullOrWhiteSpace(assignmentId))
            Send("config_assigned", playerLevel, "coins_per_level", coinsPerLevel, assignmentId);
    }

    private void Send(string name, int level, string key, int value, string assignment)
    {
        if (!initialized || !allowed) return;
        try
        {
            var data = new CustomEvent(name) { { "player_level", level } };
            if (key != null) data.Add(key, value);
            if (assignment != null) data.Add("assignmentId", assignment);
            AnalyticsService.Instance.RecordEvent(data);
        }
        catch (Exception error)
        {
            Debug.LogWarning("Could not record " + name + ": " + error.Message);
        }
    }

    private void RecordSafely(CustomEvent data)
    {
        try { AnalyticsService.Instance.RecordEvent(data); }
        catch (Exception e) { Debug.LogWarning("Analytics: " + e.Message); }
    }

    // 1. Game started
    public void RecordGameStarted(int playerLevel, string sessionId)
    {
        if (!CanRecord()) return;

        RecordSafely(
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

        RecordSafely(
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

        RecordSafely(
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

        RecordSafely(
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

        RecordSafely(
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

        RecordSafely(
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

        RecordSafely(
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

        RecordSafely(new CustomEvent("tutorial_completed"));
    }

    public void RecordEvent(string eventName)
    {
        if (!CanRecord()) return;

        RecordSafely(new CustomEvent(eventName));
    }

    private bool CanRecord()
    {
        return initialized && allowed;
    }


    public void RecordDayStarted(int dayNumber)
    {
        if (!CanRecord()) return;

        RecordSafely(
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

        RecordSafely(
            new CustomEvent("day_completed")
            {
            { "day_number", dayNumber },
            { "success", success },
            { "duration_seconds", durationSeconds }
            }
        );
    }

}
