using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StageManager : MonoBehaviour
{
    public Button mediumButton;
    public Button hardButton;

    void Start()
    {
        LoadUnlocks();
    }

    public void LoadEasy()
    {
        SceneManager.LoadScene("EasyStage");
    }

    public void LoadMedium()
    {
        SceneManager.LoadScene("MediumStage");
    }

    public void LoadHard()
    {
        SceneManager.LoadScene("HardStage");
    }

    public void BackMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    void LoadUnlocks()
    {
        int mediumUnlocked = PlayerPrefs.GetInt("MediumUnlocked", 0);
        int hardUnlocked = PlayerPrefs.GetInt("HardUnlocked", 0);

        mediumButton.interactable = mediumUnlocked == 1;
        hardButton.interactable = hardUnlocked == 1;
    }

    public static void UnlockMedium()
    {
        PlayerPrefs.SetInt("MediumUnlocked", 1);
    }

    public static void UnlockHard()
    {
        PlayerPrefs.SetInt("HardUnlocked", 1);
    }
}