using Unity.Services.Analytics;

public class LevelCompletedEvent : Unity.Services.Analytics.Event
{
    public LevelCompletedEvent() : base("level_completed") { }

    public int LevelIndex
    {
        set { SetParameter("level_index", value); }
    }

    public string Result
    {
        set { SetParameter("result", value); }
    }

    public int TimeSec
    {
        set { SetParameter("time_sec", value); }
    }
}