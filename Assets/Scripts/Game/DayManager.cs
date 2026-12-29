
using UnityEngine;
using TMPro;
public class DayManager : MonoBehaviour
{
    [Header("Day Settings")]
    [SerializeField] private float dayDuration = 20f;
    [SerializeField] private int dayNumber = 1;

    [Header("Pause Settings")]
    [SerializeField] private GameObject pausePanel;

    public GameObject endOfDayPanel;

    private CustomerMovement customerMovement;
    private CustomerSpawner customerSpawner;
    private CoinCounter coinCounter;
    public TextMeshProUGUI timerText;

    private ScreenFlow screenFlow;

    public bool dayEnded;

    private float dayElapsed;
    private bool wasInBackground;

    private void Start()
    {
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (endOfDayPanel != null)
            endOfDayPanel.SetActive(false);

        Services.Analytics?.RecordDayStarted(dayNumber);
        screenFlow = FindAnyObjectByType<ScreenFlow>();

    }


    private void Update()
    {
        if (dayEnded)
            return;

        // Count only game time.
        dayElapsed += Time.deltaTime;

        // Calculate remaining time.
        float timeLeft = Mathf.Max(0f, dayDuration - dayElapsed);

        // Update the visible countdown.
        if (timerText != null)
        {
            timerText.text = $"{timeLeft:0}";
        }

        // End the day when time runs out.
        if (dayElapsed >= dayDuration)
        {
            EndDay();
        }
    }


    private void OnApplicationPause(bool paused)
    {
        if (paused)
        {
            wasInBackground = true;
        }
        else
        {
            ShowPauseOnReturn();
        }
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            wasInBackground = true;
        }
        else
        {
            ShowPauseOnReturn();
        }
    }

    private void ShowPauseOnReturn()
    {
        if (!wasInBackground)
            return;

        wasInBackground = false;

        if (dayEnded)
            return;

        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            Debug.LogWarning("PausePanel is not assigned!");
        }
    }

    public void ResumeGame()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void PauseGame()
    {
        if (dayEnded)
            return;

        if (pausePanel != null)
            screenFlow.TogglePopup();


        Time.timeScale = 0f;
    }

    // public void ResumeGame()
    // {
    //     if (pausePanel != null)
    //         pausePanel.SetActive(false);

    //     Time.timeScale = 1f;
    // }

    private void EndDay()
    {
        if (dayEnded)
            return;

        dayEnded = true;
        if (Services.Settings.VibrationOn)
            Services.Haptics?.Vibrate(250);

        Services.Analytics?.RecordDayCompleted(
            dayNumber,
            true,
            dayElapsed
        );

        if (endOfDayPanel != null)
            endOfDayPanel.SetActive(true);

        customerMovement = FindAnyObjectByType<CustomerMovement>();
        customerSpawner = FindAnyObjectByType<CustomerSpawner>();

        if (customerMovement != null)
            customerMovement.StopMovement();

        if (customerSpawner != null)
            customerSpawner.StopCurrentSequence();

        coinCounter = FindAnyObjectByType<CoinCounter>();

        if (coinCounter != null)
            coinCounter.AddDailyGift();
    }
}
