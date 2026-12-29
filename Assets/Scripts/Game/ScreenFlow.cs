using UnityEngine;
using UnityEngine.SceneManagement;

public class ScreenFlow : MonoBehaviour
{

    [SerializeField] private GameObject _popUp;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void TogglePopup()
    {
        if (_popUp != null)
        {
            _popUp.SetActive(!_popUp.activeSelf);
        }
        else
        {
            Debug.LogError("Popup is not assigned!");
        }
    }
}
