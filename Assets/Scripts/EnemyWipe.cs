using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EnemyWipe : MonoBehaviour
{
    public float fadeDuration = 1.5f;

    public event Action OnWipeComplete;

    private Image[] enemyImages;

    private void Awake()
    {
        enemyImages = GetComponentsInChildren<Image>(true);
    }

    public void WipeEnemies()
    {
        StartCoroutine(FadeOutAndDisable());
    }

    private IEnumerator FadeOutAndDisable()
    {
        float t = 0f;

        Color[] startColors = new Color[enemyImages.Length];
        for (int i = 0; i < enemyImages.Length; i++)
            startColors[i] = enemyImages[i].color;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);

            for (int i = 0; i < enemyImages.Length; i++)
            {
                if (enemyImages[i] == null) continue;
                Color c = startColors[i];
                c.a = alpha;
                enemyImages[i].color = c;
            }

            yield return null;
        }

        gameObject.SetActive(false);
        OnWipeComplete?.Invoke();
    }
}
