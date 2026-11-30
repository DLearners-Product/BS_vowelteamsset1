using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public static class Fading
{
    public static void OnFadeInAndScaleUP(GameObject obj, float time)
    {
        Image tempimg = obj.transform.GetComponent<Image>();
        tempimg.color = new Color(tempimg.color.r, tempimg.color.g, tempimg.color.b, 0f);
        tempimg.DOFade(1f, time).SetLink(obj);

        obj.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
        obj.transform.DOScale(new Vector3(1f, 1f, 1f), time).SetLink(obj);
    }

    public static void OnBubleFX(GameObject obj, float duration, Vector3 fromScaleValue, Vector3 toScaleValue)
    {
        obj.transform.localScale = fromScaleValue;
        obj.transform.DOScale(toScaleValue, duration).SetEase(Ease.OutBack).SetLink(obj);
    }
    public static void UIMoveAnim(GameObject obj, Vector2 xy, float time)
    {
        (obj.transform as RectTransform).DOAnchorPos(new Vector2(xy.x, xy.y), time, false).SetLink(obj);
    }
    public static void OnScaleIn(GameObject obj, float duration, Vector3 fromScaleValue, Vector3 toScaleValue)
    {
        obj.transform.localScale = fromScaleValue;
        obj.transform.DOScale(toScaleValue, duration).SetLink(obj);
    }
    public static void OnScaleOut(GameObject obj, float duration, Vector3 toScaleValue)
    {
        obj.transform.DOScale(toScaleValue, duration).SetLink(obj);
    }

    public static void OnFade(GameObject obj, float duration, float fromAlphaValue, float toAlphaValue)//
    {
        Image tempimg = obj.transform.GetComponent<Image>();
        tempimg.color = new Color(tempimg.color.r, tempimg.color.g, tempimg.color.b, fromAlphaValue);
        tempimg.DOFade(toAlphaValue, duration).SetLink(obj);
    }

    public static void OnShakeFX(GameObject obj, float duration, Vector3 strengh)
    {
        obj.transform.DOShakePosition(duration, strengh, 25).SetLink(obj);
    }

    public static IEnumerator LerpScoreRoutine(int fromValue, int toValue, TextMeshProUGUI change, float duration)
    {
        bool lerpOver = false;
        int gg = fromValue;
        DOTween.To(() => gg, x => gg = x, toValue, duration).OnComplete(() =>
        {
            lerpOver = true;
        }).SetLink(change.gameObject);
        while (!lerpOver)
        {
            change.text = gg.ToString();
            yield return null;
        }
    }
    public static IEnumerator LerpScoreRoutine(int fromValue, int toValue, Text change, float duration)
    {
        bool lerpOver = false;
        int gg = fromValue;
        DOTween.To(() => gg, x => gg = x, toValue, duration).OnComplete(() =>
        {
            lerpOver = true;
        }).SetLink(change.gameObject);
        while (!lerpOver)
        {
            change.text = gg.ToString();
            yield return null;
        }
    }

    public static void OnBreathingFX(Transform transform, float size, float time)
    {
        transform.DOScale(Vector3.one * size, time)
             .SetEase(Ease.InOutSine)
             .SetLoops(-1, LoopType.Yoyo).SetLink(transform.gameObject);
    }

    public static void FADE(Image img, float amount, float duration) => img.DOFade(amount, duration);
    public static void FADE(CanvasGroup cg, float amount, float duration) => cg.DOFade(amount, duration);


    public static void CLICK(Transform obj, float max = 1.2f, float normal = 1f, float maxTime = 0.5f, float normalTime = 0.5f, int repeatCount = 1)
    {
        Sequence sequence = DOTween.Sequence();

        for (int i = 0; i < repeatCount; i++)
        {
            sequence.Append(obj.DOScale(Vector3.one * max, maxTime));
            sequence.Append(obj.DOScale(Vector3.one * normal, normalTime));
        }

        sequence.Play();
    }


    static IEnumerator IENUM_CorrectScaleEffect(Transform obj)
    {
        for (int i = 0; i < 3; i++)
        {
            obj.DOScale(new Vector3(1.25f, 1.25f, 1), 0.5f);
            yield return new WaitForSeconds(0.25f);
            obj.DOScale(new Vector3(1, 1, 1), 0.5f);
            yield return new WaitForSeconds(0.25f);
        }
    }


    static IEnumerator IENUM_WrongShakeEffect(Transform obj)
    {
        Vector3 originalPos = obj.transform.position;

        for (int i = 0; i < 4; i++)
        {
            obj.DOMove(obj.position + new Vector3(0.25f, 0f, 0f), 0.1f);
            yield return new WaitForSeconds(0.1f);
            obj.DOMove(obj.position - new Vector3(0.25f, 0f, 0f), 0.1f);
            yield return new WaitForSeconds(0.1f);
        }

        obj.position = originalPos;
    }


    public static void ScaleInScaleOutInfinite(Transform obj, float targetScale, float speed)
    {
        // Step one: go from zero to targetScale
        // float initialDuration = Mathf.Abs(targetScale - obj.localScale.x) / speed;

        obj.DOScale(targetScale, 2f)
            .SetEase(Ease.InOutSine)
            .OnComplete(() =>
            {
            // Now start the infinite loop between one and targetScale
            float loopDuration = Mathf.Abs(targetScale - 1f) / speed;

            // Start from the current scale, which is already at targetScale
            obj.DOScale(1f, loopDuration)
                    .SetEase(Ease.InOutSine)
                    .SetLoops(-1, LoopType.Yoyo);
            });
    }

    public static void RotateInfinite(Transform obj, float speed)
    {
        float duration = 360f / speed;  // time needed for one full rotation

        obj.DORotate(new Vector3(0, 0, 360), duration, RotateMode.FastBeyond360)
            .SetEase(Ease.Linear)
            .SetLoops(-1);
    }
    public static string GetColoredFirstNChars(string text, Color color, int n = 2)
    {
        if (string.IsNullOrEmpty(text) || text.Length == 0 || n <= 0)
            return text;

        int charsToColor = Mathf.Min(n, text.Length);

        // Convert Color to hex string: #RRGGBBAA
        string colorHex = ColorUtility.ToHtmlStringRGBA(color);

        // Wrap first N chars with color rich text tag
        string firstN = $"<color=#{colorHex}>{text.Substring(0, charsToColor)}</color>";
        string rest = text.Substring(charsToColor);
        return firstN + rest;
    }

}