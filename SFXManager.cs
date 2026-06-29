using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager instance;

    private AudioSource audioSource;

    [Header("SFX")]
    public AudioClip buttonClick;
    public AudioClip placeItem;
    public AudioClip success;

    [Header("COUNTDOWN")]
    public AudioClip count5;
    public AudioClip count4;
    public AudioClip count3;
    public AudioClip count2;
    public AudioClip count1;

    void Awake()
    {
        instance = this;

        audioSource =
            GetComponent<AudioSource>();
    }

    public void PlaySFX(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }
}