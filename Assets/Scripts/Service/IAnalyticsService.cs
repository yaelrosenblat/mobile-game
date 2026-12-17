
public interface IAnalyticsService
{
    void Initialize();
    void SetConsent(bool consentGranted);

    void RecordLevelCompleted(int levelIndex, string result, float timeSeconds);
    void RecordTutorialCompleted();

    void RecordEvent(string eventName);
}
