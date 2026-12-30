# Infinite Portals

A [LocalExile](https://github.com/LocalExile/LocalExile) mod: map portals that never run out, with a
single portal at the map device.

- **Infinite portals:** entering a map through a portal never spends it, and the run's portals never
  expire on a timer. Travel in and out of your map as many times as you like; the portals (and the
  run) stay until the map is finished. Dying does not close them either, matching vanilla.
- **One portal at the device:** activating a map stands a single portal around the device instead of
  six, so there is only one to click — no fighting through a ring of portals to run the next map.

Both are the map's own stats, rewritten at activation (`map_portal_limit`,
`map_%_chance_to_not_consume_portal_on_entry`, `map_portal_expires_every_X_seconds`), so they compose
with anything else that touches map portals.

## Settings

| Setting | Default | What it does |
|---|---|---|
| `portals` | 1 | How many portals stand around the map device (1–6). Portals are never consumed either way; set it to 6 for the vanilla ring. |

User values live in `data/mods/infiniteportals.json`. This mod has no chat commands.

## Install

Through Waypoint (it lists this repo as a repository source, and the community catalogue via the
`localexile-mod` topic), or manually: extract a release ZIP's contents into
`Mods/Binaries/infiniteportals/` and check `/mod` in game.

---

## Repository layout (maintainers)

This repo follows the official LocalExile-Mods **collection layout** so Waypoint can read it as a
repository source: the mod lives in [`mods/infiniteportals/`](mods/infiniteportals/) (its
[README](mods/infiniteportals/README.md) is the one Waypoint shows) and [`mods.json`](mods.json)
indexes it.

Releases are tags `infiniteportals-v<version>`; the workflow builds `infiniteportals-<version>.zip`
whose contents go straight into `Mods/Binaries/infiniteportals/`. To package locally from
`mods/infiniteportals/`:

```sh
python package.py --server "path/to/LocalExile" --archives "path/to/Archives"
```