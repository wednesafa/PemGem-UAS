using UnityEngine;

public class UIButtonSFX : MonoBehaviour
{
    public void PlayButtonSound()
    {
        SFXManager.instance.PlaySFX(
            SFXManager.instance.buttonClick
        );
    }
}