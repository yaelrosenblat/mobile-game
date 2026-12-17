
using TMPro;
using UnityEngine;

public class CoinCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private TMP_Text youaernedText;

    private void Start()
    {
        Show();
    }

    // Call this when the player completes a level.
    public void AddLevelReward()
    {
        const string rewardKey = "level_reward_claimed";

        if (Services.Save.GetInt(rewardKey, 0) == 1)
            return;

        int reward = Services.Config.Economy.coinsPerLevel;
        int currentCoins = Services.Save.GetInt("coins", 0);

        Services.Save.SetInt("coins", currentCoins + reward);
        Services.Save.SetInt(rewardKey, 1);
        Services.Analytics?.Track("level_reward_claimed", Services.Save.GetInt("Level", 1), "reward_amount", reward);

        Show();
    }

    // Call this when the player collects a daily gift.
    public void AddDailyGift()
    {
        const int reward = 10;

        int currentCoins = Services.Save.GetInt("coins", 0);

        Services.Save.SetInt("coins", currentCoins + reward);

        Show();

        Services.Analytics?.Track("daily_reward_claimed", Services.Save.GetInt("Level", 1), "reward_amount", reward);
        if (youaernedText != null) youaernedText.text = $"{reward}";

        Debug.Log("Daily reward: 10 coins!");
    }
    public void Show()
    {
        if (label != null)
            label.text = Services.Save.GetInt("coins", 0).ToString();
    }

}
