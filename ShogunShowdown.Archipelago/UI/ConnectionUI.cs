using System;
using ShogunShowdown.Archipelago.Config;
using ShogunShowdown.Archipelago.Core;
using UnityEngine;

namespace ShogunShowdown.Archipelago.UI;

public sealed class ConnectionUI
{
    private readonly PluginConfig _config;
    private readonly ArchipelagoClient _client;

    private Rect _windowRect = new(20, 20, 360, 255);
    private string _host;
    private string _portText;
    private string _slot;
    private string _password;

    public bool Visible { get; set; }

    public ConnectionUI(PluginConfig config, ArchipelagoClient client)
    {
        _config = config;
        _client = client;
        _host = config.Host.Value;
        _portText = config.Port.Value.ToString();
        _slot = config.SlotName.Value;
        _password = config.Password.Value;
    }

    public void Toggle()
    {
        Visible = !Visible;
    }

    public void OnGUI()
    {
        if (!Visible)
        {
            return;
        }

        _windowRect = GUI.Window(840101, _windowRect, DrawWindow, "Archipelago Connection (F8)");
    }

    private void DrawWindow(int windowId)
    {
        GUILayout.BeginVertical();

        GUILayout.Label($"Status: {_client.StatusText}");
        GUILayout.Space(4);

        GUI.enabled = !_client.IsConnected && !_client.IsConnecting;

        GUILayout.BeginHorizontal();
        GUILayout.Label("Host:", GUILayout.Width(75));
        _host = GUILayout.TextField(_host);
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label("Port:", GUILayout.Width(75));
        _portText = GUILayout.TextField(_portText);
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label("Slot:", GUILayout.Width(75));
        _slot = GUILayout.TextField(_slot);
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label("Password:", GUILayout.Width(75));
        _password = GUILayout.PasswordField(_password, '*');
        GUILayout.EndHorizontal();

        GUI.enabled = true;
        GUILayout.Space(8);

        if (_client.IsConnected)
        {
            if (GUILayout.Button("Disconnect"))
            {
                _client.Disconnect();
            }
        }
        else if (_client.IsConnecting)
        {
            GUI.enabled = false;
            GUILayout.Button("Connecting...");
            GUI.enabled = true;
        }
        else
        {
            if (GUILayout.Button("Connect"))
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
            }
        }

        GUILayout.Space(4);
        GUILayout.Label($"F9: Toggle Chat Feed | {( _client.IsConnected ? "AP Save Active" : "Vanilla Save" )}");
        GUILayout.EndVertical();

        GUI.DragWindow();
    }
}
