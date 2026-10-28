using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Put this on an empty GameObject called "SettingsManager" in your StartScreen scene.
// It builds its own settings panel in code. Wire your Settings button's OnClick to OpenSettings().
// Choices are saved with PlayerPrefs and re-applied every time the game starts.
public class SettingsManager : MonoBehaviour
{
    private const string FpsKey = "Settings_TargetFps";
    private const string FullscreenKey = "Settings_Fullscreen";
    private const int WindowedWidth = 1280;
    private const int WindowedHeight = 720;

    private GameObject panel;
    private int currentFps;
    private bool isFullscreen;

    private Image fps30Bg, fps60Bg, fullscreenBg, windowedBg;
    private TextMeshProUGUI fps30Text, fps60Text, fullscreenText, windowedText;

    // Runs once when the game starts, so saved settings apply even before anyone opens the menu
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void ApplySavedSettingsOnStartup()
    {
        ApplyFps(PlayerPrefs.GetInt(FpsKey, 60));

        if (PlayerPrefs.HasKey(FullscreenKey))
        {
            ApplyDisplayMode(PlayerPrefs.GetInt(FullscreenKey) == 1);
        }
    }

    private void Awake()
    {
        currentFps = PlayerPrefs.GetInt(FpsKey, 60);
        isFullscreen = PlayerPrefs.HasKey(FullscreenKey)
            ? PlayerPrefs.GetInt(FullscreenKey) == 1
            : Screen.fullScreen;

        BuildUI();
        RefreshButtons();
        panel.SetActive(false);
    }

    // Wire the main menu's Settings button to this
    public void OpenSettings()
    {
        panel.SetActive(true);
    }

    // Wired to the Back button inside the panel
    public void CloseSettings()
    {
        panel.SetActive(false);
    }

    private void SetFps(int fps)
    {
        currentFps = fps;
        PlayerPrefs.SetInt(FpsKey, fps);
        PlayerPrefs.Save();
        ApplyFps(fps);
        RefreshButtons();
    }

    private void SetFullscreen(bool fullscreen)
    {
        isFullscreen = fullscreen;
        PlayerPrefs.SetInt(FullscreenKey, fullscreen ? 1 : 0);
        PlayerPrefs.Save();
        ApplyDisplayMode(fullscreen);
        RefreshButtons();
    }

    private static void ApplyFps(int fps)
    {
        // If vSync is on, Unity ignores targetFrameRate, so switch it off first
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = fps;
    }

    // Note: the Game view inside the Unity editor ignores this. It only shows in a built game.
    private static void ApplyDisplayMode(bool fullscreen)
    {
        if (fullscreen)
        {
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        }
        else
        {
            Screen.SetResolution(WindowedWidth, WindowedHeight, FullScreenMode.Windowed);
        }
    }

    // Selected option = white button with black text, unselected = dark button with white text
    private void RefreshButtons()
    {
        Style(fps30Bg, fps30Text, currentFps == 30);
        Style(fps60Bg, fps60Text, currentFps == 60);
        Style(fullscreenBg, fullscreenText, isFullscreen);
        Style(windowedBg, windowedText, !isFullscreen);
    }

    private static void Style(Image bg, TextMeshProUGUI text, bool selected)
    {
        bg.color = selected ? Color.white : new Color(0.25f, 0.25f, 0.25f, 1f);
        text.color = selected ? Color.black : Color.white;
    }

    // ---------- UI built in code ----------

    private void BuildUI()
    {
        GameObject canvasGO = new GameObject("SettingsCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.transform.SetParent(transform, false);

        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;

        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // The panel itself
        panel = new GameObject("SettingsPanel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvasGO.transform, false);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(900f, 700f);
        panelRect.anchoredPosition = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.92f);

        Transform p = panel.transform;
        Color sectionColor = new Color(0.8f, 0.8f, 0.8f, 1f);

        CreateLabel(p, "SETTINGS", 64, new Vector2(0f, 270f), new Vector2(800f, 90f), Color.white);

        CreateLabel(p, "FRAME RATE", 40, new Vector2(0f, 130f), new Vector2(800f, 60f), sectionColor);
        CreateButton(p, "30 FPS", new Vector2(-170f, 50f), new Vector2(300f, 90f), () => SetFps(30), out fps30Bg, out fps30Text);
        CreateButton(p, "60 FPS", new Vector2(170f, 50f), new Vector2(300f, 90f), () => SetFps(60), out fps60Bg, out fps60Text);

        CreateLabel(p, "DISPLAY", 40, new Vector2(0f, -70f), new Vector2(800f, 60f), sectionColor);
        CreateButton(p, "FULLSCREEN", new Vector2(-170f, -150f), new Vector2(300f, 90f), () => SetFullscreen(true), out fullscreenBg, out fullscreenText);
        CreateButton(p, "WINDOWED", new Vector2(170f, -150f), new Vector2(300f, 90f), () => SetFullscreen(false), out windowedBg, out windowedText);

        Image backBg;
        TextMeshProUGUI backText;
        CreateButton(p, "BACK", new Vector2(0f, -270f), new Vector2(300f, 90f), CloseSettings, out backBg, out backText);
        backBg.color = new Color(0.55f, 0.1f, 0.1f, 1f);
        backText.color = Color.white;
    }

    private TextMeshProUGUI CreateLabel(Transform parent, string text, int size, Vector2 pos, Vector2 boxSize, Color color)
    {
        GameObject go = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = boxSize;
        rt.anchoredPosition = pos;

        TextMeshProUGUI label = go.GetComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = size;
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.Center;
        label.color = color;
        label.raycastTarget = false;
        return label;
    }

    private void CreateButton(Transform parent, string label, Vector2 pos, Vector2 size, UnityAction onClick, out Image bg, out TextMeshProUGUI text)
    {
        GameObject go = new GameObject(label + " Button", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size;
        rt.anchoredPosition = pos;

        bg = go.GetComponent<Image>();

        Button btn = go.GetComponent<Button>();
        btn.targetGraphic = bg;
        btn.transition = Selectable.Transition.None; // we colour the buttons ourselves
        btn.onClick.AddListener(onClick);

        text = CreateLabel(go.transform, label, 36, Vector2.zero, size, Color.white);
    }
}