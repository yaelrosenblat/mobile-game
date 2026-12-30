
using System;
using UnityEngine;

public class DummyAdsService : IAdsService
{
    public bool IsRewardedAdReady => true;

    public void LoadRewardedAd()
    {
        Debug.Log("Dummy rewarded ad is ready.");
    }

    public void ShowRewardedAd(Action onRewarded)
    {
        Debug.Log("Dummy rewarded ad shown.");

        onRewarded?.Invoke();
    }
}
