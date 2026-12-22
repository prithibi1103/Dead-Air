
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeadAirMenuController : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject creditsPanel;
    public GameObject gameModesPanel;

    [Header("Level Settings")]
    public string firstLevel = "Level1";

    public void NewGame()
    {
        if (Application.CanStreamedLevelBeLoaded(firstLevel))
        {
            SceneManager.LoadScene(firstLevel);
        }
        else
        {
            Debug.LogWarning("Level 1 is not available yet.");
        }
    }

    public void OpenCredits()
    {
        creditsPanel.SetActive(true);
    }

    public void CloseCredits()
    {
        creditsPanel.SetActive(false);
    }

    public void OpenGameModes()
    {
        gameModesPanel.SetActive(true);
    }

    public void CloseGameModes()
    {
        gameModesPanel.SetActive(false);
    }

    public void QuitGame()
    {
        PlayerPrefs.Save();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}
