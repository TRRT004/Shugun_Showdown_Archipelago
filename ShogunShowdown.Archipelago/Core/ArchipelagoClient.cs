using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.BounceFeatures.DeathLink;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Helpers;
using Archipelago.MultiClient.Net.MessageLog.Messages;
using Archipelago.MultiClient.Net.Models;
using Archipelago.MultiClient.Net.Packets;
using ShogunShowdown.Archipelago.Patches;
using UnityEngine;

namespace ShogunShowdown.Archipelago.Core;

public sealed class ArchipelagoClient
{
    private static readonly float[] ReconnectDelays = { 3f, 6f, 10f, 15f };

    private readonly ConcurrentQueue<Action> _mainThreadQueue = new();
    private ArchipelagoSession? _session;
    private DeathLinkService? _deathLinkService;

    private bool _userRequestedDisconnect;
    private bool _reconnectPending;
    private int _reconnectAttempt;
    private float _nextReconnectTime;
    private string _lastHost = string.Empty;
    private int _lastPort = 38281;
    private string _lastSlot = string.Empty;
    private string _lastPassword = string.Empty;

    public bool IsConnected { get; private set; }
    public bool IsConnecting { get; private set; }
    public string StatusText { get; private set; } = "Disconnected";
    public string SeedName { get; private set; } = string.Empty;
    public string SlotName { get; private set; } = string.Empty;
    public SlotData ActiveSlotData { get; private set; } = new();
    public int CheckedLocationCount => _session?.Locations.AllLocationsChecked.Count ?? 0;
    public int TotalLocationCount => _session?.Locations.AllLocations.Count ?? 0;
    public int ReceivedItemCount => _session?.Items.AllItemsReceived.Count ?? 0;
    public ArchipelagoSession? Session => _session;

    public event Action<SlotData, string, string>? OnConnected;
    public event Action<string>? OnDisconnected;
    public event Action? OnItemsUpdated;
    public event Action<LogMessage>? OnLogMessage;
    public event Action<DeathLink>? OnDeathLinkReceived;

    public void DrainMainThreadQueue()
    {
        while (_mainThreadQueue.TryDequeue(out var action))
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError($"Main-thread AP action failed: {ex}");
            }
        }
    }

    public void Connect(string host, int port, string slotName, string password)
    {
        if (IsConnecting || IsConnected)
        {
            DisconnectInternal(notifyUser: false);
        }

        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(slotName))
        {
            StatusText = "Host and Slot Name are required.";
            return;
        }

        _userRequestedDisconnect = false;
        _reconnectPending = false;
        _lastHost = host.Trim();
        _lastPort = port;
        _lastSlot = slotName.Trim();
        _lastPassword = password;

        IsConnecting = true;
        StatusText = $"Connecting to {_lastHost}:{port}...";

        Task.Run(async () =>
        {
            try
            {
                string trimmedHost = host.Trim();
                if (!trimmedHost.Contains("://") &&
                    (trimmedHost.Equals("localhost", StringComparison.OrdinalIgnoreCase) || trimmedHost == "127.0.0.1"))
                {
                    trimmedHost = "ws://" + trimmedHost;
                }

                var session = ArchipelagoSessionFactory.CreateSession(trimmedHost, port);
                session.Socket.ErrorReceived += (ex, msg) =>
                {
                    Plugin.Logger.LogError($"AP socket error: {msg} | {ex}");
                };
                session.MessageLog.OnMessageReceived += msg =>
                {
                    _mainThreadQueue.Enqueue(() => OnLogMessage?.Invoke(msg));
                };
                session.Items.ItemReceived += _ =>
                {
                    _mainThreadQueue.Enqueue(() => OnItemsUpdated?.Invoke());
                };
                session.Socket.SocketClosed += reason =>
                {
                    _mainThreadQueue.Enqueue(() => HandleSocketClosed(reason));
                };

                var roomInfo = await session.ConnectAsync();
                Plugin.Logger.LogInfo($"Connected to AP socket (seed={roomInfo?.SeedName}).");

                var result = await session.LoginAsync(
                    "Shogun Showdown",
                    slotName.Trim(),
                    ItemsHandlingFlags.AllItems,
                    password: string.IsNullOrEmpty(password) ? null : password,
                    requestSlotData: true
                );

                _mainThreadQueue.Enqueue(() => HandleLoginResult(session, slotName.Trim(), result));
            }
            catch (Exception ex)
            {
                _mainThreadQueue.Enqueue(() =>
                {
                    IsConnecting = false;
                    IsConnected = false;
                    StatusText = $"Connection error: {ex.Message}";
                    Plugin.Logger.LogError($"Archipelago connect failed: {ex}");
                });
            }
        });
    }

    private void HandleLoginResult(ArchipelagoSession session, string slotName, LoginResult result)
    {
        IsConnecting = false;
        if (!result.Successful)
        {
            var failure = (LoginFailure)result;
            var err = string.Join("; ", failure.Errors);
            StatusText = $"Login failed: {err}";
            Plugin.Logger.LogWarning($"Archipelago login failed: {err}");
            try
            {
                session.Socket.DisconnectAsync();
            }
            catch
            {
                // Ignore cleanup errors on failed login.
            }
            return;
        }

        var success = (LoginSuccessful)result;
        _session = session;
        IsConnected = true;
        _reconnectPending = false;
        _reconnectAttempt = 0;
        SlotName = slotName;
        SeedName = session.RoomState?.Seed ?? "unknown";
        ActiveSlotData = SlotData.FromDictionary(success.SlotData);
        StatusText = $"Connected ({SlotName} @ {SeedName})";

        if (ActiveSlotData.DeathLink)
        {
            _deathLinkService = session.CreateDeathLinkService();
            _deathLinkService.EnableDeathLink();
            _deathLinkService.OnDeathLinkReceived += link =>
            {
                _mainThreadQueue.Enqueue(() => OnDeathLinkReceived?.Invoke(link));
            };
        }
        else
        {
            _deathLinkService = null;
        }

        Plugin.Logger.LogInfo($"Connected to Archipelago as '{SlotName}' (seed '{SeedName}').");
        OnConnected?.Invoke(ActiveSlotData, SeedName, SlotName);
        OnItemsUpdated?.Invoke();
    }

    private void HandleSocketClosed(string reason)
    {
        if (!IsConnected && !IsConnecting)
        {
            return;
        }

        bool wasConnected = IsConnected;
        IsConnecting = false;
        IsConnected = false;
        _session = null;
        _deathLinkService = null;

        if (!_userRequestedDisconnect && !string.IsNullOrEmpty(_lastHost) && !string.IsNullOrEmpty(_lastSlot))
        {
            float delay = ReconnectDelays[Math.Min(_reconnectAttempt, ReconnectDelays.Length - 1)];
            _reconnectAttempt++;
            _reconnectPending = true;
            _nextReconnectTime = Time.unscaledTime + delay;
            StatusText = $"Connection lost — reconnecting in {delay:0}s...";
            Plugin.Logger.LogWarning($"AP socket closed unexpectedly ({reason}); reconnecting in {delay:0}s.");
            return;
        }

        StatusText = string.IsNullOrEmpty(reason) ? "Disconnected" : $"Disconnected: {reason}";
        if (wasConnected)
        {
            OnDisconnected?.Invoke(StatusText);
        }
    }

    public void TickReconnect()
    {
        if (!_reconnectPending || IsConnected || IsConnecting || _userRequestedDisconnect)
        {
            return;
        }

        if (Time.unscaledTime >= _nextReconnectTime)
        {
            _reconnectPending = false;
            Plugin.Logger.LogInfo($"Attempting Archipelago auto-reconnect (attempt #{_reconnectAttempt})...");
            Connect(_lastHost, _lastPort, _lastSlot, _lastPassword);
        }
    }

    public void Disconnect()
    {
        _userRequestedDisconnect = true;
        _reconnectPending = false;
        _reconnectAttempt = 0;
        DisconnectInternal(notifyUser: true);
    }

    public void Shutdown()
    {
        _userRequestedDisconnect = true;
        _reconnectPending = false;
        _reconnectAttempt = 0;
        IsConnecting = false;
        IsConnected = false;
        var oldSession = _session;
        _session = null;
        _deathLinkService = null;
        StatusText = "Disconnected";

        if (oldSession != null)
        {
            try
            {
                Task.Run(() => oldSession.Socket.DisconnectAsync()).Wait(500);
            }
            catch
            {
                // Ignore disconnect errors during shutdown.
            }
        }
    }

    private void DisconnectInternal(bool notifyUser)
    {
        bool wasConnected = IsConnected || SaveIsolationPatches.IsApProfileActive;
        IsConnecting = false;
        IsConnected = false;
        var oldSession = _session;
        _session = null;
        _deathLinkService = null;
        StatusText = "Disconnected";

        if (oldSession != null)
        {
            Task.Run(() =>
            {
                try
                {
                    oldSession.Socket.DisconnectAsync();
                }
                catch
                {
                    // Ignore disconnect errors.
                }
            });
        }

        if (notifyUser && wasConnected)
        {
            OnDisconnected?.Invoke("Disconnected by user");
        }
    }

    public void SendLocationChecks(params long[] locationIds)
    {
        if (locationIds.Length == 0)
        {
            return;
        }

        if (SaveIsolationPatches.IsApProfileActive)
        {
            var state = Plugin.Instance.ApState;
            bool added = false;
            foreach (long id in locationIds)
            {
                if (state.CompletedLocations.Add(id))
                {
                    added = true;
                }
            }
            if (added)
            {
                state.Save();
            }
        }

        if (!IsConnected || _session == null)
        {
            return;
        }

        var missing = locationIds
            .Where(id => _session.Locations.AllMissingLocations.Contains(id))
            .Distinct()
            .ToArray();

        if (missing.Length > 0)
        {
            _session.Locations.CompleteLocationChecks(missing);
        }
    }

    public bool IsLocationChecked(long locationId)
    {
        return _session != null && _session.Locations.AllLocationsChecked.Contains(locationId);
    }

    public void SendGoalComplete()
    {
        if (!IsConnected || _session == null)
        {
            return;
        }

        _session.SetGoalAchieved();
    }

    public void SendChatMessage(string message)
    {
        if (!IsConnected || _session == null || string.IsNullOrWhiteSpace(message))
        {
            return;
        }

        _session.Say(message.Trim());
    }

    public void SendDeathLink(string cause)
    {
        if (!IsConnected || _deathLinkService == null)
        {
            return;
        }

        _deathLinkService.SendDeathLink(new DeathLink(SlotName, cause));
    }

    public void ScoutLocations(IEnumerable<long> locationIds, Action<Dictionary<long, ScoutedItemInfo>> onComplete)
    {
        if (!IsConnected || _session == null)
        {
            return;
        }

        var ids = locationIds.Distinct().ToArray();
        if (ids.Length == 0)
        {
            onComplete(new Dictionary<long, ScoutedItemInfo>());
            return;
        }

        _session.Locations.ScoutLocationsAsync(ids).ContinueWith(task =>
        {
            if (task.IsFaulted || task.IsCanceled)
            {
                Plugin.Logger.LogWarning($"ScoutLocationsAsync failed: {task.Exception?.GetBaseException().Message}");
                return;
            }
            var result = task.Result ?? new Dictionary<long, ScoutedItemInfo>();
            _mainThreadQueue.Enqueue(() => onComplete(result));
        });
    }
}
