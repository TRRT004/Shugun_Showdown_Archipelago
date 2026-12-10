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
    private const int MaxItemHistory = 200;
    private const int MaxSentHistory = 50;
    private const float AutoFadeSeconds = 8f;

    private enum FeedTab
    {
        All,
        Items,
        Chat
    }

    private readonly PluginConfig _config;
    private readonly ArchipelagoClient _client;
    private readonly Func<string, bool>? _localCommandHandler;
    private readonly List<(string RichText, float Timestamp, bool IsItemEvent)> _messages = new();
    private readonly List<string> _itemHistory = new();
    private readonly List<string> _sentHistory = new();

    private FeedTab _activeTab = FeedTab.All;
    private int _sentHistoryIndex = -1;
    private string _draftInput = string.Empty;

    private bool _expanded;
    public bool IsExpanded => _expanded;
    private bool _windowPositionInitialized;
    private Rect _windowRect = new(16f, 0f, 460f, 280f);
    private string _chatInput = string.Empty;
    private Vector2 _scrollPos;
    private GUIStyle? _richLabelStyle;

    public ArchipelagoChatUI(
        PluginConfig config,
        ArchipelagoClient client,
        Func<string, bool>? localCommandHandler = null)
    {
        _config = config;
        _client = client;
        _localCommandHandler = localCommandHandler;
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
        bool isItem = message is ItemSendLogMessage;
        _messages.Add((rich, Time.unscaledTime, isItem));
        if (_messages.Count > MaxMessages)
        {
            _messages.RemoveAt(0);
        }

        if (message is ItemSendLogMessage itemMsg && (itemMsg.IsSenderTheActivePlayer || itemMsg.IsReceiverTheActivePlayer))
        {
            string tag = itemMsg.IsReceiverTheActivePlayer
                ? "<color=#00FF7F>[Recv]</color>"
                : "<color=#FFD166>[Sent]</color>";
            _itemHistory.Add($"{tag} {rich}");
            if (_itemHistory.Count > MaxItemHistory)
            {
                _itemHistory.RemoveAt(0);
            }
        }

        _scrollPos.y = float.MaxValue;
    }

    public void PushSystemNotice(string text, string hexColor = "#FFD166")
    {
        _messages.Add(($"<color={hexColor}>{EscapeRichText(text)}</color>", Time.unscaledTime, false));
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
        GUILayout.BeginHorizontal();
        if (GUILayout.Toggle(_activeTab == FeedTab.All, "All", GUI.skin.button)) _activeTab = FeedTab.All;
        if (GUILayout.Toggle(_activeTab == FeedTab.Items, $"Items ({_itemHistory.Count})", GUI.skin.button)) _activeTab = FeedTab.Items;
        if (GUILayout.Toggle(_activeTab == FeedTab.Chat, "Chat", GUI.skin.button)) _activeTab = FeedTab.Chat;
        GUILayout.EndHorizontal();

        _scrollPos = GUILayout.BeginScrollView(_scrollPos, GUILayout.ExpandHeight(true));
        if (_activeTab == FeedTab.Items)
        {
            if (_itemHistory.Count == 0)
            {
                GUILayout.Label("<color=#AAAAAA>No items sent or received yet.</color>", _richLabelStyle);
            }
            else
            {
                foreach (var entry in _itemHistory)
                {
                    GUILayout.Label(entry, _richLabelStyle);
                }
            }
        }
        else
        {
            foreach (var (richText, _, isItemEvent) in _messages)
            {
                if (_activeTab == FeedTab.Chat && isItemEvent)
                {
                    continue;
                }
                GUILayout.Label(richText, _richLabelStyle);
            }
        }
        GUILayout.EndScrollView();

        GUILayout.BeginHorizontal();
        var ev = Event.current;
        bool isInputFocused = GUI.GetNameOfFocusedControl() == "APChatInput";
        if (isInputFocused && ev.type == EventType.KeyDown)
        {
            if (ev.keyCode == KeyCode.Return || ev.keyCode == KeyCode.KeypadEnter)
            {
                SendCurrentInput();
                ev.Use();
            }
            else if (ev.keyCode == KeyCode.UpArrow && _sentHistory.Count > 0)
            {
                if (_sentHistoryIndex == -1)
                {
                    _draftInput = _chatInput;
                    _sentHistoryIndex = _sentHistory.Count - 1;
                }
                else if (_sentHistoryIndex > 0)
                {
                    _sentHistoryIndex--;
                }
                _chatInput = _sentHistory[_sentHistoryIndex];
                ev.Use();
            }
            else if (ev.keyCode == KeyCode.DownArrow && _sentHistoryIndex != -1)
            {
                if (_sentHistoryIndex < _sentHistory.Count - 1)
                {
                    _sentHistoryIndex++;
                    _chatInput = _sentHistory[_sentHistoryIndex];
                }
                else
                {
                    _sentHistoryIndex = -1;
                    _chatInput = _draftInput;
                }
                ev.Use();
            }
        }

        GUI.SetNextControlName("APChatInput");
        _chatInput = GUILayout.TextField(_chatInput, GUILayout.ExpandWidth(true));

        if (GUILayout.Button("Send", GUILayout.Width(60)))
        {
            SendCurrentInput();
            GUI.FocusControl("APChatInput");
        }
        GUILayout.EndHorizontal();

        GUI.DragWindow(new Rect(0f, 0f, _windowRect.width, 24f));
    }

    private void SendCurrentInput()
    {
        if (string.IsNullOrWhiteSpace(_chatInput))
        {
            return;
        }

        if (_sentHistory.Count == 0 || _sentHistory[_sentHistory.Count - 1] != _chatInput)
        {
            _sentHistory.Add(_chatInput);
            if (_sentHistory.Count > MaxSentHistory)
            {
                _sentHistory.RemoveAt(0);
            }
        }

        string trimmed = _chatInput.Trim();
        if (trimmed.StartsWith("/"))
        {
            HandleLocalCommand(trimmed);
        }
        else
        {
            _client.SendChatMessage(trimmed);
        }

        _chatInput = string.Empty;
        _draftInput = string.Empty;
        _sentHistoryIndex = -1;
    }

    private void HandleLocalCommand(string command)
    {
        string cmd = command.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0].ToLowerInvariant();
        if (cmd == "/help")
        {
            PushSystemNotice("Local commands: /resync, /status, /goal, /help", "#87CEFA");
            PushSystemNotice("Server commands (!help, !hint, !missing, ...) work as normal.", "#AAAAAA");
            return;
        }

        if (_localCommandHandler != null && _localCommandHandler(cmd))
        {
            return;
        }

        PushSystemNotice($"Unknown local command '{cmd}'. Type /help for available commands.", "#FA8072");
    }

    internal static string FormatMessage(LogMessage message)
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
