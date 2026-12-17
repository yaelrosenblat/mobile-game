
public interface IAnalyticsService
{
    void RecordLevelCompleted(int levelIndex, string result, float timeSeconds);
    void RecordTutorialCompleted();

    void RecordEvent(string eventName);
}
