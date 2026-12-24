# Changelog

## 0.3.0-beta-1 pre-release - 2026-12-24

Tested on Nuclear Option 0.35.3. Only some checks were repeated on 0.35.4.

### Added

- With Map Overhaul 0.8.0-beta-1 and sharing turned on, you can see your teammates' chosen names in place of their Steam names. Your own alias for a player always takes priority.

### Fixed

- The aircraft name now updates every time you change an alias. Previously, the map label, map tooltip, and kill and crash feed showed only the first change.
- The 3D HUD target label and the map target marker now show the new alias even if you keep the player targeted.
- Changing an alias no longer adds a second "joined the game" line for players already in the match.

### Not included

- This beta has no shared CSV rosters. If you upgrade from 0.2.0 or 0.2.1, you keep your aliases in `aliases.json` and your other settings. If a player's name came only from a roster, you'll see their Steam name instead. See [Upgrade from v0.2.0 or v0.2.1](docs/USER_GUIDE.md#upgrade-from-v020-or-v021).

## 0.2.0 and 0.2.1 pre-releases - 2026-09-09

These test builds added shared CSV rosters. Version 0.3.0-beta-1 doesn't include them. See the release pages for [0.2.0](https://github.com/baanish/NO-Client-Side-Renamer/releases/tag/v0.2.0) and [0.2.1](https://github.com/baanish/NO-Client-Side-Renamer/releases/tag/v0.2.1).

## 0.1.1 pre-release - 2026-08-31

### Changed

- Replaced the unbounded current-match dropdown with an eight-row, scrollable player list.
- Added case-insensitive player-name and SteamID64 search for large lobbies.
- Made duplicate player selection and ordering deterministic when the active registry contains repeated SteamID64 entries.
- Replaced the personal starter alias with two disabled, generic examples.
- Recreated a deleted alias file from the last valid in-memory document instead of restoring the starter template.
- Reported watcher binding failures without throwing through the Unity update loop.
- Documented host-local surfaces that may retain aliases without sending them to vanilla peers.

### Validation

- 35 tests pass, including 100-player filtering, duplicate IDs, roster changes, long Unicode names, deleted-file recovery, and watcher binding failures.
- The bounded player list was observed in-game with 28 players.

## 0.1.0 pre-release - 2026-08-30

This is the first two-person test build.

### Added

- SteamID64-first display aliases with an exact, case-sensitive Steam-name fallback.
- A versioned JSON alias file with validation and last-known-good retention.
- Automatic file reload with a 300 ms debounce and a manual reload action.
- An optional Configuration Manager editor with a current-match player dropdown.
- Cache invalidation after reload, save, remove, enable, and disable actions.
- A private-test `Baanish` to `Baanish | Reaper 5-2` starter mapping.

### Validation

- 22 alias-file tests pass.
- Remote aliases were observed on the tested tactical map, HUD marker, and aircraft MFD.
- Scoreboard and newly generated event-notification aliases were observed on the modded client.

### Known limits

- Vanilla-peer isolation has not passed in either join direction. Use this build only for the controlled two-person test.
- Existing rendered notifications are not rewritten after a reload.
- Spectator coverage in the editor is unverified.
- The starter mapping is for private testing and must be removed before a public or NOMM release.
