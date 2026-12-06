using System; // <--- NEW: Required for Actions/Callbacks
using System.Collections;
using UnityEngine;
using TMPro;
using StarterAssets;

public class DialogueManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI nameText;

    [Tooltip("Optional: the box/background behind the name. Drag it here if you want it hidden when a dialogue has no speaker name (e.g. the player's own thoughts).")]
    public GameObject nameBox; // NEW

    public TextMeshProUGUI dialogueText;
    public float typingSpeed = 0.04f;

    [Header("Scripts")]
    public MonoBehaviour interactScript;
    public FirstPersonController playerController;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip voiceBlip;

    [HideInInspector] public bool isTyping = false;

    // --- NEW: The "Flare Gun" that will signal when dialogue is done ---
    public Action onDialogueFinished;

    private string[] sentences;
    private int currentLineIndex = 0;
    private string currentSentenceText = "";
    private Coroutine typingCoroutine;
    private bool canProceed = false;

    void Start()
    {
        dialoguePanel.SetActive(false);
    }

    void Update()
    {
        if (dialoguePanel.activeInHierarchy && canProceed && Input.GetKeyDown(KeyCode.F))
        {
            if (isTyping)
            {
                CompleteSentence();
            }
            else
            {
                DisplayNextSentence();
            }
        }
    }

    public void StartDialogue(string npcName, string[] dialogueLines)
    {
        dialoguePanel.SetActive(true);
        canProceed = false;

        // NEW: no speaker name = hide the name (and its box), so it reads as the player's own thoughts
        bool hasName = !string.IsNullOrEmpty(npcName);
        if (nameBox != null) nameBox.SetActive(hasName);
        nameText.gameObject.SetActive(hasName);

        nameText.text = npcName;
        sentences = dialogueLines;
        currentLineIndex = 0;

        if (interactScript != null) interactScript.enabled = false;
        if (playerController != null) playerController.enabled = false;

        DisplayNextSentence();
        StartCoroutine(UnlockInputDelay());
    }

    private IEnumerator UnlockInputDelay()
    {
        yield return new WaitForSeconds(0.2f);
        canProceed = true;
    }

    public void DisplayNextSentence()
    {
        if (currentLineIndex < sentences.Length)
        {
            currentSentenceText = sentences[currentLineIndex];

            if (typingCoroutine != null) StopCoroutine(typingCoroutine);
            typingCoroutine = StartCoroutine(TypeSentence(currentSentenceText));

            currentLineIndex++;
        }
        else
        {
            EndDialogue();
        }
    }

    public void CompleteSentence()
    {
        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        dialogueText.text = currentSentenceText;
        isTyping = false;
    }

    public void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        StartCoroutine(RestoreInteraction());
    }

    private IEnumerator RestoreInteraction()
    {
        // Wait 1 frame so Unity processes the UI closing smoothly
        yield return null;

        if (interactScript != null) interactScript.enabled = true;
        if (playerController != null) playerController.enabled = true;

        // --- NEW: Fire the flare gun to tell other scripts the text is done! ---
        if (onDialogueFinished != null)
        {
            onDialogueFinished.Invoke();
            onDialogueFinished = null; // Reset it so it doesn't accidentally trigger for other NPCs
        }
    }

    private IEnumerator TypeSentence(string sentence)
    {
        isTyping = true;
        dialogueText.text = "";
        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter;
            
            if (!char.IsWhiteSpace(letter) && !char.IsPunctuation(letter) && audioSource != null && voiceBlip != null)
            {
                audioSource.pitch = UnityEngine.Random.Range(0.95f, 1.05f);
                audioSource.PlayOneShot(voiceBlip);
            }

            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }
}