using UnityEngine;
using System.Collections;

public class BounceEffect : MonoBehaviour
{
    public void PlayBounce()
    {
        StopAllCoroutines();

        StartCoroutine(Bounce());
    }

    IEnumerator Bounce()
    {
        Vector3 originalScale =
            transform.localScale;

        Vector3 biggerScale =
            originalScale * 1.1f;

        float duration = 0.08f;

        float time = 0;

        // MEMBESAR
        while (time < duration)
        {
            transform.localScale =
                Vector3.Lerp(
                    originalScale,
                    biggerScale,
                    time / duration
                );

            time += Time.deltaTime;

            yield return null;
        }

        transform.localScale =
            biggerScale;

        time = 0;

        // KEMBALI NORMAL
        while (time < duration)
        {
            transform.localScale =
                Vector3.Lerp(
                    biggerScale,
                    originalScale,
                    time / duration
                );

            time += Time.deltaTime;

            yield return null;
        }

        transform.localScale =
            originalScale;
    }
}