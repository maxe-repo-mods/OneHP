# OneHP

Forces every player's max health to 1 by default. Set per-player limits to give
players different max health, or use handicap mode to limit only listed players.

R.E.P.O. BepInEx mod. Host-side only.

## Features

- Max health is forced to the configured limit and current health is capped at that limit (default 1)
- Per-player limits override the default, and handicap mode applies limits only to listed players
- Healing (health packs, truck heal, revive) cannot raise health above the limit
- Health upgrades are overridden back to the limit
- Health packs and health upgrades are removed from the shop (configurable)
- Only the host needs the mod — other players are affected even without it

## How it works

Each player's client owns its own health. The host sends the game's own `UpdateHealthRPC`
(which the host is allowed to send for any player) to set max health and health for
players with a limit. Once max health is the limit, the game's own heal logic clamps to it.

## Installation

Requires [BepInEx 5.x](https://thunderstore.io/c/repo/p/BepInEx/BepInExPack/).

Place `OneHP.dll` in `BepInEx/plugins/`.

Configuration file is generated at `BepInEx/config/maxenterme.OneHP.cfg` on first launch.

## Configuration

Settings can also be changed in-game with [REPOConfig](https://thunderstore.io/c/repo/p/REPOModding/REPOConfig/)
and take effect within a second. Shop settings apply from the next shop visit. Turning `Enabled` off stops forcing health and shop removal; players keep their
current values until the next level loads their normal max health.

| Section | Key | Default | Range | Description |
|---------|-----|---------|-------|-------------|
| General | Enabled | true | - | Enable max health limits |
| General | MaxHealth | 1 | 1-100 | Max health forced on unlisted players when `ApplyToUnlistedPlayers` is true |
| General | PlayerMaxHealth | | - | Per-player max health limits |
| General | ApplyToUnlistedPlayers | true | - | Apply `MaxHealth` to players without a per-player limit |
| Shop | RemoveHealthPacks | true | - | Do not stock health packs in the shop |
| Shop | RemoveHealthUpgrades | true | - | Do not stock health upgrades in the shop |

## Per-player limits

Use in-game player names, for example `PlayerMaxHealth = Alice=1;Bob=50`.
Names are matched ignoring case and surrounding spaces. Names cannot contain `;`.
Health values are clamped to 1-100. Invalid entries are ignored and log a warning.

For handicap mode, set `ApplyToUnlistedPlayers = false`. Unlisted players keep
their normal max health and can benefit from health upgrades. The Shop settings still
apply to everyone, so set `RemoveHealthPacks` and `RemoveHealthUpgrades` to `false` if
unlisted players should be able to buy them.

Raising a player's limit during a level raises their max health but not their current
health; they are healed up to the new limit as usual.

When a player loses their limit because you remove them from the list in handicap
mode or turn off `ApplyToUnlistedPlayers` while they are unlisted, they keep their
current values until the next level loads their normal max health.

## Build

```bash
dotnet build -c Release
```
