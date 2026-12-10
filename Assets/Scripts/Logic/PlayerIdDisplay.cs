using UnityEngine;
using TMPro;

public class PlayerIdDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text playerIdText;

    void Start()
    {
        playerIdText.text = Ugs.PlayerId;
    }
}