using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject volumePanel;
    public GameObject pauseButton;
    public void PauseButton() {
        Debug.Log("PauseButton clicked");
        pausePanel.SetActive(true);
        pauseButton.SetActive(false);
        Time.timeScale = 0f;
    }

    public void ResumeButton()
    {
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        pauseButton.SetActive(true);

    }

    public void MenuButton()
    {
        Debug.Log("MenuButton clicked -> Loading Menu");
        PlayerPrefs.DeleteKey("DialogueShown");
        SceneManager.LoadScene("Menu");

    }

    public void VolumeButton()
    {
        
        pausePanel.SetActive(false);
        volumePanel.SetActive(true);


    }
    public void BackButton()
    {

        volumePanel.SetActive(false);
        pausePanel.SetActive(true);


    }
}
