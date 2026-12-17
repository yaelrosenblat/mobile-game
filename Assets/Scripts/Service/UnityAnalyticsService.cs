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
}
