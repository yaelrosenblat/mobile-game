public interface IAnalyticsService
{
    void Initialize();
    void SetConsent(bool granted);
    void Track(string eventName, int playerLevel, string parameter = null, int value = 0);
    void RecordAssignment(string assignmentId, int playerLevel, int coinsPerLevel);
}
