# Infinite Portals

A LocalExile mod repository, laid out like the official LocalExile-Mods collection so Waypoint can
read it as a repository source: the mod lives in `mods/infiniteportals/` and `mods.json` indexes it.

The mod itself: map portals that never run out, with a single portal at the map device. See
[`mods/infiniteportals/README.md`](mods/infiniteportals/README.md) and its `settings.json` for details.

## Releases

Tags are `infiniteportals-v<version>`; the release workflow builds `infiniteportals-<version>.zip`
(its contents go straight into `Mods/Binaries/infiniteportals/`). To package locally from
`mods/infiniteportals/`:

```sh
python package.py --server "path/to/LocalExile" --archives "path/to/Archives"
```