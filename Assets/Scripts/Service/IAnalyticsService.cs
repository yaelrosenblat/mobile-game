public interface IAnalyticsService
{
    void Initialize();
    void SetConsent(bool granted);
    void Track(string eventName, int playerLevel, string parameter = null, int value = 0);
    void RecordAssignment(string assignmentId, int playerLevel, int coinsPerLevel);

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
