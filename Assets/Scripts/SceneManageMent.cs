using UnityEngine.SceneManagement;
using UnityEngine;

public class SceneManageMent : MonoBehaviour
{
    public void Play() {
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.ResetScore();
        }
        SceneManager.LoadScene("Level1");
        Time.timeScale = 1f;
    }

    public void Exit() {
        Debug.Log("Exit");
        Application.Quit();
    }


    public void Menu() {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene("Menu");
        DialogueManager.ResetAllDialogues();
    }

    public void NextBttn()
    {

        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.SaveBaseScore(); // mentjük a jelenlegi Scene pontjait
        }

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex; // aktuális scene indexe
        int nextSceneIndex = currentSceneIndex + 1; // következõ scene indexe
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
            PlayerBehaviorTracker.Instance.SaveMemoryToPrefs();
        }
        else
        {
            Debug.Log("Nincs több scene a listában!");
        }
    }

    public void Retry()
    {

        if (PlayerBehaviorTracker.Instance != null)
            PlayerBehaviorTracker.Instance.SaveMemoryToPrefs();

        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.RestoreSceneStartScore(); // visszaáll az aktuális Scene kezdõ score-ja
        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }


}





