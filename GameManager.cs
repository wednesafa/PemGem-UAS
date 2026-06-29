using UnityEngine;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("ITEMS")]
    public GameObject[] items;

    [Header("UI")]
    public TextMeshProUGUI timerText;

    public GameObject bottomInventory;

    public GameObject confirmButton;

    public GameObject restartButton;

    public GameObject previewPanel;

    [Header("OUTLINE OBJECTS")]
    public GameObject[] outlineObjects;

    [Header("TIMER")]
    public float memorizeTime = 5f;

    private bool gameStarted = false;

    // START
    void Start()
    {
        bottomInventory.SetActive(false);

        confirmButton.SetActive(false);

        restartButton.SetActive(false);

        timerText.gameObject.SetActive(false);

        previewPanel.SetActive(true);

        for (int i = 0; i < outlineObjects.Length; i++)
        {
            outlineObjects[i].SetActive(false);
        }
    }

    // START GAME
    public void StartMemorizePhase()
    {
        if (gameStarted)
            return;

        gameStarted = true;

        // BUTTON SFX
        SFXManager.instance.PlaySFX(
            SFXManager.instance.buttonClick
        );

        previewPanel.SetActive(false);

        timerText.gameObject.SetActive(true);

        for (int i = 0; i < outlineObjects.Length; i++)
        {
            outlineObjects[i].SetActive(true);
        }

        StartCoroutine(MemorizeTimer());
    }

    IEnumerator MemorizeTimer()
    {
        int timer = Mathf.RoundToInt(memorizeTime);

        while (timer > 0)
        {
            timerText.text = timer.ToString();

            switch (timer)
            {
                case 5:
                    SFXManager.instance.PlaySFX(
                        SFXManager.instance.count5
                    );
                    break;

                case 4:
                    SFXManager.instance.PlaySFX(
                        SFXManager.instance.count4
                    );
                    break;

                case 3:
                    SFXManager.instance.PlaySFX(
                        SFXManager.instance.count3
                    );
                    break;

                case 2:
                    SFXManager.instance.PlaySFX(
                        SFXManager.instance.count2
                    );
                    break;

                case 1:
                    SFXManager.instance.PlaySFX(
                        SFXManager.instance.count1
                    );
                    break;
            }

            yield return new WaitForSeconds(1f);

            timer--;
        }

        timerText.text = "0";

        timerText.gameObject.SetActive(false);

        for (int i = 0; i < outlineObjects.Length; i++)
        {
            outlineObjects[i].SetActive(false);
        }

        for (int i = 0; i < items.Length; i++)
        {
            items[i].SetActive(false);
        }

        bottomInventory.SetActive(true);
    }

    // CONFIRM
    public void OnConfirmButton()
    {
        // SUCCESS SFX
        SFXManager.instance.PlaySFX(
            SFXManager.instance.success
        );

        if (confirmButton != null)
        {
            confirmButton.SetActive(false);
        }

        if (restartButton != null)
        {
            restartButton.SetActive(false);
        }
    }
}