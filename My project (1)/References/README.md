# Il Rituale – Environment references

This folder collects the references we used to design the environment of *Il Rituale*:
a night-time clearing in an ancient forest, where a young apprentice witch prepares her first spell.

## Map

| File | What it is |
| --- | --- |
| `01_mappa.png` | map of the environment|

The layout follows a "star" structure: the **clearing** with the altar, cauldron and grimoire is
the centre of the experience, and paths through dense forest lead to the other areas.

| # | Area | Role in the experience |
| --- | --- | --- |
| 1 | Bridge over the stream | Crossing point toward the meadow |
| 2 | Stream | Natural border; source of water-related ingredients |
| 3 | Clearing (altar, cauldron, grimoire) | Starting point and heart of the ritual |
| 4 | Stone ruins | Secondary area, built with modular stone pieces |
| 5 | Dead tree | Landmark at the end of the southern path |
| 6 | Paths between the trees | Guide the player without visible UI |
| 7 | Dense forest | Closes the space and hides the terrain edges |
| 8 | Meadow beyond the stream | Background area, seen from the bridge |

## Mood and lighting

| File | What we take from it |
| --- | --- |
| `03_ponte_nebbia.png` | **Main mood reference.** Blue moonlight, fog, dark tree silhouettes, wooden bridge |
| `02_montagne.png` | Mountains around the valley, closing the horizon |
| `04_sentiero_bosco.png` | Dirt paths and dense vegetation at eye level |
| `05_strega_calderone.png` | Theme: cauldron with green potion and fire, twisted trees, moon |

## Visual choices derived from the references

- **Time of day:** night, with a cold blue moon as the main light and fog to hide the distance.
- **Warm accents:** the cauldron fire, a lantern on the bridge and the grimoire's glow are the only
  warm or magical light sources, so they guide the player's eye.
- **Style:** realistic PBR textures (normal map + packed Metallic/AO/Smoothness), not the cartoon style
  of `05_strega_calderone.png`, which we use only for the theme.

## Sources

The reference images were collected from the web for internal design use only and are not part of the
build.
