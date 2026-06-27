using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

#if UNITY_EDITOR
[ExecuteAlways]
#endif
public class NpcChat : MonoBehaviour
{
    const string ChatCompletionsUrl = "https://api.groq.com/openai/v1/chat/completions";
    const string DefaultPersona =
        "You are a friendly NPC in a fantasy village. Keep replies short and in character.";

    [SerializeField] string apiKey;
    [SerializeField] string model = "llama-3.3-70b-versatile";
    [SerializeField] [TextArea(3, 10)] string persona;
    [SerializeField] ScrollRect scrollRect;
    [SerializeField] TMP_Text logText;
    [SerializeField] TMP_InputField inputField;
    [SerializeField] Button sendButton;
    [SerializeField] TMP_Text statusText;

    readonly List<string> conversationLog = new List<string>();
    bool isWaiting;
    bool uiHooksRegistered;

    public bool HasUi => scrollRect != null && logText != null && inputField != null && sendButton != null;

#if UNITY_EDITOR
    void OnEnable()
    {
        if (Application.isPlaying)
            return;

        UnityEditor.EditorApplication.delayCall += BuildSceneUiIfNeeded;
    }

    void BuildSceneUiIfNeeded()
    {
        if (this == null || Application.isPlaying || HasUi)
            return;

        if (string.IsNullOrWhiteSpace(persona))
            persona = DefaultPersona;

        NpcChatUIBuilder.BuildIfMissing(this);
    }
#endif

    public void SetUiReferences(
        ScrollRect newScrollRect,
        TMP_Text newLogText,
        TMP_InputField newInputField,
        Button newSendButton,
        TMP_Text newStatusText)
    {
        scrollRect = newScrollRect;
        logText = newLogText;
        inputField = newInputField;
        sendButton = newSendButton;
        statusText = newStatusText;

        if (string.IsNullOrWhiteSpace(persona))
            persona = DefaultPersona;
    }

    void Awake()
    {
        if (!HasUi)
            NpcChatUIBuilder.BuildIfMissing(this);

        RegisterUiHooks();
    }

    void OnDestroy()
    {
        if (sendButton != null)
            sendButton.onClick.RemoveListener(TrySend);
    }

    void RegisterUiHooks()
    {
        if (uiHooksRegistered || !HasUi)
            return;

        sendButton.onClick.AddListener(TrySend);
        inputField.onSubmit.AddListener(_ => TrySend());
        uiHooksRegistered = true;
        UpdateWaitingState();
    }

    public void SendMessage(string userMessage, Action<string> onSuccess = null, Action<string> onError = null)
    {
        onSuccess ??= reply =>
        {
            conversationLog.Add("NPC: " + reply);
            RefreshLog();
        };
        onError ??= error =>
        {
            conversationLog.Add("Error: " + error);
            ShowError(error);
        };
        StartCoroutine(SendChatRequest(userMessage, onSuccess, onError));
    }

    public void TrySend()
    {
        if (inputField == null || isWaiting)
            return;

        var text = inputField.text.Trim();
        if (string.IsNullOrEmpty(text))
            return;

        inputField.text = "";
        conversationLog.Add("You: " + text);
        RefreshLog();

        isWaiting = true;
        UpdateWaitingState();

        SendMessage(text,
            _ =>
            {
                isWaiting = false;
                UpdateWaitingState();
            },
            _ =>
            {
                isWaiting = false;
                UpdateWaitingState();
            });
    }

    void UpdateWaitingState()
    {
        if (sendButton != null)
            sendButton.interactable = !isWaiting;

        if (inputField != null)
            inputField.interactable = !isWaiting;

        if (statusText != null)
            statusText.text = isWaiting ? "Waiting for reply..." : string.Empty;
    }

    void RefreshLog()
    {
        if (logText != null)
            logText.text = string.Join("\n\n", conversationLog);

        if (scrollRect == null)
            return;

        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
    }

    IEnumerator SendChatRequest(string userMessage, Action<string> onSuccess, Action<string> onError)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            onError?.Invoke("API key is not set.");
            yield break;
        }

        if (string.IsNullOrWhiteSpace(userMessage))
        {
            onError?.Invoke("User message is empty.");
            yield break;
        }

        var jsonBody = BuildRequestJson(userMessage);
        var bodyBytes = Encoding.UTF8.GetBytes(jsonBody);

        using var request = new UnityWebRequest(ChatCompletionsUrl, "POST");
        request.uploadHandler = new UploadHandlerRaw(bodyBytes);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("Authorization", "Bearer " + apiKey);

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            var error = string.IsNullOrEmpty(request.downloadHandler.text)
                ? request.error
                : request.downloadHandler.text;
            onError?.Invoke(error);
            yield break;
        }

        var reply = ParseAssistantReply(request.downloadHandler.text);
        if (reply == null)
        {
            onError?.Invoke("Could not parse Groq response: " + request.downloadHandler.text);
            yield break;
        }

        onSuccess?.Invoke(reply);
    }

    string BuildRequestJson(string playerText)
    {
        var sb = new StringBuilder();
        sb.Append("{\"model\":\"").Append(EscapeJson(model)).Append("\",\"messages\":[");
        sb.Append("{\"role\":\"system\",\"content\":\"").Append(EscapeJson(persona)).Append("\"},");
        sb.Append("{\"role\":\"user\",\"content\":\"").Append(EscapeJson(playerText)).Append("\"}");
        sb.Append("]}");
        return sb.ToString();
    }

    void ShowError(string error)
    {
        Debug.LogError(error);
        RefreshLog();
    }

    static string ParseAssistantReply(string responseJson)
    {
        var response = JsonUtility.FromJson<ChatCompletionResponse>(responseJson);
        if (response?.choices == null || response.choices.Length == 0)
            return null;

        return response.choices[0].message?.content;
    }

    static string EscapeJson(string value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        return value
            .Replace("\\", "\\\\")
            .Replace("\"", "\\\"")
            .Replace("\n", "\\n")
            .Replace("\r", "\\r")
            .Replace("\t", "\\t");
    }

    [Serializable]
    class ChatCompletionResponse
    {
        public ChatChoice[] choices;
    }

    [Serializable]
    class ChatChoice
    {
        public ChatMessage message;
    }

    [Serializable]
    class ChatMessage
    {
        public string role;
        public string content;
    }
}
