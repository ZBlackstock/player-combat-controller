using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FadeBlack : MonoBehaviour
{
    private Image img;
    public static FadeBlack Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        img = GetComponent<Image>();
    }

    private void Start()
    {
        SetAlphaMax();
        Fade(false, 1.5f);
    }

    public void Fade(bool visible)
    {
        StopAllCoroutines();
        StartCoroutine(FadeSequence(visible, 0));
    }

    public void Fade(bool visible, float delay)
    {
        StopAllCoroutines();
        StartCoroutine(FadeSequence(visible, delay));
    }

    private IEnumerator FadeSequence(bool visible, float delay)
    {
        float delayTimer = 0;
        while (delayTimer < delay)
        {
            delayTimer += Time.unscaledDeltaTime;
            yield return null;
        }

        float alpha = img.color.a;
        float startAlpha = alpha;
        float endAlpha = visible ? 1 : 0;
        float timer = 0;
        float duration = 1.5f;

        while (alpha != endAlpha)
        {
            alpha = Mathf.Lerp(startAlpha, endAlpha, timer / duration);
            img.color = new Color(img.color.r, img.color.g, img.color.b, alpha);
            timer += Time.unscaledDeltaTime;
            yield return null;
        }
    }


    public bool IsAlphaMax()
    {
        return img.color.a == 1;
    }

    public bool IsAlphaMin()
    {
        return img.color.a == 0;
    }

    public void SetAlphaMax()
    {
        img.color = new Color(img.color.r, img.color.g, img.color.b, 1);
    }

    public void SetAlphaMin()
    {
        img.color = new Color(img.color.r, img.color.g, img.color.b, 0);
    }
}
