using HarmonyLib;
using ShogunShowdown.Archipelago.Config;
using ShogunShowdown.Archipelago.Core;
using UnityEngine;

namespace ShogunShowdown.Archipelago.UI;

public sealed class ConnectionUI
{
    private readonly PluginConfig _config;
    private readonly ArchipelagoClient _client;

    private TitleScreenManager? _titleScreen;
    private MenuPage? _returnPage;

    private string _host;
    private string _portText;
    private string _slot;
    private string _password;

    public bool Visible { get; private set; }

    public ConnectionUI(PluginConfig config, ArchipelagoClient client)
    {
        _config = config;
        _client = client;
        _host = config.Host.Value;
        _portText = config.Port.Value.ToString();
        _slot = config.SlotName.Value;
        _password = config.Password.Value;
    }

    public void OpenFromTitleMenu(TitleScreenManager? titleScreen, MenuPage? returnPage)
    {
        _titleScreen = titleScreen;
        _returnPage = returnPage;
        Visible = true;
    }

    public void CloseWithoutRestoringMenu()
    {
        Visible = false;
        _titleScreen = null;
        _returnPage = null;
    }

    public void CloseToTitleMenu()
    {
        Visible = false;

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

        _titleScreen = null;
        _returnPage = null;
    }

    public void OnGUI()
    {
        if (!Visible)
        {
            return;
        }

        const float width = 400f;
        const float height = 280f;
        var rect = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
        GUI.Window(840101, rect, DrawWindow, "Archipelago");
    }

    private void DrawWindow(int windowId)
    {
        GUILayout.BeginVertical();

        GUILayout.Label($"Status: {_client.StatusText}");
        GUILayout.Space(6);

        GUI.enabled = !_client.IsConnected && !_client.IsConnecting;

        GUILayout.BeginHorizontal();
        GUILayout.Label("Host:", GUILayout.Width(80));
        _host = GUILayout.TextField(_host);
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label("Port:", GUILayout.Width(80));
        _portText = GUILayout.TextField(_portText);
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label("Slot:", GUILayout.Width(80));
        _slot = GUILayout.TextField(_slot);
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.Label("Password:", GUILayout.Width(80));
        _password = GUILayout.PasswordField(_password, '*');
        GUILayout.EndHorizontal();

        GUI.enabled = true;
        GUILayout.Space(10);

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
        if (GUILayout.Button("Back"))
        {
            CloseToTitleMenu();
        }

        GUILayout.Space(4);
        GUILayout.Label($"F9: Toggle Chat Feed | {(_client.IsConnected ? "AP Save Active" : "Vanilla Save")}");
        GUILayout.EndVertical();
    }
}
