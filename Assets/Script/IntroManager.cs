using System.Collections;
using StarterAssets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Put this on an empty GameObject called "IntroManager" in your MAIN game scene.
// The game starts on a black screen that covers everything (task preview, cash, crosshair...).
// Only the intro text shows, typed out one line at a time. Press F to continue.
// When the last line is done, the text fades out and the black fades away to reveal the game.
public class IntroManager : MonoBehaviour
{
    [Header("Intro Lines")]
    [Tooltip("Each entry is one screen of text. Press F to move to the next one.")]
    [TextArea(2, 5)]
    [SerializeField]
    private string[] introLines =
    {
        "September 30, 1998. It's the day I will never forget."
    };

    [Header("Text")]
    [SerializeField] private int fontSize = 56;
    [SerializeField] private float typingSpeed = 0.05f;
    [SerializeField] private bool showContinueHint = true;
    [SerializeField] private string continueHint = "[F] Continue";

    [Header("Timing (seconds)")]
    [Tooltip("How long the screen stays black before the first line starts typing.")]
    [SerializeField] private float startDelay = 1.5f;
    [SerializeField] private float textFadeOutDuration = 1f;
    [SerializeField] private float revealDuration = 2f;

    private GameObject canvasGO;
    private CanvasGroup blackGroup;
    private TextMeshProUGUI introText;
    private TextMeshProUGUI hintText;

    // Built in Awake so the screen is black from the very first frame (no flash of the game)
    private void Awake()
    {
        BuildUI();
    }

    private IEnumerator Start()
    {
        // Freeze the player while the intro plays (same two scripts the dialogue box freezes)
        FirstPersonController controller = FindAnyObjectByType<FirstPersonController>();
        PlayerInteract interact = FindAnyObjectByType<PlayerInteract>();
        if (controller != null) controller.enabled = false;
        if (interact != null) interact.enabled = false;

        yield return new WaitForSecondsRealtime(startDelay);

        if (introLines != null)
        {
            foreach (string line in introLines)
            {
                yield return ShowLine(line);
            }
        }

        yield return FadeText(1f, 0f, textFadeOutDuration);

        // Give control back as the game is revealed
        if (controller != null) controller.enabled = true;
        if (interact != null) interact.enabled = true;

        yield return FadeBlack(1f, 0f, revealDuration);

        canvasGO.SetActive(false);
    }

    private IEnumerator ShowLine(string line)
    {
        introText.text = "";
        SetTextAlpha(introText, 1f);
        hintText.gameObject.SetActive(false);

        // Type the line out. Pressing F while it's typing shows the whole line at once.
        float timer = 0f;
        int shown = 0;
        while (shown < line.Length)
        {
            if (Input.GetKeyDown(KeyCode.F)) break;

            timer += Time.unscaledDeltaTime;
            while (timer >= typingSpeed && shown < line.Length)
            {
                timer -= typingSpeed;
                shown++;
            }

            introText.text = line.Substring(0, shown);
            yield return null;
        }

        introText.text = line;
        yield return null; // so the F press that skipped the typing isn't counted twice

        if (showContinueHint) hintText.gameObject.SetActive(true);

        // Wait for F to continue
        while (!Input.GetKeyDown(KeyCode.F)) yield return null;

        hintText.gameObject.SetActive(false);
        yield return null;
    }

    private IEnumerator FadeText(float from, float to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            SetTextAlpha(introText, Mathf.Lerp(from, to, elapsed / duration));
            yield return null;
        }
        SetTextAlpha(introText, to);
    }

    private IEnumerator FadeBlack(float from, float to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            blackGroup.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }
        blackGroup.alpha = to;
    }

    private static void SetTextAlpha(TextMeshProUGUI text, float alpha)
    {
        Color c = text.color;
        c.a = alpha;
        text.color = c;
    }

    // ---------- UI built in code ----------

    private void BuildUI()
    {
        canvasGO = new GameObject("IntroCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.transform.SetParent(transform, false);

        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1500; // above every other UI, so it hides the task preview and cash

        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // Full-screen black
        GameObject blackGO = new GameObject("Black", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        blackGO.transform.SetParent(canvasGO.transform, false);
        Stretch(blackGO.GetComponent<RectTransform>(), 0f);
        blackGO.GetComponent<Image>().color = Color.black;
        blackGroup = blackGO.GetComponent<CanvasGroup>();
        blackGroup.alpha = 1f;

        // The intro text, centred
        GameObject textGO = new GameObject("IntroText", typeof(RectTransform), typeof(TextMeshProUGUI));
        textGO.transform.SetParent(blackGO.transform, false);
        Stretch(textGO.GetComponent<RectTransform>(), 250f);
        introText = textGO.GetComponent<TextMeshProUGUI>();
        introText.alignment = TextAlignmentOptions.Center;
        introText.fontSize = fontSize;
        introText.color = Color.white;
        introText.raycastTarget = false;
        introText.text = "";

        // Small "[F] Continue" hint at the bottom
        GameObject hintGO = new GameObject("ContinueHint", typeof(RectTransform), typeof(TextMeshProUGUI));
        hintGO.transform.SetParent(blackGO.transform, false);
        RectTransform hintRect = hintGO.GetComponent<RectTransform>();
        hintRect.anchorMin = new Vector2(0.5f, 0f);
        hintRect.anchorMax = new Vector2(0.5f, 0f);
        hintRect.pivot = new Vector2(0.5f, 0f);
        hintRect.anchoredPosition = new Vector2(0f, 80f);
        hintRect.sizeDelta = new Vector2(800f, 60f);
        hintText = hintGO.GetComponent<TextMeshProUGUI>();
        hintText.alignment = TextAlignmentOptions.Center;
        hintText.fontSize = 30;
        hintText.color = new Color(0.6f, 0.6f, 0.6f, 1f);
        hintText.raycastTarget = false;
        hintText.text = continueHint;
        hintGO.SetActive(false);
    }

    private static void Stretch(RectTransform rt, float padding)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(padding, padding);
        rt.offsetMax = new Vector2(-padding, -padding);
    }
}