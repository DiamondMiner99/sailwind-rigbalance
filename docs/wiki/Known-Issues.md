# Known Issues

Honest list. This is an early alpha and the gaps are worth stating plainly.

## Tested on a small number of hulls

The gizmo has been exercised on a brig and a schooner, in vanilla and with Shipyard
Expansion installed. It has not been driven across every hull in the game. The model is
hull-agnostic by construction, but that is an argument, not a test.

## Shipyard Expansion's three lug sails (fixed in SE v0.11.0)

Sails 156, 157 and 158, added by Shipyard Expansion, kept their center of effort outside
the part that gets scaled, so it did not move when the sail was resized. The gizmo detects
this, turns the COE marker red and says the reading is unreliable.

Shipyard Expansion v0.11.0 fixed it. On SE v0.10.1 and earlier the red marker appears
on those three sails, and updating Shipyard Expansion clears it.

**It was not fixed here, and would not have been.** It was a property of another author's
mod, and correcting another mod's data from this one is not something this mod does. The
detection stays in place, because it measures each sail's own geometry rather than an SE
version number, so it reports the same condition wherever it turns up next.

## The center of mass ignores cargo

The center of mass marker, the heel and the waterline all use the hull's keel data, which is the
design center of mass. They do not include where cargo sits in the hold or where a player
stands on deck, both of which the game does account for while sailing. Her weight, cargo
included, still counts toward how deep she sits.

This is deliberate: the shipyard judges a hull and its rig, not today's loading. It also has
to be this way. The game only maintains the loaded value for the boat you sailed in on, not
for a boat you are looking at before buying, and while a boat is in the shipyard the game
counts you as standing aboard wherever you really are, which puts that value kilometers off
the boat when you are ashore.

## Breathing Lateens' lateens read with the game's own force

Breathing Lateens works out its lateen force every frame from the live sail and wind, and it
skips that in a shipyard, so there is none of its force for the ring to read. Lateens are read
with the game's own force instead.

At sea its lateens pull harder. A rough estimate from its source, for one lateen at its default
yard pitch and sheet, leaving out swing limits and the twist in the cloth:

| Apparent wind off the bow | Drive | Side force |
|---|---|---|
| 30 degrees | about 1.7x | about 1.5x |
| 50 degrees | about 1.7x | about 1.2x |
| 60 degrees | about 1.7x | about the same |
| 90 degrees | about 1.6x | about a third |

More side force close-hauled means more heel, and heel adds weather helm on any rig. On a rig
that mixes lateens with other sails, the lateens also count for more in the balance. So
close-hauled the boat carries more weather helm than the ring shows, most of all with the
lateens aft. How much depends on the yard pitch and sheet you set while sailing, which the
shipyard has no way to know.

## No comparison against the previous rig

The markers show where the rig stands now, not where it stood before the pending order, so
comparing two rigs means remembering where the ball was.

## The overlay camera

Drawing the markers on top of the hull uses a second camera on an otherwise unused Unity
layer. It is the least conventional thing the mod does. If another mod ever conflicts with
it, set `DrawThroughHull = false`, which leaves a working gizmo with the inner markers
occluded rather than a broken screen.

If every layer on your install is already named by other mods, the mod cannot claim one and
falls back automatically. It logs when this happens.
