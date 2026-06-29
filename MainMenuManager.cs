using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [Header("PANELS")]
    public GameObject stagePanel;
    public GameObject creditPanel;
    public GameObject tipsPanel;

    [Header("MAIN MENU BUTTONS")]
    public GameObject playButton;
    public GameObject exitButton;
    public GameObject creditButton;
    public GameObject tipsButton;

    [Header("STAGE BUTTONS")]
    public Button mediumButton;
    public Button hardButton;

    void Start()
    {
        // HIDE PANEL
        stagePanel.SetActive(false);
        creditPanel.SetActive(false);
        tipsPanel.SetActive(false);

        // LOCK DEFAULT
        mediumButton.interactable = false;
        hardButton.interactable = false;

        // CEK SAVE
        if (PlayerPrefs.GetInt("MediumUnlocked") == 1)
        {
            mediumButton.interactable = true;
        }

        if (PlayerPrefs.GetInt("HardUnlocked") == 1)
        {
            hardButton.interactable = true;
        }
    }

    // =========================
    // PLAY
    // =========================
    public void OpenStagePanel()
    {
        // BUTTON SFX
        SFXManager.instance.PlaySFX(
            SFXManager.instance.buttonClick
        );

        // SHOW STAGE PANEL
        stagePanel.SetActive(true);

        // HIDE BUTTON
        playButton.SetActive(false);
        exitButton.SetActive(false);
        creditButton.SetActive(false);
        tipsButton.SetActive(false);
    }

    // =========================
    // BACK MAIN MENU
    // =========================
    public void BackToMainMenu()
    {
        // BUTTON SFX
        SFXManager.instance.PlaySFX(
            SFXManager.instance.buttonClick
        );

        // HIDE PANELS
        stagePanel.SetActive(false);
        creditPanel.SetActive(false);
        tipsPanel.SetActive(false);

        // SHOW BUTTONS
        playButton.SetActive(true);
        exitButton.SetActive(true);
        creditButton.SetActive(true);
        tipsButton.SetActive(true);
    }

    // =========================
    // OPEN CREDIT
    // =========================
    public void OpenCredit()
    {
        // BUTTON SFX
        SFXManager.instance.PlaySFX(
            SFXManager.instance.buttonClick
        );

        // SHOW CREDIT PANEL
        creditPanel.SetActive(true);

        // HIDE MAIN BUTTONS
        playButton.SetActive(false);
        exitButton.SetActive(false);
        creditButton.SetActive(false);
        tipsButton.SetActive(false);
    }

    // =========================
    // CLOSE CREDIT
    // =========================
    public void CloseCredit()
    {
        // BUTTON SFX
        SFXManager.instance.PlaySFX(
            SFXManager.instance.buttonClick
        );

        creditPanel.SetActive(false);

        // SHOW BUTTONS
        playButton.SetActive(true);
        exitButton.SetActive(true);
        creditButton.SetActive(true);
        tipsButton.SetActive(true);
    }

    // =========================
    // OPEN TIPS
    // =========================
    public void OpenTips()
    {
        // BUTTON SFX
        SFXManager.instance.PlaySFX(
            SFXManager.instance.buttonClick
        );

        // SHOW TIPS PANEL
        tipsPanel.SetActive(true);

        // HIDE MAIN BUTTONS
        playButton.SetActive(false);
        exitButton.SetActive(false);
        creditButton.SetActive(false);
        tipsButton.SetActive(false);
    }

    // =========================
    // CLOSE TIPS
    // =========================
    public void CloseTips()
    {
        // BUTTON SFX
        SFXManager.instance.PlaySFX(
            SFXManager.instance.buttonClick
        );

        tipsPanel.SetActive(false);

        // SHOW BUTTONS
        playButton.SetActive(true);
        exitButton.SetActive(true);
        creditButton.SetActive(true);
        tipsButton.SetActive(true);
    }

    // =========================
    // LOAD STAGE
    // =========================
    public void LoadEasy()
    {
        SFXManager.instance.PlaySFX(
            SFXManager.instance.buttonClick
        );

        SceneManager.LoadScene("Stage1");
    }

    public void LoadMedium()
    {
        SFXManager.instance.PlaySFX(
            SFXManager.instance.buttonClick
        );

        SceneManager.LoadScene("Stage2");
    }

    public void LoadHard()
    {
        SFXManager.instance.PlaySFX(
            SFXManager.instance.buttonClick
        );

        SceneManager.LoadScene("Stage3");
    }

    // =========================
    // EXIT
    // =========================
    public void ExitGame()
    {
        SFXManager.instance.PlaySFX(
            SFXManager.instance.buttonClick
        );

        Application.Quit();

        Debug.Log("EXIT GAME");
    }
}