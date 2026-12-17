
using System.Collections;
using UnityEngine;

public class DayManager : MonoBehaviour
{
    [Header("Day Settings")]
    [SerializeField] private float dayDuration = 20f;
    public GameObject endOfDayPanel;
    private CustomerMovement customerMovement;
    private CustomerSpawner customerSpawner;
    private CoinCounter coinCounter;

    public bool dayEnded;

    private void Start()
    {
        endOfDayPanel.SetActive(false);
        Services.Analytics?.Track("day_started", Services.Save.GetInt("Level", 1));
        StartCoroutine(StartDay());
    }

    private IEnumerator StartDay()
    {
        yield return new WaitForSeconds(dayDuration);

        EndDay();
    }

    private void EndDay()
    {
        if (dayEnded) return;

        dayEnded = true;
        Services.Analytics?.Track("day_completed", Services.Save.GetInt("Level", 1));
        endOfDayPanel.SetActive(true);
        customerMovement = FindAnyObjectByType<CustomerMovement>();
        customerSpawner = FindAnyObjectByType<CustomerSpawner>();
        if (customerMovement != null) customerMovement.StopMovement();
        if (customerSpawner != null) customerSpawner.StopCurrentSequence();
        coinCounter = FindAnyObjectByType<CoinCounter>();
        if (coinCounter != null) coinCounter.AddDailyGift();
        

    }
}
