using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static class Juice
{
    // Helper to move UI or Objects smoothly
    public static IEnumerator MoveToPosition(Transform target, Vector3 start, Vector3 end, float duration)
    {
        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime / duration;
            target.position = Vector3.Lerp(start, end, SmoothStep(t));
            yield return null;
        }
        target.position = end;
    }

    // Helper to Flash Material Color (Damage Effect)
    public static IEnumerator FlashColor(Renderer renderer, Color hitColor, Color normalColor, float duration)
    {
        float t = 0;
        // Flash to hit color
        while(t < 1)
        {
            t += Time.deltaTime / (duration / 2);
            renderer.material.color = Color.Lerp(normalColor, hitColor, t);
            yield return null;
        }
        t = 0;
        // Flash back
        while (t < 1)
        {
            t += Time.deltaTime / (duration / 2);
            renderer.material.color = Color.Lerp(hitColor, normalColor, t);
            yield return null;
        }
        renderer.material.color = normalColor;
    }

    // Helper for UI Counter (0.. 1.. 2..)
    public static IEnumerator CountUp(TMP_Text text, int startVal, int endVal, float duration)
    {
        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime / duration;
            int current = (int)Mathf.Lerp(startVal, endVal, t);
            text.text = current.ToString();
            yield return null;
        }
        text.text = endVal.ToString();
    }

    // Helper for Camera Shake
    public static IEnumerator Shake(Transform camTransform, float duration, float magnitude)
    {
        Vector3 originalPos = camTransform.localPosition;
        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;
            camTransform.localPosition = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);
            elapsed += Time.deltaTime;
            yield return null;
        }
        camTransform.localPosition = originalPos;
    }

    // Custom Easing (SmoothStep)
    private static float SmoothStep(float t) { return t * t * (3f - 2f * t); }
}