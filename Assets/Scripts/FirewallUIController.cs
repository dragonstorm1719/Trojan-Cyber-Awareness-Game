using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class FirewallUIController : MonoBehaviour
{
    [Header("Firewall Sprites")]
    public Sprite lockedSprite;
    public Sprite unlockedSprite;

    [Header("Timing")]
    public float unlockDelay = 5f;

    [Header("References")]
    public EnemyWipe enemyWipe;
    public TMP_Text unlockingText;     // "Unlocking Firewall..."
    public TMP_Text securedText;       // "System Secured"
    public GameObject nextButton;      // Next button object
    public Image flashOverlay;         // full-screen UI Image
    public Image progressFill;         // optional: filled image (progress bar)

    [Header("Audio")]
    public AudioSource sfxSource;
    public AudioClip unlockSfx;

    [Header("Fades")]
    public float textFadeDuration = 0.8f;
    public float flashDuration = 0.15f;

    private Image firewallImage;
    private bool unlocked;

    private void Awake()
    {
        firewallImage = GetComponent<Image>();
    }

    private void Start()
    {
        // Initial states
        if (firewallImage != null && lockedSprite != null)
            firewallImage.sprite = lockedSprite;

        if (nextButton != null)
            nextButton.SetActive(false);

        if (securedText != null)
            SetTextAlpha(securedText, 0f);

        if (flashOverlay != null)
            SetImageAlpha(flashOverlay, 0f);

        if (progressFill != null)
            progressFill.fillAmount = 0f;

        if (enemyWipe != null)
            enemyWipe.OnWipeComplete += HandleWipeComplete;

        StartCoroutine(Sequence());
    }

    private void OnDestroy()
    {
        if (enemyWipe != null)
            enemyWipe.OnWipeComplete -= HandleWipeComplete;
    }

    private IEnumerator Sequence()
    {
        // Fill progress during unlockDelay
        float t = 0f;
        while (t < unlockDelay)
        {
            t += Time.deltaTime;

            if (progressFill != null)
                progressFill.fillAmount = Mathf.Clamp01(t / unlockDelay);

            yield return null;
        }

        // Unlock moment
        UnlockFirewallNow();

        if (flashOverlay != null)
            StartCoroutine(FlashWhite());

        // Fade out "Unlocking Firewall..."
        if (unlockingText != null)
            StartCoroutine(FadeText(unlockingText, 1f, 0f, textFadeDuration));

        // Wipe enemies (or continue if none)
        if (enemyWipe != null)
            enemyWipe.WipeEnemies();
        else
            HandleWipeComplete();
    }

    private void UnlockFirewallNow()
    {
        if (unlocked) return;
        unlocked = true;

        if (firewallImage != null && unlockedSprite != null)
            firewallImage.sprite = unlockedSprite;

        if (sfxSource != null && unlockSfx != null)
            sfxSource.PlayOneShot(unlockSfx);
    }

    private IEnumerator FlashWhite()
    {
        // quick flash in
        SetImageAlpha(flashOverlay, 1f);
        yield return new WaitForSeconds(flashDuration);

        // quick fade out
        float t = 0f;
        while (t < flashDuration)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(1f, 0f, t / flashDuration);
            SetImageAlpha(flashOverlay, a);
            yield return null;
        }

        SetImageAlpha(flashOverlay, 0f);
    }

    private void HandleWipeComplete()
    {
        // Fade in "System Secured"
        if (securedText != null)
            StartCoroutine(FadeText(securedText, 0f, 1f, textFadeDuration));

        // Show Next button
        if (nextButton != null)
            nextButton.SetActive(true);
    }

    private IEnumerator FadeText(TMP_Text text, float from, float to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(from, to, t / duration);
            SetTextAlpha(text, a);
            yield return null;
        }
        SetTextAlpha(text, to);
    }

    private void SetTextAlpha(TMP_Text text, float a)
    {
        Color c = text.color;
        c.a = a;
        text.color = c;
    }

    private void SetImageAlpha(Image img, float a)
    {
        Color c = img.color;
        c.a = a;
        img.color = c;
    }

    // ---- BUTTON: NEXT ----
    public void NextScene()
    {
        Time.timeScale = 1f; // safety
        int next = SceneManager.GetActiveScene().buildIndex + 1;

        if (next < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(next);
        else
            SceneManager.LoadScene(0); // fallback to MainMenu
    }
}
