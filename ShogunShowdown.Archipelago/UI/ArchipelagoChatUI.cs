using System;
using System.Collections.Generic;
using System.Text;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.MessageLog.Messages;
using Archipelago.MultiClient.Net.MessageLog.Parts;
using ShogunShowdown.Archipelago.Config;
using ShogunShowdown.Archipelago.Core;
using UnityEngine;

namespace ShogunShowdown.Archipelago.UI;

public sealed class ArchipelagoChatUI
{
    private const int MaxMessages = 100;
    private const float AutoFadeSeconds = 8f;

    private readonly PluginConfig _config;
    private readonly ArchipelagoClient _client;
    private readonly List<(string RichText, float Timestamp)> _messages = new();

    private bool _expanded;
    private bool _windowPositionInitialized;
    private Rect _windowRect = new(16f, 0f, 460f, 280f);
    private string _chatInput = string.Empty;
    private Vector2 _scrollPos;
    private GUIStyle? _richLabelStyle;

    public ArchipelagoChatUI(PluginConfig config, ArchipelagoClient client)
    {
        _config = config;
        _client = client;
        _client.OnLogMessage += HandleLogMessage;
    }

    public void ToggleExpanded()
    {
        _expanded = !_expanded;
        if (_expanded)
        {
            _scrollPos.y = float.MaxValue;
        }
    }

    private void HandleLogMessage(LogMessage message)
    {
        string rich = FormatMessage(message);
        _messages.Add((rich, Time.unscaledTime));
        if (_messages.Count > MaxMessages)
        {
            _messages.RemoveAt(0);
        }
        _scrollPos.y = float.MaxValue;
    }

    public void PushSystemNotice(string text, string hexColor = "#FFD166")
    {
        _messages.Add(($"<color={hexColor}>{EscapeRichText(text)}</color>", Time.unscaledTime));
        if (_messages.Count > MaxMessages)
        {
            _messages.RemoveAt(0);
        }
        _scrollPos.y = float.MaxValue;
    }

    public void OnGUI()
    {
        if (!_expanded && !_config.ShowCollapsedChatFeed.Value)
        {
            return;
        }

        if (!_client.IsConnected && _messages.Count == 0 && !_expanded)
        {
            return;
        }

        _richLabelStyle ??= new GUIStyle(GUI.skin.label)
        {
            richText = true,
            wordWrap = true,
            fontSize = 13
        };

        float width = 460f;
        float x = 16f;

        if (_expanded)
        {
            if (!_windowPositionInitialized)
            {
                _windowRect.y = Screen.height - _windowRect.height - 16f;
                _windowPositionInitialized = true;
            }

            _windowRect = GUI.Window(840102, _windowRect, DrawExpandedWindow, "Archipelago Chat & Activity (F9)");
            _windowRect.x = Mathf.Clamp(_windowRect.x, 0f, Mathf.Max(0f, Screen.width - _windowRect.width));
            _windowRect.y = Mathf.Clamp(_windowRect.y, 0f, Mathf.Max(0f, Screen.height - _windowRect.height));
            return;
        }

        // Compact auto-fading overlay when collapsed
        float now = Time.unscaledTime;
        var recent = new List<string>();
        for (int i = Math.Max(0, _messages.Count - 5); i < _messages.Count; i++)
        {
            if (now - _messages[i].Timestamp <= AutoFadeSeconds)
            {
                recent.Add(_messages[i].RichText);
            }
        }

        if (recent.Count == 0)
        {
            return;
        }

        float compactHeight = 22f * recent.Count + 12f;
        float compactY = Screen.height - compactHeight - 16f;
        GUI.Box(new Rect(x, compactY, width, compactHeight), GUIContent.none);
        GUILayout.BeginArea(new Rect(x + 6f, compactY + 4f, width - 12f, compactHeight - 8f));
        foreach (var line in recent)
        {
            GUILayout.Label(line, _richLabelStyle);
        }
        GUILayout.EndArea();
    }

    private void DrawExpandedWindow(int windowId)
    {
        _scrollPos = GUILayout.BeginScrollView(_scrollPos, GUILayout.ExpandHeight(true));
        foreach (var (richText, _) in _messages)
        {
            GUILayout.Label(richText, _richLabelStyle);
        }
        GUILayout.EndScrollView();

        GUILayout.BeginHorizontal();
        GUI.SetNextControlName("APChatInput");
        _chatInput = GUILayout.TextField(_chatInput, GUILayout.ExpandWidth(true));
        bool submitEnter = Event.current.type == EventType.KeyDown
            && (Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter)
            && GUI.GetNameOfFocusedControl() == "APChatInput";

        if (GUILayout.Button("Send", GUILayout.Width(60)) || submitEnter)
        {
            if (!string.IsNullOrWhiteSpace(_chatInput))
            {
                _client.SendChatMessage(_chatInput);
                _chatInput = string.Empty;
            }
            if (submitEnter)
            {
                Event.current.Use();
            }
        }
        GUILayout.EndHorizontal();

        GUI.DragWindow(new Rect(0f, 0f, _windowRect.width, 24f));
    }

    private static string FormatMessage(LogMessage message)
    {
        var sb = new StringBuilder();
        foreach (var part in message.Parts)
        {
            string color = GetPartHexColor(part);
            sb.Append($"<color={color}>{EscapeRichText(part.Text)}</color>");
        }
        return sb.ToString();
    }

    private static string GetPartHexColor(MessagePart part)
    {
        if (part is ItemMessagePart itemPart)
        {
            if ((itemPart.Flags & ItemFlags.Advancement) != 0) return "#AF99EF"; // Progression
            if ((itemPart.Flags & ItemFlags.NeverExclude) != 0) return "#6D8BE8"; // Useful
            if ((itemPart.Flags & ItemFlags.Trap) != 0) return "#FA8072"; // Trap
            return "#00EEEE"; // Filler
        }

        return part.Type switch
        {
            MessagePartType.Player => "#EE00EE",
            MessagePartType.Location => "#00FF7F",
            MessagePartType.Entrance => "#6495ED",
            MessagePartType.HintStatus => "#FFD700",
            _ => "#FFFFFF"
        };
    }

    private static string EscapeRichText(string text)
    {
        return text.Replace("<", "&lt;").Replace(">", "&gt;");
    }
}
