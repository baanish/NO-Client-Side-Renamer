using System.Reflection;
using HarmonyLib;
using NuclearOption.Networking;
using NuclearOption.UI;
using TMPro;
using UnityEngine;

namespace ClientSideRenamer;

/// <summary>Shows shared names where the game asks for a player's display name. Patched only when Map Overhaul shares names.</summary>
[HarmonyPatch(typeof(Player), nameof(Player.GetDisplayName))]
internal static class SharedNameLabelPatch
{
    // The target screen asks for the same label ten times a second.
    private static (string SteamLabel, string SharedName, LabelBox Box) _lastRequest;
    private static string _lastLabel;

    private static void Postfix(Player __instance, PlayerNameContext context, ref string __result)
    {
        if (SavedNamePatch.IsSaving || Plugin.FindSharedName(__instance.SteamID) is not { } sharedName)
        {
            return;
        }

        var request = (__result, sharedName, LabelBoxPatch.Current);
        if (!request.Equals(_lastRequest))
        {
            _lastLabel = SharedDisplayNames.FormatLabel(sharedName, name => FormatName(__instance, name, context), LabelBoxPatch.Current.Fits);
            _lastRequest = request;
        }

        __result = _lastLabel;
    }

    // A throwaway PlayerName keeps the game's own player number and server tag around the name.
    private static string FormatName(Player player, string name, PlayerNameContext context)
    {
        var formatted = new PlayerName(name, name);
        formatted.RebuildCachedNames(player.PlayerIndex, player.ServerTag);
        return formatted.GetDisplayName(context);
    }
}

/// <summary>
/// Marks the callers whose copy of the display name the game writes to disk: unit names go to Player.log and
/// recordings, and Block or Ban on the scoreboard goes to the block and ban lists. A shared name must never be saved.
/// </summary>
[HarmonyPatch]
internal static class SavedNamePatch
{
    // SetUnitName can re-enter itself while the game resolves a name, so a flag would clear too early.
    private static int _depth;

    public static bool IsSaving => _depth > 0;

    private static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(Aircraft), nameof(Aircraft.SetUnitName));
        yield return AccessTools.Method(typeof(LeaderBoardRightClickMenu), nameof(LeaderBoardRightClickMenu.BanAndAppendId));
    }

    private static void Prefix()
    {
        _depth++;
    }

    private static void Finalizer()
    {
        _depth--;
    }
}

/// <summary>The room for one label. The default has no limit: chat wraps, and HUD and map labels have no edge.</summary>
internal record struct LabelBox(TMP_Text Text, string Prefix, float Width, float Height)
{
    public bool Fits(string label)
    {
        if (Text == null)
        {
            return true;
        }

        var size = Text.GetPreferredValues(Prefix + label, Width, float.PositiveInfinity);
        return size.x <= Width && size.y <= Height;
    }
}

/// <summary>Marks the callers that put the display name in a box of limited size.</summary>
[HarmonyPatch]
internal static class LabelBoxPatch
{
    private static readonly AccessTools.FieldRef<LeaderboardPlayerEntry, TextMeshProUGUI> ScoreboardName =
        AccessTools.FieldRefAccess<LeaderboardPlayerEntry, TextMeshProUGUI>("textName");

    private static readonly AccessTools.FieldRef<InfoPanel_PlayerEntry, TextMeshProUGUI> FactionPanelName =
        AccessTools.FieldRefAccess<InfoPanel_PlayerEntry, TextMeshProUGUI>("playerName");

    private static readonly AccessTools.FieldRef<AircraftSelectionMenu, TMP_Text> AircraftMenuName =
        AccessTools.FieldRefAccess<AircraftSelectionMenu, TMP_Text>("playerName");

    private static readonly AccessTools.FieldRef<TargetScreenUI, TextMeshProUGUI> TargetScreenPilot =
        AccessTools.FieldRefAccess<TargetScreenUI, TextMeshProUGUI>("pilotText");

    private static readonly AccessTools.FieldRef<TargetScreenUI, TextMeshProUGUI> TargetScreenType =
        AccessTools.FieldRefAccess<TargetScreenUI, TextMeshProUGUI>("typeText");

    public static LabelBox Current { get; private set; }

    private static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(LeaderboardPlayerEntry), nameof(LeaderboardPlayerEntry.Setup));
        yield return AccessTools.Method(typeof(InfoPanel_PlayerEntry), nameof(InfoPanel_PlayerEntry.SetPlayer));
        yield return AccessTools.Method(typeof(AircraftSelectionMenu), nameof(AircraftSelectionMenu.Refresh));
        yield return AccessTools.Method(typeof(TargetScreenUI), "UpdateTargetInfo");
    }

    private static void Prefix(MonoBehaviour __instance)
    {
        Current = __instance switch
        {
            // Leaves room for the "(M)" the scoreboard puts before a muted player.
            LeaderboardPlayerEntry entry => Box(ScoreboardName(entry), "(M) "),
            InfoPanel_PlayerEntry entry => Box(FactionPanelName(entry), string.Empty),
            AircraftSelectionMenu menu => Box(AircraftMenuName(menu), string.Empty),
            TargetScreenUI screen => TargetScreenBox(screen),
            _ => default,
        };
    }

    private static void Finalizer()
    {
        Current = default;
    }

    private static LabelBox Box(TMP_Text text, string prefix)
    {
        var room = text.rectTransform.rect;
        var height = text.textWrappingMode == TextWrappingModes.NoWrap ? float.PositiveInfinity : room.height;
        return new LabelBox(text, prefix, room.width, height);
    }

    // The pilot line grows left from the screen's right edge towards the aircraft type.
    private static LabelBox TargetScreenBox(TargetScreenUI screen)
    {
        var type = TargetScreenType(screen);
        var pilot = TargetScreenPilot(screen);
        var room = ((RectTransform)pilot.transform.root).rect.width - type.preferredWidth * type.transform.localScale.x;
        return new LabelBox(pilot, "Pilot :  ", room / pilot.transform.localScale.x, float.PositiveInfinity);
    }
}
