using System.Reflection;
using HarmonyLib;
using NuclearOption.Networking;
using NuclearOption.PhysicalHUD;
using UnityEngine;
using UnityEngine.UI;

namespace ClientSideRenamer;

internal static class PlayerNameCache
{
    private static readonly MethodInfo ShowJoinMessageMethod = AccessTools.Method(typeof(Player), "ShowJoinMessage");

    private static readonly AccessTools.FieldRef<Player, PlayerName> PlayerNameCacheRef =
        AccessTools.FieldRefAccess<Player, PlayerName>("_playerNameCache");

    private static readonly AccessTools.FieldRef<Player, float> LastRequestedNameTimeRef =
        AccessTools.FieldRefAccess<Player, float>("_lastRequestedNameTime");

    private static readonly AccessTools.FieldRef<PhysicalHMDCenter, Unit> HudCachedTargetRef =
        AccessTools.FieldRefAccess<PhysicalHMDCenter, Unit>("cachedTarget");

    private static readonly AccessTools.FieldRef<TargetMarker, Text> MapMarkerPlayerTextRef =
        AccessTools.FieldRefAccess<TargetMarker, Text>("infoPlayer");

    private static readonly AccessTools.FieldRef<InfoPanel_PlayerEntry, Player> FactionPanelPlayerRef =
        AccessTools.FieldRefAccess<InfoPanel_PlayerEntry, Player>("player");

    private static readonly AccessTools.FieldRef<InfoPanel_PlayerEntry, InfoPanel_Faction> FactionPanelRef =
        AccessTools.FieldRefAccess<InfoPanel_PlayerEntry, InfoPanel_Faction>("factionInfoPanel");

    public static void RefreshAll()
    {
        var players = UnitRegistry.playerLookup.Values
            .Where(player => player != null)
            .ToArray();

        UnitRegistry.cachedPlayerNames.Clear();

        foreach (var player in players)
        {
            // The game leaves its join message subscribed after showing it. A player with no name yet hasn't been announced.
            if (PlayerNameCacheRef(player) != null)
            {
                player.OnNameResolved.RemoveListener(
                    AccessTools.MethodDelegate<Action<PlayerName>>(ShowJoinMessageMethod, player));
            }

            PlayerNameCacheRef(player) = null;
            LastRequestedNameTimeRef(player) = float.NegativeInfinity;
            player.Steam_OnPersonaStateChanged();
            if (player.Aircraft != null)
            {
                player.Aircraft.SetUnitName();
            }
        }

        RefreshLabels();
    }

    public static void RefreshLabels()
    {
        RefreshTargetLabels();
        RefreshPlayerLists();
    }

    private static void RefreshPlayerLists()
    {
        foreach (var entry in UnityEngine.Object.FindObjectsByType<InfoPanel_PlayerEntry>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var player = FactionPanelPlayerRef(entry);
            if (player != null)
            {
                entry.SetPlayer(player, FactionPanelRef(entry));
            }
        }

        foreach (var entry in UnityEngine.Object.FindObjectsByType<LeaderboardPlayerEntry>(FindObjectsSortMode.None))
        {
            if (entry.Player != null)
            {
                entry.Setup(entry.Player);
            }
        }
    }

    private static void RefreshTargetLabels()
    {
        if (PhysicalHMDCenter.i != null)
        {
            HudCachedTargetRef(PhysicalHMDCenter.i) = null;
        }

        if (DynamicMap.i == null)
        {
            return;
        }

        foreach (var marker in DynamicMap.i.mapMarkers.OfType<TargetMarker>())
        {
            if (marker.GetUnit() is Aircraft aircraft && aircraft.Player != null)
            {
                MapMarkerPlayerTextRef(marker).text = aircraft.Player.GetDisplayName(PlayerNameContext.Other);
            }
        }
    }
}
