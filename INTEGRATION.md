# Rewarded ads in Little Grocery Store

## Unity setup

1. Register https://package.openupm.com with the com.google scope. Pin com.google.ads.mobile to 11.8.0 in Packages/manifest.json. Packages/packages-lock.json resolves the same version and External Dependency Manager 2.1.1.
2. Set the Android sample app ID in Google Mobile Ads Settings to `ca-app-pub-3940256099942544~3347511713`. AdMobAdsService uses the Android rewarded test unit `ca-app-pub-3940256099942544/5224354917`.
3. Register IAdsService in Bootstrap. Android builds use AdMobAdsService. The Editor uses DummyAdsService so the button and coin counter can be exercised without a network request.
4. In Assets/Scenes/home.unity, AdRewardManager connects RewardedAdButton to the button and CoinCounter. The button checks readiness and calls ShowRewardedAd. Only the reward callback calls AddAdReward, increasing the saved balance by 10.

## Correction during AI-assisted review

The first AI-assisted retry change checked only whether the ad was ready. That could request a replacement during a long video because a playing ad is no longer available to show. The service now blocks retry requests during playback. Closing or failing to show destroys the used ad and starts the next load. A failed load can retry on the home screen at 30-second intervals.

Google's [Preload the next rewarded ad](https://developers.google.com/admob/unity/rewarded#preload_the_next_rewarded_ad) says to “preload the rewarded ad once the OnAdFullScreenContentClosed or OnAdFullScreenContentFailed ad event is raised.”

## Android verification steps

- Build from a clean checkout on a second laptop. Compare the final merged manifest with the pre-ads build and record SDK additions in PERMISSIONS.md.
- Open Home offline. Confirm the button is disabled. Reconnect and wait for a successful load.
- Note the balance, tap once and complete the test ad. Confirm exactly 10 more coins and a fresh ad after closing.
- Close before earning a reward if the test creative allows it. Confirm the balance stays unchanged. Repeat after a successful reload.
