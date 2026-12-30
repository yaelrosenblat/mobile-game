
public interface IAnalyticsService
{
    void Initialize();
    void SetConsent(bool consentGranted);

    void RecordGameStarted(int playerLevel, string sessionId);

    void RecordMinigameStarted(string minigameId, int playerLevel);

    void RecordMinigameCompleted(
        string minigameId,
        bool success,
        float durationSeconds
    );

    void RecordShelfRestocked(string productId, int quantity);

    void RecordLevelUp(int newLevel, int xpTotal);

    void RecordDailyRewardClaimed(string rewardType, int rewardAmount);

    // Existing events
    void RecordLevelCompleted(int levelIndex, string result, float timeSeconds);
    void RecordTutorialCompleted();

    void RecordEvent(string eventName);


    void RecordDayStarted(int dayNumber);

    void RecordDayCompleted(
        int dayNumber,
        bool success,
        float durationSeconds
    );

    

}
