using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class FlowerRewardFlyer : MonoBehaviour
{
    private static FlowerRewardFlyer instance;

    private readonly List<FlyingFlower> flowers = new List<FlyingFlower>();
    private Texture2D flowerIcon;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        flowerIcon = Resources.Load<Texture2D>("UI/flower_currency");
    }

    public static void FlyFromWorld(Vector3 worldPosition, int amount)
    {
        if (instance == null)
        {
            GameObject obj = new GameObject("FlowerRewardFlyer");
            instance = obj.AddComponent<FlowerRewardFlyer>();
        }

        instance.StartCoroutine(instance.FlyRoutine(worldPosition, amount));
    }

    private IEnumerator FlyRoutine(Vector3 worldPosition, int amount)
    {
        Camera mainCamera = Camera.main;
        Vector2 start = mainCamera != null
            ? (Vector2)mainCamera.WorldToScreenPoint(worldPosition)
            : new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);

        start.y = Screen.height - start.y;
        Vector2 end = new Vector2(88f, 54f);
        float time = 0f;

        while (time < 0.75f)
        {
            time += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(time / 0.75f);
            Vector2 arc = Vector2.up * Mathf.Sin(t * Mathf.PI) * 80f;
            Vector2 position = Vector2.Lerp(start, end, t) - arc;
            flowers.Add(new FlyingFlower(position, 1f - t));
            yield return null;
        }

        FlowerWallet.Add(amount);
    }

    private void OnGUI()
    {
        if (flowerIcon == null)
            return;

        for (int i = flowers.Count - 1; i >= 0; i--)
        {
            FlyingFlower flower = flowers[i];
            if (flower.alpha <= 0.02f)
            {
                flowers.RemoveAt(i);
                continue;
            }

            Color old = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, flower.alpha);
            float size = Mathf.Lerp(66f, 126f, flower.alpha);
            GUI.DrawTexture(new Rect(flower.position.x - size * 0.5f, flower.position.y - size * 0.5f, size, size), flowerIcon);
            GUI.color = old;

            flower.alpha -= Time.unscaledDeltaTime * 2.2f;
            flowers[i] = flower;
        }
    }

    private struct FlyingFlower
    {
        public Vector2 position;
        public float alpha;

        public FlyingFlower(Vector2 position, float alpha)
        {
            this.position = position;
            this.alpha = alpha;
        }
    }
}
