Nuclear Option Client-Side Renamer v@VERSION@

TEST BUILD

Upgrading from v0.2.0 or v0.2.1

This beta has no shared CSV rosters. If a player's name came only from a
roster, you'll see their Steam name instead. You keep your own aliases and
other settings.

Your roster address and password stay in plain text in the .cfg file
listed under Install. This beta doesn't use them. To remove them:

1. Close the game.
2. Open the .cfg file in a text editor.
3. Delete every section whose heading starts with "[Remote CSV".
   There can be up to eight.

Requirements

- Nuclear Option 0.35.3 or 0.35.4. Tests ran on 0.35.3 (Steam build
  27560655). Only some checks were repeated on 0.35.4 (Steam build
  27635720).
- BepInEx 5, tested with 5.4.23.4
- BepInEx Configuration Manager, optional for the in-game editor
- Map Overhaul 0.8.0-beta-1 with sharing turned on, only if you want to
  see your teammates' chosen names

Install

The plugin-only archive contains the correct BepInEx directory tree. Extract
it beside NuclearOption.exe.

For a manual install from the flat NOMM archive, copy ClientSideRenamer.dll to:

  BepInEx/plugins/ClientSideRenamer/ClientSideRenamer.dll

Start the game once. The plugin creates:

  BepInEx/config/com.baanish.nuclearoption.clientsiderenamer.cfg
  BepInEx/config/ClientSideRenamer/aliases.json

The first-run template contains two disabled, generic examples. No alias is
active until you save a player in F1 or enable an entry in aliases.json.

Open BepInEx Configuration Manager with F1 by default. Select a player from
the scrollable Players list, or filter it with Search, then save the alias as
a SteamID64 mapping.

Configuration Manager is optional. Without it, edit aliases.json directly.
Automatic file watching is best effort. Restart the game if an edit is missed.

Known limits

- Over Steam on two PCs, a player without the mod joined a host with the
  mod and saw only Steam names.
- When a player with the mod joined a host without it, the host saw only
  Steam names. This was tested on one PC only, not over Steam.
- Host-local logs, ban-list labels, and third-party recordings may contain
  aliases even when vanilla peers do not receive them.
- Text rendered before a reload is not rewritten.
- Spectator coverage in the editor is unverified.

Source and full documentation:
https://github.com/baanish/NO-Client-Side-Renamer

MIT license. See LICENSE.txt.
