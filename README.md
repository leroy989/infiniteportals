# Infinite Portals

Map portals for LocalExile that never run out, with a single portal at the map device.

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

User values live in `data/mods/infiniteportals.json`.

## Chat commands

None.

## Install

Drop the release ZIP's contents into `Mods/Binaries/infiniteportals/` (or install through Waypoint,
which lists this mod via the `localexile-mod` topic), then `/mod` should show it loaded.