# vr-course-polito-group-27

# Ritual: VR Experience

## Project Overview
**Ritual** is a first-person immersive VR experience in which the player takes on the role of a young apprentice witch alone in an ancient forest, brewing her first spells to complete her initiation trial.

Blending a fairytale, mysterious, and slightly eerie tone, the experience alternates between contemplative exploration and the satisfaction of crafting spells.

### Group Members
- Bazan Stefano
- Ben hassen Ines
- Carlini Nicolo'
- Carolillo Ivan
- Restuccia Giuseppe

## Documento A0
[LINK Concept](https://docs.google.com/document/d/1ZH_OmsGo6RZMYgo-krfmaInTpPxGHdJSctzhfD9dx5Y/edit?usp=sharing)


## Concept & Gameplay Loop
Each spell follows a core three step loop:
1. **Read the Grimoire:** Check the recipe page at the bookstand.
2. **Explore & Gather:** Search the forest for the right magical ingredients while avoiding useless or harmful ones.
3. **Brew at the Cauldron:** Return to the central altar and perform the preparation sequence (adding ingredients, crushing, and adjusting the fire).

### Evolving Forest Progression
The player always starts from the central clearing and returns to the bookstand. Every completed spell transforms the same environment and unlocks access to the next area:
- **Part 1 — Firefly Light Spell:** Ignites the cauldron and fills the forest with fireflies, revealing new paths.
- **Part 2 — Root Bridge Spell:** Grows roots across the stream to form a bridge.
- **Part 3 — Rain Spell:** Summons rain, causing new ingredients to sprout.
- **Final Part: Initiation Portal:** With the last page of the Grimoire torn into riddles and guided by the crow, the player gathers the final ingredients across the fully unlocked forest, completes the brew, clears the fog, and steps through the glowing portal to become a witch.



## Environment, Lighting & Atmosphere
- **Visual Style:** Semi-realistic night forest under moonlight, wrapped in a light fog, with a few stylized magical touches (glowing ingredients, sparkles, the potion's light)
- **Star-Shaped Layout:** A central clearing (bookstand and cauldron) branching out into distinct micro-zones: the **stream**, the **stone ruins**, the **hollow tree** *(+ 4th zone TBD)*, bounded naturally by dense trees instead of an open world.
- **Modular Kit Optimization:** A compact set of trees, rocks, and bushes reused with scale, rotation, and color variations, plus flat silhouettes for distant trees.
- **Diegetic Guidance:** Magical ingredients emit a subtle glow and distinct sound cues so players can navigate in the dark without an intrusive UI.
- **3D Spatial Audio:** Layered ambient sounds (rustling leaves, wind, creaking wood, owls, flowing water), magical feedback (crystalline chimes, dark hisses from cauldron smoke), and an evolving soundscape (fireflies, rain).


## Assignment 2: Environment & Lighting
This milestone replaces the **A1 blockout** with real, textured modular assets configured as prefabs and lit with **baked lighting** across two dedicated scenes:

- **Environment Scene** (`Assets/Scenes/A2-Environment.unity`): Star-shaped forest layout assembled using textured modular prefabs.
- **Lighting Scene** (`Assets/Scenes/A2-Lighting.unity`): Night/dusk atmosphere, fog, and baked lighting setup.
- **Prefabs** (`Assets/Prefabs/`): Reusable modular prefabs (trees, bushes, props, and landmarks).

### Technical Notes
- **Baked Lighting:** The moon (directional) and the lamppost are *Mixed* lights baked with *Shadowmask*; environment objects are marked *Static*; light probes light the dynamic objects and the trees painted on the Terrain.
- **Modular Variations:** Trees are painted with the Terrain tree tool with random height and color variation; rocks and props are reused as prefabs with different scale and rotation.

### Environment references
All the references for the environment (top-down map, mood images and the visual choices we derived from them) are in the [`References/`](References/) folder. Start from [`References/01_mappa_annotata.png`](References/01_mappa_annotata.png).

### External Assets
- **Cauldron** (cauldron): https://skfb.ly/oouzP
- **Footbridge** (bridge over the stream): https://skfb.ly/6CCxB
- **Tree** (forest, Terrain tree tool): https://skfb.ly/6WMUp
- **Grimoire** (grimoire): https://sketchfab.com/3d-models/grimoire-in-purple-leather-c838488d18fd49debeead502c43be615
- **Lamppost** (lamppost): https://sketchfab.com/3d-models/medieval-lamp-post-f37c2d78653744349e4e09ca2f5480ae
- **Crow** (crow guide): https://sketchfab.com/3d-models/game-ready-crow-7f41fdc16ea3442788355809271cc50d
- **Bird feathers** (owl feather ingredient): https://sketchfab.com/3d-models/bird-feathers-atlas-3251932626ff424889c2a1c9479e1e13
- **Bookstand** (lectern): https://sketchfab.com/3d-models/book-stand-fb784262748d414fa1ff882a871a5af8
**Sound effects and music** (Pixabay — Pixabay Content License)
- **Crow caw** (crow intro): LINK
- **Book open** (Grimoire): LINK
- **Magic chime** (feather pickup): LINK
- **Potion splash** (cauldron): LINK
- **Smoke puff** (empty cauldron): LINK
- **Glass bottle clink** (bottles): LINK
- **Night forest ambience**: LINK
- **River stream**: LINK
- **Campfire crackling**: LINK
- **Owl hoot**: LINK
- **Music** (intro loop): LINK
### Tools
- `Assets/Editor/MaskMapPacker.cs`: channel packing for URP Lit (R = Metallic, G = Ambient Occlusion, A = Smoothness, with roughness inverted). Written with the help of an AI assistant.
- `Assets/Editor/AlphaCombiner.cs`: merges a color map and an alpha map into one RGBA texture. Written with the help of an AI assistant.
- The grimoire's base color texture was edited to write the recipe on the pages.


## Assignment 3: Interaction

**Scene to open:** `Assets/Scenes/A3-Interaction.unity`
**Setup:** Composition of scenes. `A3-Interaction` only holds the *Interaction System* object; on Play, `A3SceneLoader` additively loads `A2-Environment` (forest, props, player) and `A2-Lighting` (moon, lamppost, baked lighting) and sets `A2-Lighting` as the active scene, so the A2 lighting and fog are used as they are.
**Project type:** Desktop

### Four decisions
- **Sensor:** Ray from the centre of the first-person camera (3 m). The ritual objects are small and close together (book on the lectern, cauldron, feathers), so the player must be able to pick exactly the one they are looking at; a trigger would select several at once.
- **Signifier:** Glow plus prompt. The targeted object glows (emission) and a short prompt appears under the crosshair (e.g. "[F] Apri il Grimorio"). It only appears on objects that can be used *at that moment* of the ritual, and disappears as soon as the player looks away.
- **Contract:** Abstract base class `Interactable` (`Interact()`, `Prompt`, `CanInteract`, highlight handling). `InteractionSensor` only talks to `Interactable`, so a new object just needs a new subclass.
- **Feedback:** The reaction is its own confirmation: the book bursts into sparkles and opens, the feather flies into the pouch, the potion splashes and changes colour. The only extra cue is the "Obiettivo" text in the top-left corner, which tells the player the next step of the ritual.

### Interactable objects (non-VR projects)
| Object | Class | How to trigger it | What happens |
| --- | --- | --- | --- |
| `Book` (Grimoire on the lectern) | `GrimoireReveal` | Look at it + **F** / left click | Sparkles and light, the closed grimoire turns into the open one. Pressing F again opens the recipe page ("Luce di Lucciole") up close; F or Esc closes it. |
| `Feathers` (Owl feather in the forest) | `IngredientGather` | Look at it + **F** / left click (after the book is opened) | The feather rises, spins and disappears into the player's pouch as the first ingredient. |
| `Cauldron (1)` | `CauldronBrew` | Look at it + **F** / left click (after picking the feather) | The feather flies from the player into the potion, which splashes, smokes and takes the ingredient's colour. With an empty pouch it only puffs grey smoke. |
| `crowrigconjay` (the Crow) | `CrowGuide` | Automatic at the start (F skips a line) | The view moves close to the crow, which hops and explains the ritual in subtitles; then the view returns to the player and the first objective appears. |

### Notes for the reviewer
- Controls: **WASD + mouse** to move and look, **F** or **left click** to interact.
- The experience is a guided ritual: **Crow → Grimoire → Owl feather → Cauldron**. Objects only glow and react when it is their turn (`RitualProgress` step), so the feather and the cauldron do nothing until the book has been opened.
- Interaction input uses the new Input System (`InputAction` in `InteractionSensor`). *Active Input Handling* is set to **Both** only because the first-person controller from A1/A2 still reads the old Input Manager.
- The project is developed as a desktop first-person prototype; the VR version described in the concept is planned for later milestones.
- All interaction scripts are in `Assets/Scripts/Interaction`.

## Assignment 4: Responsive Feedback

**Scene to open:** `Assets/Scenes/A4-Feedback.unity`
**Built on:** A3 scene (a copy of `A3-Interaction`, which still loads `A2-Environment` and `A2-Lighting`). Added: a sound on every interaction, an Audio Mixer with ambience, object sounds and music, a physics reaction on the cauldron, and an animated arrival of the crow at the start of the ritual.

### Audio on interactions
| Interaction (object) | Sound | Mixer group |
| --- | --- | --- |
| `crowrigconjay` (Crow) | Crow caw at the start and on every line of the introduction | SFX |
| `Book` (Grimoire) | Magic page sound when the book opens, page sound when the recipe is opened up close | SFX |
| `Feathers` (Owl feather) | Soft magic chime when the feather is gathered | SFX |
| `Cauldron (1)` | Splash and bubbling when the feather is thrown in; a short puff when the pouch is empty | SFX |

All interaction sounds are played by the shared base class `Interactable` (`PlaySound`), through `SoundFX`, which routes every one-shot to a mixer group.

### Physics behavior
- **What it is:** when the feather falls into the cauldron, a magic shockwave pushes away five potion bottles standing around it; they fly, fall on the ground, roll and clink (`ImpactSound`, louder for harder hits).
- **Where it lives:** `Bottles` (Bottle_1 … Bottle_5, each with Rigidbody + CapsuleCollider) and `CauldronShockwave`, next to the cauldron in `A2-Environment`. The bottles are kinematic until the shockwave hits them (`AddExplosionForce`).
- **Linked to an interaction?** Yes: the cauldron (`CauldronBrew` → `On Brewed` event → `CauldronShockwave.Trigger`).
- **How to see it:** press Play, listen to the crow, open the Grimoire, gather the glowing feather in the forest and throw it into the cauldron with **F**.

### Sequenced animation (at least two chained steps)
- **What it is:** the crow arrives flying and lands on the lamppost; only when it has landed does its introduction start.
- **Steps, in order:** 1. `1_FlyIn` — the crow flies in from far away to just above the lamppost. 2. `2_Land` — it drops onto the lamppost with a small bounce. 3. `3_Perched` — it stays still, and `CrowGuide` starts speaking.
- **Built with:** Animator state machine (`CrowArrival`, three clips keyframed in the Animation window, chained with exit-time transitions). The wing flapping during the flight comes from the crow model's own clip (`CrowWings` Animator, switched off by a `Land` trigger when the crow lands).
- **Linked to an interaction?** No, it plays by itself at the start, and it opens the ritual (the crow guide starts when the `3_Perched` state is reached).
- **How to see it:** press Play: the view follows the crow while it flies in and lands.

### Soundscape
- **Audio Mixer asset:** `Assets/Audio/RitualMixer.mixer`
- **Groups:** SFX, Music, Ambience (under Master)
- **Ambience:** `Ambient_Forest`, a 2D night-forest loop (wind and leaves) that plays everywhere
- **Object sound effects (beyond interactions):** `SFX_River` (3D water loop near the bridge), `SFX_Fire` (3D fire crackle under the cauldron), `Owls` (owl hoots from random points around the clearing every 10–25 s), the bottles clinking when they hit the ground; `Music` plays a soft loop on the Music group
- **Snapshots (optional):** none

### Notes for the reviewer
- Controls: WASD + mouse, **F** or left click to interact. The ritual order is Crow → Grimoire → Owl feather → Cauldron.
- The bottles were created with a small editor tool (written with the help of an AI assistant); the physics itself is Unity's (Rigidbody, colliders, explosion force).
- Sound effects and music: see the External Assets section.
