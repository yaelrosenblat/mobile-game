
public interface IAdsService
{
    bool IsRewardedAdReady { get; }

    void LoadRewardedAd();

    void ShowRewardedAd(System.Action onRewarded);
}
