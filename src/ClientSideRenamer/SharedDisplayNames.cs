using System.Globalization;
using System.Reflection;
using BepInEx.Bootstrap;
using ClientSideRenamer.Aliases;

namespace ClientSideRenamer;

/// <summary>Reads the display names teammates chose for themselves in Map Overhaul, when it is installed.</summary>
internal static class SharedDisplayNames
{
    internal const string MapOverhaulGuid = "com.baanish.nuclearoption.mapoverhaul";

    private static Func<ulong, string> _get;

    public static bool TryBind(Action onChanged)
    {
        if (!Chainloader.PluginInfos.TryGetValue(MapOverhaulGuid, out var plugin) || plugin.Instance == null)
        {
            return false;
        }

        return TryBind(plugin.Instance.GetType().Assembly.GetType("NoMapOverhaul.SharedDisplayNames"), onChanged);
    }

    internal static bool TryBind(Type source, Action onChanged)
    {
        var get = source?.GetMethod("Get", BindingFlags.Public | BindingFlags.Static, null, [typeof(ulong)], null);
        var changed = source?.GetEvent("Changed", BindingFlags.Public | BindingFlags.Static);
        if (get?.ReturnType != typeof(string) || changed?.EventHandlerType != typeof(Action))
        {
            return false;
        }

        _get = (Func<ulong, string>)get.CreateDelegate(typeof(Func<ulong, string>));
        changed.AddEventHandler(null, onChanged);
        return true;
    }

    /// <summary>Returns the player's shared name, or null when there is none or the user has an alias for that player.</summary>
    public static string Find(ulong steamId, string steamName, AliasSnapshot aliases)
    {
        var sharedName = _get?.Invoke(steamId);
        return sharedName == null || aliases.TryResolve(steamId.ToString(CultureInfo.InvariantCulture), steamName, out _)
            ? null
            : sharedName;
    }

    /// <summary>Formats a label with the shared name, shortened until the label fits. The game's fonts draw "\u2026" as a blank, so this uses three dots.</summary>
    public static string FormatLabel(string sharedName, Func<string, string> format, Func<string, bool> fits)
    {
        var label = format(sharedName);
        for (var length = sharedName.Length - 1; length > 0 && !fits(label); length--)
        {
            label = format(sharedName[..length].TrimEnd() + "...");
        }

        return label;
    }
}
