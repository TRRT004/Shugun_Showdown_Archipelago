using System;
using System.Collections.Generic;
using AgentEnums;
using ShogunShowdown.Archipelago.Core;
using ShogunShowdown.Archipelago.Patches;
using ShopStuff;
using UnlocksID;

namespace ShogunShowdown.Archipelago.Gameplay;

public sealed class ItemReceiver
{
    public static bool BypassUnlockGate { get; private set; }

    private readonly ArchipelagoClient _client;

    public ItemReceiver(ArchipelagoClient client)
    {
        _client = client;
    }

    public void ProcessPendingItems(ApSaveData state)
    {
        var session = _client.Session;
        if (!_client.IsConnected || session == null)
        {
            return;
        }

        var received = session.Items.AllItemsReceived;
        if (state.LastProcessedItemIndex >= received.Count)
        {
            return;
        }

        bool stateDirty = false;
        bool saveDirty = false;

        for (int i = state.LastProcessedItemIndex; i < received.Count; i++)
        {
            long itemId = received[i].ItemId;
            ApplyItem(itemId, state, ref saveDirty);
            state.LastProcessedItemIndex = i + 1;
            stateDirty = true;
        }

        if (saveDirty && SaveDataManager.Instance != null)
        {
            SaveDataManager.Instance.StoreSaveData();
        }
        if (stateDirty)
        {
            state.Save();
        }
    }

    private static void ApplyItem(long itemId, ApSaveData state, ref bool saveDirty)
    {
        if (ApIds.TileItemIdToUnlockId.TryGetValue(itemId, out UnlockID tileUnlock))
        {
            UnlockViaBypass(tileUnlock);
            return;
        }

        if (ApIds.SkillItemIdToUnlockId.TryGetValue(itemId, out UnlockID skillUnlock))
        {
            UnlockViaBypass(skillUnlock);
            return;
        }

        if (ApIds.HeroDeckItemIdToHeroAndDeck.TryGetValue(itemId, out var heroDeck))
        {
            if (!state.UnlockedHeroDecks.TryGetValue(heroDeck.Hero, out var decks))
            {
                decks = new HashSet<int>();
                state.UnlockedHeroDecks[heroDeck.Hero] = decks;
            }
            decks.Add(heroDeck.DeckIndex);

            if (ApIds.HeroEnumToUnlockId.TryGetValue(heroDeck.Hero, out UnlockID heroUnlock))
            {
                UnlockViaBypass(heroUnlock);
            }
            return;
        }

        if (ApIds.HeroAbilityItemIdToHero.TryGetValue(itemId, out HeroEnum abilityHero))
        {
            state.UnlockedHeroAbilities.Add(abilityHero);
            if (Globals.Hero != null && Globals.Hero.HeroEnum == abilityHero && Globals.Hero.SpecialMove != null)
            {
                Globals.Hero.SpecialMove.IsEnabled = true;
            }
            return;
        }

        if (itemId == ApIds.ProgressiveDayItemId)
        {
            state.ProgressiveDaysReceived++;
            return;
        }

        if (itemId == ApIds.UndoMoveItemId)
        {
            state.ExtraUndoMoves++;
            if (state.UndoChargesInitializedForRun)
            {
                int maxCharges = Math.Min(
                    Plugin.Instance.Client.ActiveSlotData.MaxUndoCharges,
                    Plugin.Instance.Client.ActiveSlotData.StartingUndoCharges + state.ExtraUndoMoves);
                if (state.RemainingUndoCharges < maxCharges)
                {
                    state.RemainingUndoCharges++;
                }
            }
            return;
        }

        if (ApIds.ShopUpgradeItemIdToSlot.TryGetValue(itemId, out var shopSlot))
        {
            if (!state.UnlockedShopSlots.TryGetValue(shopSlot.Shop, out var slots))
            {
                slots = new Dictionary<ShopItemTypeEnum, int>();
                state.UnlockedShopSlots[shopSlot.Shop] = slots;
            }
            slots.TryGetValue(shopSlot.SlotType, out int current);
            slots[shopSlot.SlotType] = current + 1;
            return;
        }

        if (ApIds.SkullFillerAmounts.TryGetValue(itemId, out int skulls))
        {
            SkullMultiplierPatches.SuppressNext(() =>
            {
                Globals.KillCount += skulls;
                if (EventsManager.Instance != null)
                {
                    EventsManager.Instance.MetaCurrencyUpdate.Invoke(Globals.KillCount);
                }
            });
            saveDirty = true;
            return;
        }

        if (ApIds.CoinFillerAmounts.ContainsKey(itemId) || ApIds.ConsumableFillerPickups.ContainsKey(itemId))
        {
            state.PendingRunFillers.Add(itemId);
            return;
        }

        if (itemId >= 5201 && itemId <= 5205)
        {
            state.PendingRunTraps.Add(itemId);
            return;
        }

        Plugin.Logger.LogWarning($"Received unknown Archipelago item ID: {itemId}");
    }

    private static void UnlockViaBypass(UnlockID id)
    {
        if (UnlocksManager.Instance == null || UnlocksManager.Instance.Unlocked(id))
        {
            return;
        }

        try
        {
            BypassUnlockGate = true;
            UnlocksManager.Instance.Unlock(id);
        }
        finally
        {
            BypassUnlockGate = false;
        }
    }
}
