using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.InputSystem;

public class StoryNarrator : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text narrationText;

    [Header("Lines")]
    [TextArea(2, 4)]
    [SerializeField] private string[] lines;

    [Header("Timing")]
    [SerializeField] private float charDelay = 0.03f;
    [SerializeField] private float lineHoldTime = 1.2f;

    [Header("Input (New Input System)")]
    [SerializeField] private Key fastForwardKey = Key.Space;
    [SerializeField] private Key skipKey = Key.Enter;

    [Header("After Story")]
    [SerializeField] private bool autoLoadNextScene = false;
    [SerializeField] private string nextSceneName = "Level1";

    private bool skipping = false;

    private void Start()
    {
        if (narrationText == null)
        {
            Debug.LogError("StoryNarrator: narrationText not assigned!");
            return;
        }

        if (lines == null || lines.Length == 0)
        {
            lines = new string[]
            {
                "INFECTION DETECTED...",
                "Your computer has been compromised by hostile code.",
                "Parkour through your system and avoid viral threats.",
                "Reach the Trojan Boss and shut it down.",
                "Final objective: UNLOCK THE FIREWALL."
            };
        }

        narrationText.text = "";
        StartCoroutine(PlayStory());
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current[skipKey].wasPressedThisFrame)
            skipping = true;
    }

    private IEnumerator PlayStory()
    {
        for (int i = 0; i < lines.Length; i++)
        {
            yield return TypeLine(lines[i]);
            if (skipping) break;

            yield return new WaitForSeconds(lineHoldTime);
            narrationText.text = "";
        }

        if (skipping)
            narrationText.text = string.Join("\n\n", lines);

        if (autoLoadNextScene)
        {
            yield return new WaitForSeconds(0.5f);
            SceneManager.LoadScene(nextSceneName);
        }
    }

    private IEnumerator TypeLine(string line)
    {
        narrationText.text = "";

        for (int c = 0; c < line.Length; c++)
        {
            if (skipping)
            {
                narrationText.text = line;
                yield break;
            }

            narrationText.text += line[c];

            bool fast = Keyboard.current != null && Keyboard.current[fastForwardKey].isPressed;
            float delay = fast ? charDelay * 0.2f : charDelay;

            yield return new WaitForSeconds(delay);
        }
    }
}
