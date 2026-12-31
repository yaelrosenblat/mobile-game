
using UnityEngine;
using UnityEngine.UI;

public class RewardedAdButton : MonoBehaviour
{
    [SerializeField] private Button watchAdButton;
    [SerializeField] private CoinCounter coinCounter;

    private const float RetrySeconds = 30f;
    private float nextLoadTime;

    private void Start()
    {
        if (watchAdButton == null)  
            watchAdButton = GetComponent<Button>();

        watchAdButton.interactable = false;

        watchAdButton.onClick.AddListener(WatchAd);

        RequestAd();
    }

    private void Update()
    {
        watchAdButton.interactable = Services.Ads != null && Services.Ads.IsRewardedAdReady;
        if (!watchAdButton.interactable && Time.unscaledTime >= nextLoadTime)
            RequestAd();
    }

    private void RequestAd()
    {
        nextLoadTime = Time.unscaledTime + RetrySeconds;
        Services.Ads?.LoadRewardedAd();
    }

    private void WatchAd()
    {
        if (Services.Ads == null || !Services.Ads.IsRewardedAdReady)
            return;

        watchAdButton.interactable = false;
        Services.Ads.ShowRewardedAd(() =>
        {
            coinCounter.AddAdReward();
        });
    }

    private void OnDestroy()
    {
        if (watchAdButton != null)
            watchAdButton.onClick.RemoveListener(WatchAd);
    }
}
