# Nuclear Option Client-Side Renamer

Use local callsigns for Nuclear Option players without changing their Steam identities. This BepInEx 5 plugin maps SteamID64 values to display aliases and applies them when the game resolves player names.

> **v0.3.0-beta-1 is a test build for Nuclear Option 0.35.3 and 0.35.4.** This beta has no shared CSV rosters. If you use them in v0.2.0 or v0.2.1, [read the upgrade instructions](docs/USER_GUIDE.md#upgrade-from-v020-or-v021) before installing. See [what has and hasn't been tested on each game version](docs/TESTING.md).

## Install

1. Install BepInEx 5 for Nuclear Option.
2. Copy `ClientSideRenamer.dll` to `BepInEx/plugins/ClientSideRenamer/`.
3. Start the game once.

The first run creates:

- `BepInEx/config/com.baanish.nuclearoption.clientsiderenamer.cfg`
- `BepInEx/config/ClientSideRenamer/aliases.json`

The JSON file is created with two disabled, generic examples. No alias is active until you save a player in F1 or enable an entry in the file. Name-only mappings are exact and case-sensitive. Saving a player through the F1 editor creates a stable SteamID64 mapping.

## Add an alias in-game

The in-game editor requires BepInEx Configuration Manager.

1. Join a match.
2. Open BepInEx Configuration Manager (`F1` by default) and expand **Nuclear Option Client-Side Renamer**.
3. Select a player from the scrollable **Players** list. Use **Search** for large lobbies.
4. Enter the alias and select **Save**.

The editor writes the alias file through a same-directory temporary file and invalidates the game's current player-name caches. The player list includes nonzero-SteamID players registered in the active match. It stays eight rows tall and can filter by original name or full SteamID64. Spectator coverage has not been verified.

Configuration Manager is optional. Without it, edit `aliases.json` directly and rely on best-effort file watching or a restart. With it, **Reload now** provides a manual reload.

## Names chosen in Map Overhaul

To see a teammate's chosen name in place of their Steam name, install Map Overhaul 0.8.0-beta-1 and [turn on sharing](docs/USER_GUIDE.md#names-chosen-in-map-overhaul). Your own alias for that player always takes priority.

Neither mod needs the other. To hide chosen names, turn off **Show teammate display names** in Map Overhaul.

The kill feed, the target list, chat mentions, and the vote-kick panel keep the Steam name instead of the chosen name.

## Documentation

- [User guide](docs/USER_GUIDE.md): installation, configuration, JSON editing, reload behavior, and troubleshooting.
- [Design](docs/DESIGN.md): architecture, deliberate decisions, constraints, and review questions.
- [Testing](docs/TESTING.md): current evidence, open multiplayer checks, and release gates.
- [Releasing](docs/RELEASING.md): reproducible packages, GitHub publication, and the eventual NOMM submission.
- [Changelog](CHANGELOG.md): versioned changes and known limits.

## Build

Pass the installed Nuclear Option directory as `GamePath`:

```powershell
dotnet test .\ClientSideRenamer.sln -p:GamePath='D:\SteamLibrary\steamapps\common\Nuclear Option'
dotnet build .\src\ClientSideRenamer\ClientSideRenamer.csproj -c Release -p:GamePath='D:\SteamLibrary\steamapps\common\Nuclear Option'
```

The release DLL is written to `src/ClientSideRenamer/bin/Release/netstandard2.1/`. Building does not copy files into the game directory.

## Scope and release gate

The plugin changes the name returned by a central game resolver. It does not modify Steam authentication or player IDs. The hook can reach multiple name consumers, but the host and server code share a process when a player hosts a match.

Over Steam on two PCs, a player without the mod joined a host with the mod and saw only Steam names.

When a player with the mod joined a host without it, the host saw only Steam names. This was tested on one PC only, not over Steam. Until this test also passes over Steam, the project must not claim that players without the mod can never see aliases.

Lobby-browser titles are out of scope because they use separate Steam lobby metadata. Host-local logs, ban-list labels, and local third-party recordings may contain an alias even when no vanilla peer receives it.

## License

[MIT](LICENSE)
