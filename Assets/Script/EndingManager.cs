using System.Collections;
using StarterAssets;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Put this on an empty GameObject (e.g. "EndingManager" under your Manager object).
// It builds its own black screen and text in code, so there is nothing else to set up.
// ShopManager calls PlayEnding() when the medicine is bought.
public class EndingManager : MonoBehaviour
{
    public static EndingManager Instance;

    [Header("Ending Text (shown one after another)")]
    [SerializeField] private string[] endingLines = { "You saved your friend", "Thank you for playing" };
    [SerializeField] private int fontSize = 72;

    [Header("Timing (seconds)")]
    [SerializeField] private float fadeToBlackDuration = 2f;
    [SerializeField] private float pauseAfterBlack = 1f;
    [SerializeField] private float textFadeDuration = 1.5f;
    [SerializeField] private float textHoldDuration = 2.5f;

    [Header("Optional: Main Menu button")]
    [Tooltip("Leave empty for no button. Otherwise type the exact name of your main menu scene (it must be in the Build Settings scene list).")]
    [SerializeField] private string mainMenuSceneName = "";

    private CanvasGroup fadeGroup;
    private TextMeshProUGUI endingText;
    private bool hasStarted = false;

    private void Awake()
    {
        Instance = this;
        BuildUI();
    }

    // Call this to start the ending. Safe to call more than once.
    public void PlayEnding()
    {
        if (hasStarted) return;
        hasStarted = true;
        StartCoroutine(EndingSequence());
    }

    private IEnumerator EndingSequence()
    {
        FreezePlayer();

        // The "Buy Medicine" task text is no longer needed
        if (TaskManager.Instance != null) TaskManager.Instance.ClearTask();

        // Block clicks on anything underneath (e.g. the Buy button) while we fade
        fadeGroup.blocksRaycasts = true;
        fadeGroup.interactable = true;

        yield return FadeScreen(0f, 1f, fadeToBlackDuration);
        yield return new WaitForSecondsRealtime(pauseAfterBlack);

        for (int i = 0; i < endingLines.Length; i++)
        {
            endingText.text = endingLines[i];
            yield return FadeText(0f, 1f, textFadeDuration);
            yield return new WaitForSecondsRealtime(textHoldDuration);

            bool isLast = i == endingLines.Length - 1;
            if (!isLast)
            {
                yield return FadeText(1f, 0f, textFadeDuration);
                yield return new WaitForSecondsRealtime(0.5f);
            }
        }

        if (!string.IsNullOrEmpty(mainMenuSceneName))
        {
            ShowMainMenuButton();
        }
        else
        {
            Cursor.visible = false;
        }
    }

    // Same freeze the shop and minigames use, so the player can't walk around under the black screen
    private void FreezePlayer()
    {
        FirstPersonController controller = FindAnyObjectByType<FirstPersonController>();
        if (controller != null) controller.enabled = false;

        PlayerInteract interact = FindAnyObjectByType<PlayerInteract>();
        if (interact != null) interact.enabled = false;

        StarterAssetsInputs inputs = FindAnyObjectByType<StarterAssetsInputs>();
        if (inputs != null)
        {
            inputs.cursorLocked = false;
            inputs.cursorInputForLook = false;
        }

        Cursor.lockState = CursorLockMode.None;
    }

    private IEnumerator FadeScreen(float from, float to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            fadeGroup.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }
        fadeGroup.alpha = to;
    }

    private IEnumerator FadeText(float from, float to, float duration)
    {
        Color c = endingText.color;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            c.a = Mathf.Lerp(from, to, elapsed / duration);
            endingText.color = c;
            yield return null;
        }
        c.a = to;
        endingText.color = c;
    }

    // ---------- UI built in code ----------

    private void BuildUI()
    {
        GameObject canvasGO = new GameObject("EndingCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.transform.SetParent(transform, false);

        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000; // on top of every other UI

        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // Full-screen black panel (invisible until the ending starts)
        GameObject fadeGO = new GameObject("Fade", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        fadeGO.transform.SetParent(canvasGO.transform, false);
        Stretch(fadeGO.GetComponent<RectTransform>(), 0f);
        fadeGO.GetComponent<Image>().color = Color.black;

        fadeGroup = fadeGO.GetComponent<CanvasGroup>();
        fadeGroup.alpha = 0f;
        fadeGroup.blocksRaycasts = false;
        fadeGroup.interactable = false;

        // The ending text, centred
        GameObject textGO = new GameObject("EndingText", typeof(RectTransform), typeof(TextMeshProUGUI));
        textGO.transform.SetParent(fadeGO.transform, false);
        Stretch(textGO.GetComponent<RectTransform>(), 100f);

        endingText = textGO.GetComponent<TextMeshProUGUI>();
        endingText.alignment = TextAlignmentOptions.Center;
        endingText.fontSize = fontSize;
        endingText.color = new Color(1f, 1f, 1f, 0f);
        endingText.raycastTarget = false;
        endingText.text = "";
    }

    private void ShowMainMenuButton()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        GameObject btnGO = new GameObject("MainMenuButton", typeof(RectTransform), typeof(Image), typeof(Button));
        btnGO.transform.SetParent(fadeGroup.transform, false);

        RectTransform rt = btnGO.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, 120f);
        rt.sizeDelta = new Vector2(320f, 80f);

        Image img = btnGO.GetComponent<Image>();
        img.color = new Color(1f, 1f, 1f, 0.15f);

        Button btn = btnGO.GetComponent<Button>();
        btn.targetGraphic = img;

        GameObject labelGO = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        labelGO.transform.SetParent(btnGO.transform, false);
        Stretch(labelGO.GetComponent<RectTransform>(), 0f);

        TextMeshProUGUI label = labelGO.GetComponent<TextMeshProUGUI>();
        label.text = "Main Menu";
        label.fontSize = 36;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        label.raycastTarget = false;

        btn.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(mainMenuSceneName);
        });
    }

    private static void Stretch(RectTransform rt, float padding)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(padding, padding);
        rt.offsetMax = new Vector2(-padding, -padding);
    }
}