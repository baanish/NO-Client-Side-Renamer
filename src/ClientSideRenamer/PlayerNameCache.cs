using System.Reflection;
using HarmonyLib;
using NuclearOption.Networking;

namespace ClientSideRenamer;

internal static class PlayerNameCache
{
    private static readonly MethodInfo ShowJoinMessageMethod = AccessTools.Method(typeof(Player), "ShowJoinMessage");

    private static readonly AccessTools.FieldRef<Player, PlayerName> PlayerNameCacheRef =
        AccessTools.FieldRefAccess<Player, PlayerName>("_playerNameCache");

    private static readonly AccessTools.FieldRef<Player, float> LastRequestedNameTimeRef =
        AccessTools.FieldRefAccess<Player, float>("_lastRequestedNameTime");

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
        }
    }
}
