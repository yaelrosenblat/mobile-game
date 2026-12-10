using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Mounted on the Home scene's safe area. All controls use its scaled portrait coordinates.
public sealed class AccountSettingsView : MonoBehaviour
{
    private static readonly Color Paper = new Color32(249, 246, 232, 255);
    private static readonly Color Ink = new Color32(29, 55, 46, 255);
    private static readonly Color Green = new Color32(42, 105, 76, 255);
    private RectTransform panel;
    private TMP_InputField username;
    private TMP_InputField password;
    private TMP_Text identity;
    private TMP_Text status;
    private TMP_Text feedback;
    private Button create;
    private Button signIn;
    private Button close;
    private bool submitting;
    private string displayedPlayerId;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Register()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "home") return;
        var root = new GameObject("Account Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = .5f;
        var safe = Area(root.transform, "Account Safe Area", 0, 0, 1, 1);
        safe.gameObject.AddComponent<SafeAreaFitter>();
        safe.gameObject.AddComponent<AccountSettingsView>();
    }

    private void Start()
    {
        var parent = (RectTransform)transform;
        Button settings = MakeButton(parent, "Account", .03f, .91f, .30f, .98f);
        panel = Area(parent, "Account settings", 0, 0, 1, 1);
        panel.gameObject.AddComponent<Image>().color = Paper;
        Label(panel, "Account", .08f, .84f, .92f, .94f, 72);
        identity = Label(panel, "", .08f, .73f, .92f, .82f, 44);
        status = Label(panel, "", .08f, .67f, .92f, .73f, 38);
        Label(panel, "Username", .1f, .59f, .9f, .65f, 36);
        username = Field("Username", .51f, false);
        Label(panel, "Password", .1f, .44f, .9f, .50f, 36);
        password = Field("Password", .36f, true);
        create = MakeButton(panel, "Create account", .10f, .25f, .49f, .33f);
        signIn = MakeButton(panel, "Sign in", .51f, .25f, .90f, .33f);
        feedback = Label(panel, "", .08f, .14f, .92f, .24f, 36);
        close = MakeButton(panel, "Back", .24f, .04f, .76f, .12f);

        settings.onClick.AddListener(() =>
        {
            panel.gameObject.SetActive(true);
            feedback.text = "New password: 8–30 characters with uppercase, lowercase, a number and a symbol.";
            RefreshStatus();
        });
        close.onClick.AddListener(() =>
        {
            password.SetTextWithoutNotify("");
            feedback.text = "";
            panel.gameObject.SetActive(false);
        });
        create.onClick.AddListener(() => Submit(true));
        signIn.onClick.AddListener(() => Submit(false));
        panel.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (panel != null && panel.gameObject.activeSelf)
            RefreshStatus();
    }

    private void RefreshStatus()
    {
        identity.text = "Player ID\n" + Ugs.PlayerId;
        var save = Services.Save as CloudSaveGameService;
        status.text = save != null && save.CloudReady ? "Cloud synchronized" : "Local progress / sync pending";
    }

    private async void Submit(bool register)
    {
        if (submitting) return;
        submitting = true;
        create.interactable = signIn.interactable = close.interactable = false;
        string secret = password.text;
        password.SetTextWithoutNotify("");
        feedback.text = "Connecting…";
        try
        {
            string result = await Ugs.UseAccountAsync(username.text, secret, register);
            if (this != null) feedback.text = result;
        }
        catch (System.Exception)
        {
            if (this != null) feedback.text = "Account request failed. Please try again.";
        }
        finally
        {
            if (this != null)
            {
                create.interactable = signIn.interactable = close.interactable = true;
                submitting = false;
            }
        }
    }

    private TMP_InputField Field(string title, float bottom, bool mask)
    {
        var root = Area(panel, title, .10f, bottom, .90f, bottom + .08f);
        root.gameObject.SetActive(false);
        var background = root.gameObject.AddComponent<Image>();
        background.color = Color.white;
        var viewport = Area(root, "Text area", .04f, .04f, .96f, .96f);
        viewport.gameObject.AddComponent<RectMask2D>();
        var value = Label(viewport, "", 0, 0, 1, 1, 44);
        value.enableAutoSizing = false;
        value.alignment = TextAlignmentOptions.MidlineLeft;
        var field = root.gameObject.AddComponent<TMP_InputField>();
        field.targetGraphic = background;
        field.textViewport = viewport;
        field.textComponent = value;
        field.contentType = mask ? TMP_InputField.ContentType.Password : TMP_InputField.ContentType.Standard;
        field.lineType = TMP_InputField.LineType.SingleLine;
        root.gameObject.SetActive(true);
        return field;
    }

    private static Button MakeButton(Transform parent, string caption, float left, float bottom, float right, float top)
    {
        var rect = Area(parent, caption, left, bottom, right, top);
        var background = rect.gameObject.AddComponent<Image>();
        background.color = Green;
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = background;
        Label(rect, caption, .04f, .06f, .96f, .94f, 48).color = Color.white;
        return button;
    }

    private static TextMeshProUGUI Label(Transform parent, string text, float left, float bottom, float right, float top, int size)
    {
        var label = Area(parent, "Label", left, bottom, right, top).gameObject.AddComponent<TextMeshProUGUI>();
        label.fontSize = label.fontSizeMax = size;
        label.fontSizeMin = 20;
        label.enableAutoSizing = true;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        label.color = Ink;
        label.text = text;
        return label;
    }

    private static RectTransform Area(Transform parent, string name, float left, float bottom, float right, float top)
    {
        var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rect.SetParent(parent, false);
        rect.anchorMin = new Vector2(left, bottom);
        rect.anchorMax = new Vector2(right, top);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return rect;
    }
}
