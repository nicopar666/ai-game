using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

public static class NpcChatUIBuilder
{
    const string DefaultPersona =
        "You are a friendly NPC in a fantasy village. Keep replies short and in character.";

    public static void BuildIfMissing(NpcChat npcChat)
    {
        if (npcChat == null || npcChat.HasUi)
            return;

#if UNITY_EDITOR
        TMP_PackageResourceImporter.ImportResources(true, true, false);
#endif

        EnsureEventSystem();
        var resources = GetTmpResources();

#if UNITY_EDITOR
        Undo.RegisterCompleteObjectUndo(npcChat, "Build NPC Chat UI");
#endif

        var canvasGo = new GameObject("ChatCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
#if UNITY_EDITOR
        Undo.RegisterCreatedObjectUndo(canvasGo, "Create Chat Canvas");
#endif

        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        var panel = CreateRectObject("ChatPanel", canvasGo.transform);
        panel.gameObject.AddComponent<Image>().color = new Color(0.08f, 0.08f, 0.1f, 0.92f);

        var panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0f, 0f);
        panelRect.anchorMax = new Vector2(0f, 0f);
        panelRect.pivot = new Vector2(0f, 0f);
        panelRect.sizeDelta = new Vector2(480f, 360f);
        panelRect.anchoredPosition = new Vector2(16f, 16f);

        var layout = panel.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(12, 12, 12, 12);
        layout.spacing = 8f;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        var header = CreateTextObject("Header", panel, resources, "NPC Chat", 22, FontStyles.Bold);
        AddLayoutElement(header.gameObject, preferredHeight: 32f);

        var scrollRect = CreateScrollLog(panel, resources, out var logText);
        AddLayoutElement(scrollRect.gameObject, flexibleHeight: 1f, minHeight: 180f);

        var statusText = CreateTextObject("StatusText", panel, resources, string.Empty, 14, FontStyles.Italic);
        statusText.color = new Color(0.75f, 0.75f, 0.75f, 1f);
        AddLayoutElement(statusText.gameObject, preferredHeight: 20f);

        var inputRow = CreateRectObject("InputRow", panel);
        var inputLayout = inputRow.gameObject.AddComponent<HorizontalLayoutGroup>();
        inputLayout.spacing = 8f;
        inputLayout.childControlWidth = true;
        inputLayout.childControlHeight = true;
        inputLayout.childForceExpandWidth = false;
        inputLayout.childForceExpandHeight = true;
        AddLayoutElement(inputRow.gameObject, preferredHeight: 40f);

        var inputFieldGo = TMP_DefaultControls.CreateInputField(resources);
        inputFieldGo.name = "MessageInput";
        inputFieldGo.transform.SetParent(inputRow, false);
        var inputField = inputFieldGo.GetComponent<TMP_InputField>();
        inputField.placeholder.GetComponent<TMP_Text>().text = "Type a message...";
        AddLayoutElement(inputFieldGo, flexibleWidth: 1f, minHeight: 36f);

        var sendButtonGo = TMP_DefaultControls.CreateButton(resources);
        sendButtonGo.name = "SendButton";
        sendButtonGo.transform.SetParent(inputRow, false);
        sendButtonGo.GetComponentInChildren<TMP_Text>().text = "Send";
        var sendButton = sendButtonGo.GetComponent<Button>();
        AddLayoutElement(sendButtonGo, preferredWidth: 88f, minHeight: 36f);

        npcChat.SetUiReferences(scrollRect, logText, inputField, sendButton, statusText);

#if UNITY_EDITOR
        EditorUtility.SetDirty(npcChat);
        EditorSceneManager.MarkSceneDirty(npcChat.gameObject.scene);
#endif
    }

    static ScrollRect CreateScrollLog(Transform parent, TMP_DefaultControls.Resources resources, out TMP_Text logText)
    {
        var scrollGo = CreateRectObject("LogScroll", parent);
        scrollGo.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.35f);

        var scrollRect = scrollGo.gameObject.AddComponent<ScrollRect>();
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;
        scrollRect.scrollSensitivity = 20f;

        var viewport = CreateRectObject("Viewport", scrollGo);
        viewport.gameObject.AddComponent<Image>().color = Color.clear;
        var mask = viewport.gameObject.AddComponent<Mask>();
        mask.showMaskGraphic = false;
        Stretch(viewport);

        var content = CreateRectObject("Content", viewport);
        var contentRect = content.GetComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0f, 1f);
        contentRect.anchorMax = new Vector2(1f, 1f);
        contentRect.pivot = new Vector2(0.5f, 1f);
        contentRect.anchoredPosition = Vector2.zero;
        contentRect.sizeDelta = new Vector2(0f, 0f);

        var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var logTextGo = TMP_DefaultControls.CreateText(resources);
        logTextGo.name = "LogText";
        logTextGo.transform.SetParent(content, false);
        logText = logTextGo.GetComponent<TextMeshProUGUI>();
        logText.text = string.Empty;
        logText.fontSize = 16;
        logText.alignment = TextAlignmentOptions.TopLeft;
        logText.textWrappingMode = TextWrappingModes.Normal;

        var logTextRect = logText.rectTransform;
        logTextRect.anchorMin = new Vector2(0f, 1f);
        logTextRect.anchorMax = new Vector2(1f, 1f);
        logTextRect.pivot = new Vector2(0.5f, 1f);
        logTextRect.anchoredPosition = Vector2.zero;
        logTextRect.sizeDelta = new Vector2(-16f, 0f);
        logTextGo.AddComponent<LayoutElement>().minWidth = 200f;

        scrollRect.viewport = viewport;
        scrollRect.content = content;
        Stretch(scrollGo);
        return scrollRect;
    }

    static TMP_Text CreateTextObject(
        string name,
        Transform parent,
        TMP_DefaultControls.Resources resources,
        string text,
        float fontSize,
        FontStyles fontStyle)
    {
        var textGo = TMP_DefaultControls.CreateText(resources);
        textGo.name = name;
        textGo.transform.SetParent(parent, false);
        var tmp = textGo.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.fontStyle = fontStyle;
        tmp.alignment = TextAlignmentOptions.MidlineLeft;
        return tmp;
    }

    static RectTransform CreateRectObject(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    static void Stretch(RectTransform rectTransform)
    {
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
    }

    static void AddLayoutElement(
        GameObject gameObject,
        float preferredHeight = -1f,
        float preferredWidth = -1f,
        float minHeight = -1f,
        float minWidth = -1f,
        float flexibleHeight = -1f,
        float flexibleWidth = -1f)
    {
        var layoutElement = gameObject.GetComponent<LayoutElement>();
        if (layoutElement == null)
            layoutElement = gameObject.AddComponent<LayoutElement>();

        if (preferredHeight >= 0f)
            layoutElement.preferredHeight = preferredHeight;
        if (preferredWidth >= 0f)
            layoutElement.preferredWidth = preferredWidth;
        if (minHeight >= 0f)
            layoutElement.minHeight = minHeight;
        if (minWidth >= 0f)
            layoutElement.minWidth = minWidth;
        if (flexibleHeight >= 0f)
            layoutElement.flexibleHeight = flexibleHeight;
        if (flexibleWidth >= 0f)
            layoutElement.flexibleWidth = flexibleWidth;
    }

    static TMP_DefaultControls.Resources GetTmpResources()
    {
#if UNITY_EDITOR
        return new TMP_DefaultControls.Resources
        {
            standard = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd"),
            background = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd"),
            inputField = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/InputFieldBackground.psd"),
            knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd"),
            checkmark = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Checkmark.psd"),
            dropdown = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/DropdownArrow.psd"),
            mask = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UIMask.psd")
        };
#else
        return new TMP_DefaultControls.Resources
        {
            standard = Resources.GetBuiltinResource<Sprite>("UI/Skin/UISprite.psd"),
            background = Resources.GetBuiltinResource<Sprite>("UI/Skin/Background.psd"),
            inputField = Resources.GetBuiltinResource<Sprite>("UI/Skin/InputFieldBackground.psd"),
            knob = Resources.GetBuiltinResource<Sprite>("UI/Skin/Knob.psd"),
            checkmark = Resources.GetBuiltinResource<Sprite>("UI/Skin/Checkmark.psd"),
            dropdown = Resources.GetBuiltinResource<Sprite>("UI/Skin/DropdownArrow.psd"),
            mask = Resources.GetBuiltinResource<Sprite>("UI/Skin/UIMask.psd")
        };
#endif
    }

    static void EnsureEventSystem()
    {
        if (Object.FindAnyObjectByType<EventSystem>() != null)
            return;

        var eventSystemGo = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
        eventSystemGo.AddComponent<InputSystemUIInputModule>();
#else
        eventSystemGo.AddComponent<StandaloneInputModule>();
#endif
    }
}
