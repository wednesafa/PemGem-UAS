using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    [Header("RESULT UI")]
    public GameObject resultPanel;

    public TextMeshProUGUI resultText;
    public TextMeshProUGUI scoreText;

    public GameObject nextButton;

    [Header("CONFIRM POPUP")]
    public GameObject confirmPopup;

    [Header("PLACEMENT")]
    public DropSlot[] allSlots;

    [Header("BUTTONS")]
    public GameObject confirmButton;
    public GameObject restartButton;

    // =========================
    // BUKA POPUP
    // =========================
    public void OpenConfirmPopup()
    {
        // BUTTON SFX
        SFXManager.instance.PlaySFX(
            SFXManager.instance.buttonClick
        );

        confirmPopup.SetActive(true);
    }

    // =========================
    // TUTUP POPUP
    // =========================
    public void CloseConfirmPopup()
    {
        // BUTTON SFX
        SFXManager.instance.PlaySFX(
            SFXManager.instance.buttonClick
        );

        confirmPopup.SetActive(false);
    }

    // =========================
    // HITUNG SCORE
    // =========================
    public void CalculateScore()
    {
        // SUCCESS SFX
        SFXManager.instance.PlaySFX(
            SFXManager.instance.success
        );

        int correct = 0;

        for (int i = 0; i < allSlots.Length; i++)
        {
            if (allSlots[i].placedItem != null)
            {
                if (allSlots[i].placedItem.itemID ==
                    allSlots[i].correctItemID)
                {
                    correct++;
                }
            }
        }

        int total = allSlots.Length;

        int wrong = total - correct;

        int score =
            Mathf.RoundToInt(
                ((float)correct / total) * 100
            );

        // RESULT TEXT
        resultText.text =
            "Benar : " + correct +
            "\nSalah : " + wrong;

        // SCORE TEXT
        scoreText.text =
            "Score : " + score;

        // HIDE CONFIRM BUTTON
        if (confirmButton != null)
        {
            confirmButton.SetActive(false);
        }

        // HIDE RESTART BUTTON
        if (restartButton != null)
        {
            restartButton.SetActive(false);
        }

        // TAMPILKAN RESULT
        resultPanel.SetActive(true);

        // TUTUP POPUP
        confirmPopup.SetActive(false);

        Debug.Log("FINAL SCORE: " + score);

        // CEK SCENE SEKARANG
        string currentScene =
            SceneManager.GetActiveScene().name;

        // DEFAULT HIDE NEXT BUTTON
        if (nextButton != null)
        {
            nextButton.SetActive(false);
        }

        // =========================
        // UNLOCK MEDIUM
        // =========================
        if (currentScene == "Stage1")
        {
            PlayerPrefs.SetInt(
                "MediumUnlocked",
                1
            );

            // SHOW NEXT BUTTON
            if (nextButton != null)
            {
                nextButton.SetActive(true);
            }
        }

        // =========================
        // UNLOCK HARD
        // =========================
        if (currentScene == "Stage2")
        {
            PlayerPrefs.SetInt(
                "HardUnlocked",
                1
            );

            // SHOW NEXT BUTTON
            if (nextButton != null)
            {
                nextButton.SetActive(true);
            }
        }

        PlayerPrefs.Save();
    }

    // =========================
    // NEXT STAGE
    // =========================
    public void NextStage()
    {
        // BUTTON SFX
        SFXManager.instance.PlaySFX(
            SFXManager.instance.buttonClick
        );

        string currentScene =
            SceneManager.GetActiveScene().name;

        // STAGE 1 -> STAGE 2
        if (currentScene == "Stage1")
        {
            SceneManager.LoadScene("Stage2");
        }

        // STAGE 2 -> STAGE 3
        else if (currentScene == "Stage2")
        {
            SceneManager.LoadScene("Stage3");
        }
    }

    // =========================
    // KEMBALI KE MAIN MENU
    // =========================
    public void BackToMenu()
    {
        // BUTTON SFX
        SFXManager.instance.PlaySFX(
            SFXManager.instance.buttonClick
        );

        SceneManager.LoadScene("MainMenu");
    }
}

