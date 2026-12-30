
using System;
using GoogleMobileAds.Api;
using UnityEngine;

public class AdMobAdsService : IAdsService
{
    private const string TestRewardedAdUnitId =
        "ca-app-pub-3940256099942544/5224354917";

    private RewardedAd rewardedAd;
    private bool initialized;
    private bool isLoading;
    private Action rewardCallback;

    public bool IsRewardedAdReady =>
        rewardedAd != null && rewardedAd.CanShowAd();

    public AdMobAdsService()
    {
        MobileAds.Initialize((InitializationStatus status) =>
        {
            initialized = true;
            Debug.Log("Google Mobile Ads initialized.");

            LoadRewardedAd();
        });
    }

    public void LoadRewardedAd()
    {
        if (!initialized || isLoading || IsRewardedAdReady)
            return;

        isLoading = true;

        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        RewardedAd.Load(
            TestRewardedAdUnitId,
            new AdRequest(),
            (RewardedAd ad, LoadAdError error) =>
            {
                isLoading = false;

                if (error != null || ad == null)
                {
                    Debug.LogError(
                        "Rewarded ad failed to load: " + error
                    );
                    return;
                }

                rewardedAd = ad;

                rewardedAd.OnAdFullScreenContentClosed += () =>
                {
                    Debug.Log("Rewarded ad closed.");
                    CleanupAd();
                    LoadRewardedAd();
                };

                rewardedAd.OnAdFullScreenContentFailed +=
                    (AdError adError) =>
                    {
                        Debug.LogError(
                            "Rewarded ad failed to show: " + adError
                        );

                        CleanupAd();
                        LoadRewardedAd();
                    };

                Debug.Log("Rewarded ad loaded successfully.");
            }
        );
    }

    public void ShowRewardedAd(Action onRewarded)
    {
        if (!IsRewardedAdReady)
        {
            Debug.LogWarning("Rewarded ad is not ready.");
            return;
        }

        rewardCallback = onRewarded;

        rewardedAd.Show((Reward reward) =>
        {
            Debug.Log("User earned the rewarded ad reward.");

            rewardCallback?.Invoke();
            rewardCallback = null;
        });
    }

    private void CleanupAd()
    {
        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        rewardCallback = null;
    }
}
