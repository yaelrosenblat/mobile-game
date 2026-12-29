using UnityEngine;
using TMPro;

public class PlayerIdDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text playerIdText;

    void Update()
    {
        if (playerIdText != null && playerIdText.text != Ugs.PlayerId)
            playerIdText.text = Ugs.PlayerId;
    }
}