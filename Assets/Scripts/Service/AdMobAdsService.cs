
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
    private bool isShowing;

    public bool IsRewardedAdReady =>
        !isShowing && rewardedAd != null && rewardedAd.CanShowAd();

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
        if (!initialized || isShowing || isLoading || IsRewardedAdReady)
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

        var unityThread = System.Threading.SynchronizationContext.Current;
        isShowing = true;
        Action rewardCallback = onRewarded;

        rewardedAd.Show((Reward reward) =>
        {
            Debug.Log("User earned the rewarded ad reward.");

            var grant = System.Threading.Interlocked.Exchange(ref rewardCallback, null);
            if (grant == null)
                return;

            if (System.Threading.SynchronizationContext.Current == unityThread)
                grant();
            else
                unityThread.Post(_ => grant(), null);
        });
    }

    private void CleanupAd()
    {
        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        isShowing = false;
    }
}
