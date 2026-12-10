using BepInEx.Configuration;
using UnityEngine;

namespace ShogunShowdown.Archipelago.Config;

public sealed class PluginConfig
{
    public ConfigEntry<string> Host { get; }
    public ConfigEntry<int> Port { get; }
    public ConfigEntry<string> SlotName { get; }
    public ConfigEntry<string> Password { get; }
    public ConfigEntry<bool> AutoConnect { get; }

    public ConfigEntry<KeyCode> ToggleChatUiKey { get; }
    public ConfigEntry<KeyCode> UndoKey { get; }

    public ConfigEntry<bool> AllowSteamAchievements { get; }
    public ConfigEntry<string> CustomSpritesFolder { get; }
    public ConfigEntry<bool> ShowQueueHudInCamp { get; }
    public ConfigEntry<bool> PushToastNotifications { get; }
    public ConfigEntry<bool> ShowCollapsedChatFeed { get; }
    public ConfigEntry<bool> ShowUndoHud { get; }

    public PluginConfig(ConfigFile config)
    {
        Host = config.Bind("Connection", "Host", "localhost", "Archipelago server hostname or IP.");
        Port = config.Bind("Connection", "Port", 38281, "Archipelago server port.");
        SlotName = config.Bind("Connection", "SlotName", "", "Your Archipelago player/slot name.");
        Password = config.Bind("Connection", "Password", "", "Optional Archipelago room password.");
        AutoConnect = config.Bind("Connection", "AutoConnect", false, "Automatically connect on startup using saved connection details.");

        ToggleChatUiKey = config.Bind("UI", "ToggleChatUiKey", KeyCode.F9, "Key to toggle the Archipelago chat & activity feed.");
        UndoKey = config.Bind("UI", "UndoKey", KeyCode.Z, "Hotkey to undo the last combat turn when Undo charges are available.");

        AllowSteamAchievements = config.Bind("General", "AllowSteamAchievements", false, "Allow Steam achievements to unlock while connected to Archipelago.");
        CustomSpritesFolder = config.Bind("Visuals", "CustomSpritesFolder", "sprites", "Folder (relative to plugin DLL) containing custom PNG icons for scouted shop items.");
        ShowQueueHudInCamp = config.Bind("UI", "ShowQueueHudInCamp", true, "Show queued fillers/traps HUD while in Camp when items are waiting.");
        PushToastNotifications = config.Bind("UI", "PushToastNotifications", true, "Push Archipelago item/check notifications to the in-game notification banner.");
        ShowCollapsedChatFeed = config.Bind("UI", "ShowCollapsedChatFeed", false, "Show recent AP chat messages in the bottom-left corner even when the F9 chat feed is collapsed.");
        ShowUndoHud = config.Bind("UI", "ShowUndoHud", true, "Show the Undo charges indicator/button during combat when Undo is enabled.");
    }
}
