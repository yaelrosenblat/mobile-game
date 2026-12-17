
using System.Collections;
using UnityEngine;

public class DayManager : MonoBehaviour
{
    [Header("Day Settings")]
    [SerializeField] private float dayDuration = 20f;
    [SerializeField] private int dayNumber = 1;

    public GameObject endOfDayPanel;

    private CustomerMovement customerMovement;
    private CustomerSpawner customerSpawner;
    private CoinCounter coinCounter;

    public bool dayEnded;

    private float dayStartTime;

    private void Start()
    {
        endOfDayPanel.SetActive(false);
        StartCoroutine(StartDay());
    }

    private IEnumerator StartDay()
    {
        dayStartTime = Time.time;

        // Send day_started event
        Services.Analytics?.RecordDayStarted(dayNumber);

        yield return new WaitForSeconds(dayDuration);

        EndDay();
    }

    private void EndDay()
    {
        if (dayEnded) return;

        dayEnded = true;

        // Send day_completed event
        float duration = Time.time - dayStartTime;

        Services.Analytics?.RecordDayCompleted(
            dayNumber,
            true,
            duration
        );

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
