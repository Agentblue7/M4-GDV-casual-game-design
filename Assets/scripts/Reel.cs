using UnityEngine;
using System.Collections;

public class Reel : MonoBehaviour
{
    public RectTransform reelStrip;
    public float spinSpeed = 1000f;

    public IEnumerator Spin(float duration)
    {
        float timer = 0f;

        while (timer < duration)
        {
            reelStrip.anchoredPosition += Vector2.down * spinSpeed * Time.deltaTime;

            timer += Time.deltaTime;

            yield return null;
        }
    }
}