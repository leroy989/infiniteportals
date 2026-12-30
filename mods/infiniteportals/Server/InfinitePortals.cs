// InfinitePortals — map portals that never run out, and a single portal at the map device.
//
// Both halves ride the map's own stats, rewritten at activation through GameEvents.MapOpening:
//  - map_portal_limit: how many portals stand around the device (settings "portals", default 1; vanilla 6).
//  - map_%_chance_to_not_consume_portal_on_entry: 100 means entering through a portal never spends it.
//  - map_portal_expires_every_X_seconds: 0 turns the portal-expiry timer off.
// So the portals at the device, the ones inside the map, and the run itself stay open until the map is finished.

public sealed class InfinitePortals : IMod
{
    public void Load(IModContext mod)
    {
        string id = mod.Manifest.Id;
        int portals = mod.Settings<PortalSettings>().Portals;
        GameEvents.MapOpening.Add(id, request =>
        {
            if (request.Opening is not { } opening) return;
            request.Opening = opening with
            {
                Mods = opening.Mods
                    .WithFragmentStat(Stat.MapPortalLimit, portals)
                    .WithFragmentStat(Stat.MapPctChanceToNotConsumePortalOnEntry, 100)
                    .WithFragmentStat(Stat.MapPortalExpiresEveryXSeconds, 0),
            };
        });
    }

    sealed record PortalSettings(int Portals = 1);
}