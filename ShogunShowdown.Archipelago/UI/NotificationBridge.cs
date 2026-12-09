using Archipelago.MultiClient.Net.MessageLog.Messages;
using ShogunShowdown.Archipelago.Config;
using ShogunShowdown.Archipelago.Core;

namespace ShogunShowdown.Archipelago.UI;

public sealed class NotificationBridge
{
    private readonly PluginConfig _config;
    private readonly ArchipelagoClient _client;

    public NotificationBridge(PluginConfig config, ArchipelagoClient client)
    {
        _config = config;
        _client = client;
        _client.OnLogMessage += HandleLogMessage;
    }

    private void HandleLogMessage(LogMessage message)
    {
        if (!_config.PushToastNotifications.Value)
        {
            return;
        }

        if (message is ItemSendLogMessage itemMsg)
        {
            bool involvesUs = itemMsg.IsSenderTheActivePlayer || itemMsg.IsReceiverTheActivePlayer;
            if (!involvesUs)
            {
                return;
            }
            PushInGame(itemMsg.ToString());
        }
        else if (message is GoalLogMessage or CountdownLogMessage)
        {
            PushInGame(message.ToString());
        }
    }

    public void PushInGame(string text)
    {
        if (!_config.PushToastNotifications.Value)
        {
            return;
        }

        if (EventsManager.Instance != null)
        {
            EventsManager.Instance.PushNotification.Invoke(text);
        }
        else
        {
            Plugin.Logger.LogInfo($"[AP Notification] {text}");
        }
    }
}
