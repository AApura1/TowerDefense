using UnityEngine;
using System.Collections;

public class CoinBehavior : MonoBehaviour
{
    public void StartFly(int value)
    {
        StartCoroutine(FlyRoutine(value));
    }

    IEnumerator FlyRoutine(int value)
    {
        // 1. Convert World Position to Screen Position
        Vector3 startScreenPos = Camera.main.WorldToScreenPoint(transform.position);
        
        // 2. Create a temporary UI Image to represent the coin flying
        GameObject uiCoin = new GameObject("FlyingCoin");
        uiCoin.transform.SetParent(GameManager.Instance.canvas.transform);
        UnityEngine.UI.Image img = uiCoin.AddComponent<UnityEngine.UI.Image>();
        img.color = Color.yellow; // Or set sprite
        
        RectTransform rt = uiCoin.GetComponent<RectTransform>();
        rt.position = startScreenPos;

        // 3. Fly to the UI Counter
        Vector3 targetPos = GameManager.Instance.coinCounterUI.position;
        
        float t = 0;
        while(t < 1)
        {
            t += Time.deltaTime * 2f;
            rt.position = Vector3.Lerp(startScreenPos, targetPos, t * t); // Ease In
            yield return null;
        }

        // 4. Arrived
        Destroy(uiCoin);
        Destroy(gameObject); // Destroy the world object
        
        // 5. Add Gold with counting effect
        GameManager.Instance.AddGold(value);
    }
}