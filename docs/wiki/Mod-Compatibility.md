# Mod Compatibility

The mod only reads. It applies seven Harmony postfixes to shipyard methods, each of which
does nothing but set a flag, so it cannot break another mod's behavior.

## Shipyard Expansion

Supported, and it was a target from the start rather than an afterthought.

**Resized sails are handled correctly.** Sailwind's own center of effort sits inside the
part Shipyard Expansion scales, so it follows a width change, a height change, or both,
and the sail area that the force model reads is refreshed by SE on every resize. There is
no lookup table of sail sizes anywhere in this mod; every center of effort is measured from
the sail as it stands.

**Rotated spars are handled correctly.** Raising or lowering a spar changes where the
center of effort sits without changing the sail's area, and the marker follows, because it
reads the sail's live geometry.

**Sails added to stays are included.** The mod walks the boat's masts and their sails,
which is the same traversal Shipyard Expansion itself uses to reach every sail on a boat.

**Keel options are included.** Shipyard Expansion adds a deep keel to the kakam, the dhow
and the cog, and a cladding option to the sanbuq. Each of these moves the center of mass,
and the center of mass marker follows.

### The one caveat, on Shipyard Expansion v0.10.1 and earlier

Shipyard Expansion adds three lug sails of its own. On those three, up to SE v0.10.1, the
center of effort is attached outside the part that gets scaled, so it stays put when the
sail is resized. The gizmo cannot give an honest combined figure when one of them is on the
boat.

When that happens the COE marker turns **red** and a line of text says the marker is
unreliable.

Shipyard Expansion v0.11.0 fixed it, so on current SE those three sails read like any
other. The gizmo has no setting for this and does no version check: it measures where each
sail's center of effort is parented, so it stops reporting the problem when the problem is
gone.

That is all it ever did. It does not correct the sail, patch Shipyard Expansion, or work
around it without saying so.

## Other mods

The mod declares soft dependencies on Shipyard Expansion, Sail Collision Fix, NAND Tweaks,
Towable Boats and HMS Leopard. That is purely a load-order request so their patches are
applied before it reads anything. What is actually installed is detected at runtime through
the BepInEx chainloader, never assumed from the dependency list, and logged at startup.

**Drydock** adds keel weight options through the same mechanism Sailwind and Shipyard
Expansion use, so those are picked up too.

**MoreSailwindSails** patches the game's sail force function for its own sails. The mod drives
that same function rather than a copy of it, so those sails are read with that mod's changes,
and its Fisherman's Stays are not counted as part of the hull. Its sails keep their center of
effort outside the part a resize scales and place it themselves on every force update, so it
follows their size. The mod checks for that and does not turn the COE marker red for them.

**Breathing Lateens** replaces the force of lateen sails with its own lift and drag model. It
works that force out every frame from the live sail and the live wind, and it stops doing so in
a shipyard, so this mod reads every lateen there with the game's own force. At sea its lateens
drive harder and, close-hauled, push sideways harder, so expect more weather helm than the ring
shows, most of all with the lateens aft. [Known Issues](Known-Issues) has rough figures. A lateen
left set when the boat comes into the shipyard would carry its last force from sea into every
bearing; the mod sets that aside for its own reading and leaves the sail as it was.

**NANDTweaks** and **HMS Leopard** both change the shipyard camera. NANDTweaks' camera
tweak raises the view with the right mouse button, the same control this mod uses; with
`ExtendShipyardCamera` on, this mod's lift replaces it in the shipyard, from the deck to the
top of the rig. Leopard replaces the zoom everywhere, out to 80 m, and this mod leaves the zoom
to it.

**Sail Info** and **Mariner's HUD** show sail numbers while sailing. They do not overlap
with this mod, which only runs in the shipyard.

## Version drift

Everything the mod reaches into is looked up by name at load, and a lookup that fails is
logged and degraded rather than thrown. If a game or Shipyard Expansion update moves
something, expect a warning in the log and a missing feature, not a crash.

The startup log records the game version, the Unity version, the BepInEx version, the path
the plugin loaded from, and which of the seven hooks applied. That is the first thing to
check after any update.
