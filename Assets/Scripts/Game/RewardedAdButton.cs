
using UnityEngine;
using UnityEngine.UI;

public class RewardedAdButton : MonoBehaviour
{
    [SerializeField] private Button watchAdButton;
    [SerializeField] private CoinCounter coinCounter;

    private void Start()
    {
        if (watchAdButton == null)  
            watchAdButton = GetComponent<Button>();

        watchAdButton.interactable = false;

        watchAdButton.onClick.AddListener(WatchAd);

        Services.Ads.LoadRewardedAd();
    }

    private void Update()
    {
        if (Services.Ads != null)
            watchAdButton.interactable =
                Services.Ads.IsRewardedAdReady;
    }

    private void WatchAd()
    {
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
