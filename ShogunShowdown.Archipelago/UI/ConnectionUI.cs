using System;
using System.Collections.Generic;
using HarmonyLib;
using ShogunShowdown.Archipelago.Config;
using ShogunShowdown.Archipelago.Core;
using ShogunShowdown.Archipelago.Patches;
using UnityEngine;

namespace ShogunShowdown.Archipelago.UI;

public sealed class ConnectionUI
{
    private readonly PluginConfig _config;
    private readonly ArchipelagoClient _client;

    private TitleScreenManager? _titleScreen;
    private MenuPage? _returnPage;
    private MenuPage? _apMenuPage;
    private Dictionary<string, GameObject> _rowObjects = new(StringComparer.OrdinalIgnoreCase);

    private string _host;
    private string _portText;
    private string _slot;
    private string _password;
    private string? _editingField;

    private string _lastRenderedStatus = string.Empty;
    private bool _lastRenderedConnected;
    private int _restoreInputDelayFrames;

    public bool Visible { get; private set; }
    public bool IsEditing => Visible && _editingField != null;

    public ConnectionUI(PluginConfig config, ArchipelagoClient client)
    {
        _config = config;
        _client = client;
        _host = config.Host.Value;
        _portText = config.Port.Value.ToString();
        _slot = config.SlotName.Value;
        _password = config.Password.Value;
    }

    public void OpenNativeMenu(
        TitleScreenManager? titleScreen,
        MenuPage? returnPage,
        MenuPage apMenuPage,
        Dictionary<string, GameObject> rowObjects)
    {
        _titleScreen = titleScreen;
        _returnPage = returnPage;
        _apMenuPage = apMenuPage;
        _rowObjects = rowObjects;
        Visible = true;
        SetEditingField(null);

        apMenuPage.Enable();
    }

    public void CloseWithoutRestoringMenu()
    {
        Visible = false;
        SetEditingField(null);
        if (_apMenuPage != null)
        {
            _apMenuPage.Disable();
        }
        _apMenuPage = null;
        _titleScreen = null;
        _returnPage = null;
        _rowObjects.Clear();
    }

    public void CloseToTitleMenu()
    {
        Visible = false;
        SetEditingField(null);

        if (_apMenuPage != null)
        {
            _apMenuPage.Disable();
        }

        if (_titleScreen != null)
        {
            var titleObj = Traverse.Create(_titleScreen).Field("title").GetValue<GameObject>();
            if (titleObj != null)
            {
                titleObj.SetActive(true);
            }
        }

        if (_returnPage != null)
        {
            _returnPage.Enable(isNavigatingBack: true);
        }

        _apMenuPage = null;
        _titleScreen = null;
        _returnPage = null;
    }

    public void HandleNativeRowSubmit(string rowKey)
    {
        switch (rowKey.ToLowerInvariant())
        {
            case "host":
            case "port":
            case "slot":
            case "password":
                SetEditingField(_editingField == rowKey ? null : rowKey);
                break;

            case "connect":
                SetEditingField(null);
                if (_client.IsConnected)
                {
                    _client.Disconnect();
                }
                else if (!_client.IsConnecting)
                {
                    if (!int.TryParse(_portText, out int port) || port <= 0 || port > 65535)
                    {
                        port = 38281;
                        _portText = port.ToString();
                    }
                    _config.Host.Value = _host.Trim();
                    _config.Port.Value = port;
                    _config.SlotName.Value = _slot.Trim();
                    _config.Password.Value = _password;
                    _client.Connect(_host, port, _slot, _password);
                    RefreshAllRowLabels();
                }
                break;

            case "back":
                if (IsEditing)
                {
                    SetEditingField(null);
                }
                else
                {
                    CloseToTitleMenu();
                }
                break;
        }
    }

    private void SetEditingField(string? field)
    {
        _editingField = field;
        if (field != null)
        {
            _restoreInputDelayFrames = 0;
            SetPlayerInputEnabled(false);
        }
        else if (!Visible)
        {
            _restoreInputDelayFrames = 0;
            EnablePlayerInputInMenu();
        }
        else
        {
            _restoreInputDelayFrames = 2;
        }
        RefreshAllRowLabels();
    }

    private static void SetPlayerInputEnabled(bool enabled)
    {
        if (InputManager.Instance == null) return;
        var playerInput = Traverse.Create(InputManager.Instance).Field("playerInput").GetValue<Behaviour>();
        if (playerInput != null)
        {
            playerInput.enabled = enabled;
        }
    }

    private static void EnablePlayerInputInMenu()
    {
        SetPlayerInputEnabled(true);
        InputManager.Instance?.SwitchToMenuMode();
    }

    public void RefreshStatusIfNeeded()
    {
        if (_restoreInputDelayFrames > 0 && _editingField == null)
        {
            _restoreInputDelayFrames--;
            if (_restoreInputDelayFrames == 0)
            {
                EnablePlayerInputInMenu();
            }
        }

        if (!Visible) return;
        if (_lastRenderedStatus != _client.StatusText || _lastRenderedConnected != _client.IsConnected)
        {
            RefreshAllRowLabels();
        }
    }

    public void RefreshAllRowLabels()
    {
        if (_rowObjects.Count == 0) return;

        _lastRenderedStatus = _client.StatusText;
        _lastRenderedConnected = _client.IsConnected;

        SetRowText("host", FormatField("Host", _host, _editingField == "host"));
        SetRowText("port", FormatField("Port", _portText, _editingField == "port"));
        SetRowText("slot", FormatField("Slot", _slot, _editingField == "slot"));
        SetRowText("password", FormatField("Password", string.IsNullOrEmpty(_password) ? "(none)" : new string('*', _password.Length), _editingField == "password"));

        bool isError = !string.IsNullOrEmpty(_client.StatusText)
            && (_client.StatusText.Contains("Error", StringComparison.OrdinalIgnoreCase)
                || _client.StatusText.Contains("Failed", StringComparison.OrdinalIgnoreCase)
                || _client.StatusText.Contains("Invalid", StringComparison.OrdinalIgnoreCase));
        string statusColor = _client.IsConnected
            ? "#00FF7F"
            : (_client.IsConnecting ? "#FFD166" : (isError ? "#FF6B6B" : "#CCCCCC"));
        SetRowText("status", $"<color={statusColor}>{_client.StatusText}</color>");

        string connectLabel = _client.IsConnected
            ? "Disconnect"
            : (_client.IsConnecting ? "Connecting..." : "Connect");
        SetRowText("connect", connectLabel);
        SetRowText("back", "Back");
    }

    private void SetRowText(string key, string text)
    {
        if (_rowObjects.TryGetValue(key, out var go) && go != null)
        {
            TitleScreenMenuPatches.SetAllTmpText(go, text);
        }
    }

    private static string FormatField(string label, string value, bool editing)
    {
        if (editing)
        {
            string display = value == "(none)" ? string.Empty : value;
            return $"<color=#FFD166>{label}: {display}_</color>";
        }
        return $"{label}: {value}";
    }

    public void OnGUI()
    {
        if (!Visible || _editingField == null)
        {
            return;
        }

        var ev = Event.current;
        if (ev == null || ev.type != EventType.KeyDown)
        {
            return;
        }

        if (ev.keyCode == KeyCode.Return || ev.keyCode == KeyCode.KeypadEnter)
        {
            SetEditingField(null);
            ev.Use();
            return;
        }

        if (ev.keyCode == KeyCode.Escape)
        {
            SetEditingField(null);
            ev.Use();
            return;
        }

        string current = GetEditingValue();
        if (ev.keyCode == KeyCode.Backspace)
        {
            if (current.Length > 0)
            {
                SetEditingValue(current.Substring(0, current.Length - 1));
                RefreshAllRowLabels();
            }
            ev.Use();
            return;
        }

        if ((ev.control || ev.command) && ev.keyCode == KeyCode.V)
        {
            string clip = GUIUtility.systemCopyBuffer ?? string.Empty;
            if (!string.IsNullOrEmpty(clip))
            {
                if (_editingField == "port")
                {
                    foreach (char ch in clip)
                    {
                        if (char.IsDigit(ch)) current += ch;
                    }
                    SetEditingValue(current);
                }
                else
                {
                    SetEditingValue(current + clip.Trim());
                }
                RefreshAllRowLabels();
            }
            ev.Use();
            return;
        }

        char c = ev.character;
        if (!char.IsControl(c))
        {
            if (_editingField == "port" && !char.IsDigit(c))
            {
                ev.Use();
                return;
            }
            SetEditingValue(current + c);
            RefreshAllRowLabels();
            ev.Use();
        }
    }

    private string GetEditingValue() => _editingField switch
    {
        "host" => _host,
        "port" => _portText,
        "slot" => _slot,
        "password" => _password,
        _ => string.Empty
    };

    private void SetEditingValue(string val)
    {
        switch (_editingField)
        {
            case "host":
                _host = val;
                break;
            case "port":
                _portText = val;
                break;
            case "slot":
                _slot = val;
                break;
            case "password":
                _password = val;
                break;
        }
    }
}
