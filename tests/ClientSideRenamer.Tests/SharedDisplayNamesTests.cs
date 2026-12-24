using System.Collections.Generic;
using ClientSideRenamer.Aliases;
using Xunit;

namespace ClientSideRenamer.Tests;

public sealed class SharedDisplayNamesTests
{
    private static readonly AliasSnapshot Aliases = new(
        new Dictionary<string, string> { ["42"] = "By ID" },
        new Dictionary<string, string> { ["Goose"] = "By name" });

    [Theory]
    [InlineData(42, "Maverick", null)]
    [InlineData(43, "Goose", null)]
    [InlineData(43, "goose", "Viper 1")]
    [InlineData(43, null, "Viper 1")]
    [InlineData(7, "Maverick", null)]
    public void A_shared_name_shows_only_for_players_without_an_alias(ulong steamId, string? steamName, string? expected)
    {
        Assert.True(SharedDisplayNames.TryBind(typeof(CurrentMapOverhaul), () => { }));

        Assert.Equal(expected, SharedDisplayNames.Find(steamId, steamName, Aliases));
    }

    [Theory]
    [InlineData(99, "[3] Viper | Lead 1")]
    [InlineData(18, "[3] Viper | Lead 1")]
    [InlineData(14, "[3] Viper |...")]
    [InlineData(12, "[3] Viper...")]
    [InlineData(2, "[3] V...")]
    public void Only_the_shared_name_is_shortened_to_fit(int room, string expected)
    {
        Assert.Equal(expected, SharedDisplayNames.FormatLabel("Viper | Lead 1", name => "[3] " + name, label => label.Length <= room));
    }

    [Fact]
    public void Changes_are_forwarded()
    {
        var changes = 0;

        Assert.True(SharedDisplayNames.TryBind(typeof(CurrentMapOverhaul), () => changes++));
        CurrentMapOverhaul.RaiseChanged();

        Assert.Equal(1, changes);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(typeof(MapOverhaulWithoutChanged))]
    [InlineData(typeof(MapOverhaulWithOtherGet))]
    public void A_missing_or_different_interface_is_not_bound(Type? source)
    {
        Assert.False(SharedDisplayNames.TryBind(source!, () => { }));
    }

    private static class CurrentMapOverhaul
    {
        public static event Action? Changed;

        public static string? Get(ulong steamId) => steamId == 7 ? null : "Viper 1";

        public static void RaiseChanged() => Changed?.Invoke();
    }

    private static class MapOverhaulWithoutChanged
    {
        public static string? Get(ulong steamId) => null;
    }

    private static class MapOverhaulWithOtherGet
    {
#pragma warning disable CS0067
        public static event Action? Changed;
#pragma warning restore CS0067

        public static string? Get(string steamId) => null;
    }
}
