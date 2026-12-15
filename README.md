# vr-course-polito-group-27

# Ritual — VR Experience

## Project Overview.
**Ritual** is a first-person immersive VR experience in which the player takes on the role of a young apprentice witch alone in an ancient forest, brewing her first spells to complete her initiation trial.

Blending a fairytale, mysterious, and slightly eerie tone, the experience alternates between contemplative exploration and the satisfaction of crafting spells.

### Group Members
- Bazan	Stefano
- Ben hassen Ines
- Carlini	Nicolo' 
- Carolillo	Ivan
- Restuccia Giuseppe

---

## Concept & Gameplay Loop
Each spell follows a core three-step loop:
1. **Read the Grimoire:** Check the recipe page at the altar.
2. **Explore & Gather:** Search the forest for the right magical ingredients while avoiding useless or harmful ones.
3. **Brew at the Cauldron:** Return to the central altar and perform the preparation sequence (adding ingredients, crushing, and adjusting the fire).

### Evolving Forest Progression
The player always starts from the central clearing and returns to the altar. Every completed spell transforms the same environment and unlocks access to the next area:
- **Part 1 — Firefly Light Spell:** Ignites the cauldron and fills the forest with fireflies, revealing new paths.
- **Part 2 — Root Bridge Spell:** Grows roots across the stream to form a bridge.
- **Part 3 — Rain Spell:** Summons rain, causing new ingredients to sprout.
- **Final Part — Initiation Portal:** With the last page of the Grimoire torn into riddles and guided by the crow, the player gathers the final ingredients across the fully unlocked forest, completes the brew, clears the fog, and steps through the glowing portal to become a witch.

---

## Environment, Lighting & Atmosphere
- **Visual Style:** Stylized night/dusk forest wrapped in fog.
- **Star-Shaped Layout:** A central clearing (altar and cauldron) branching out into distinct micro-zones — the **stream**, the **stone ruins**, the **hollow tree** *(+ 4th zone TBD)* — bounded naturally by dense trees instead of an open world.
- **Modular Kit Optimization:** A compact set of trees, rocks, and bushes reused with scale, rotation, and color variations, plus flat silhouettes for distant trees.
- **Diegetic Guidance:** Magical ingredients emit a subtle glow and distinct sound cues so players can navigate in the dark without an intrusive UI.
- **3D Spatial Audio:** Layered ambient sounds (rustling leaves, wind, creaking wood, owls, flowing water), magical feedback (crystalline chimes, dark hisses from cauldron smoke), and an evolving soundscape (fireflies, rain).

---

## Current Milestone & Repository Structure
This milestone replaces the **A1 blockout** with real, textured modular assets configured as prefabs and lit with **baked lighting** across two dedicated scenes:

- **Environment Scene** (`Assets/Scenes/...`): Star-shaped forest layout assembled using textured modular prefabs.
- **Lighting Scene** (`Assets/Scenes/...`): Night/dusk atmosphere, fog, and baked lighting setup.
- **Prefabs** (`Assets/Prefabs/...`): Reusable modular prefabs (trees, rocks, bushes, props, and landmarks).

---

## Asset Sources & Credits

- **Cauldron: **  https://skfb.ly/oouzP 
- **bridge: ** https://skfb.ly/6CCxB
- ** Tree: **  https://skfb.ly/6WMUp 

---

## Technical Notes
- **Baked Lighting:** *(Add details on lightmap resolution, static flags, and baked lights used in the Lighting scene)*
- **Modular Variations:** *(Note how prefabs are varied by scale, rotation, and material/color tints to avoid repetition)*

## Documento A0
A0 — Pre-Production Document: Ritual
Repository: vr-course-polito-group-27

Course: Virtual Reality — Politecnico di Torino

Team Members:
- Bazan	Stefano
- Ben hassen Ines
- Carlini	Nicolo' 
- Carolillo	Ivan
- Restuccia Giuseppe


1. Objective and Synopsis
1.1 Objective
Target users: VR players by coumputer, both newcomers and experienced users, who enjoy atmospheric exploration, fairytale mystery, and tactile object manipulation without combat or time pressure.
What they get out of it: An intimate, contemplative sense of presence inside an evolving dark forest, paired with the physical satisfaction of deciphering recipes and brewing magic by hand until the environment itself responds to their actions.

1.2 Synopsis
Ritual is a first-person Virtual Reality atmospheric exploration and spell-crafting experience developed in Unity for standalone/PCVR headsets. It is designed for VR players who enjoy narrative-driven fantasy worlds, quiet exploration, and tactile, hands-on interactions without combat or time pressure.
In Ritual, the player steps into the role of a young apprentice witch left alone in an ancient, mist-covered night forest to complete her initiation trial. Starting from a lit central clearing containing a stone altar, a cauldron, and a Grimoire, the player follows a repeatable three-step loop: read a spell recipe in the Grimoire, venture along branching paths into compact surrounding micro-zones to gather magical ingredients while avoiding useless or harmful decoys, and return to the altar to brew the spell by adding ingredients, crushing them, and regulating the cauldron fire.
Because the forest is dark and fog-wrapped, navigation relies on diegetic sensory cues rather than a traditional HUD: genuine ingredients emit subtle glows and distinct 3D spatial sounds, while layered ambient audio grounds the player in the environment. Rather than loading separate levels, every completed spell physically transforms the same star-shaped forest and unlocks new areas. Brewing the Firefly Light Spell illuminates hidden trails; the Root Bridge Spell grows roots across an impassable stream; and the Rain Spell causes rare ingredients to sprout. In the final phase, guided by a crow and torn riddle pages, the player gathers the last ingredients, clears the fog, and steps through the glowing Initiation Portal to become a witch.


2. State of the Art
References:
-Waltz of the Wizard (Meta Quest, PCVR): benchmark for playful, tactile cauldron-based magic and reactive physical props in VR. Direct hand-grabbing of ingredients, dropping them into a central cauldron, and immediate multi-sensory feedback (sparks, smoke, sound) on every mixture.
-The Room VR: A Dark Matter (Meta Quest, PCVR): Excels at eerie, mysterious atmosphere and zero-HUD environmental puzzle solving.	Tone & UI Structure: Keeping the viewport completely clean of flat UI by embedding clues inside physical objects (our Grimoire and torn riddles) and using lighting contrast to guide attention.
-Shadow Point (Meta Quest, Meta Rift, PlayStation VR): Combines stylized fantasy visuals with a story-driven world that transforms as puzzles are solved.	Look & World Structure: Stylized, readable geometry that performs well on VR hardware, plus a hub-connected world whose state visually changes upon completing milestones.
-Lost Recipes (Meta Quest):	Demonstrates unhurried, cozy step-by-step preparation (crushing, heating, adding) without fail-state stress.	Crafting Flow: Tactile, forgiving preparation steps (grinding/crushing ingredients and adjusting fire heat) paced for contemplation rather than arcade speed.


3. Systems
3.1 System Vocabulary
Baseline Systems (Standard VR Foundation):

-XR Rig & Locomotion System: Manages headset tracking, hand controllers, player movement, rotation, and comfort settings.

-XR Interaction System: Handles ray/direct grab, hover states, socket attachments, and haptic pulses.

-Physics & Collision System: Enforces playable boundaries (dense tree walls, stream collider before bridge), object gravity, and cauldron drop triggers.

-Lighting & Atmosphere System: Controls baked lightmaps, night/dusk skybox, distance fog density, and selective dynamic/emissive accents.

-Spatial Audio System: Manages 3D localized sound sources, distance attenuation, ambient loops, and one-shot SFX triggers.

-Scene & Progression Manager: Coordinates initialization, stage transitions (Part 1 → Final Part), and end-of-experience completion.

Custom Systems (Project-Specific):

-Grimoire & Recipe System: Displays the active spell recipe, flips/updates pages, and presents torn riddle clues in the final stage.

-Ingredient & Sensory Cue System: Defines valid vs. decoy/harmful ingredients and drives their emissive glow and 3D spatial sound beacons.

-Cauldron Brewing System: Tracks fire heat level, crushed/prepared ingredient states, recipe validation, and success/error reactions.

-Forest Evolution System: Applies persistent world transformations (fireflies, root bridge, rain & new sprouts, fog clearing, portal activation) after each spell.

-Crow Guidance System: Controls the crow's perched/flight waypoints and audio cues during the final riddle phase.


4. Custom Systems Specification
4.1 Grimoire & Recipe System
-What it does: Acts as the diegetic quest log on the central altar, showing ingredients and preparation steps for the current spell (and torn riddle fragments in the final stage).

-Input: Player hand grab/poke on book pages; stage-advance events from the Progression Manager.

-Rules: Only the current and previously completed recipes are readable; completing a spell unlocks the next page; in the Final Part, the last page displays riddles rather than literal ingredient names.

-Output: Page-turn animation, updated page textures/text, page-flip SFX.

-Depends on: XR Interaction System, Scene & Progression Manager, Spatial Audio System.

4.2 Ingredient & Sensory Cue System
-What it does: Classifies forest collectibles as Required, Useless, or Harmful, guiding the player through darkness via subtle light and spatial audio.

-Input: Player proximity, grab/release events, crushing tool contact, and world-state events (e.g., Rain Spell spawning new flora).

-Rules: Magical ingredients emit a low-radius glow and a soft spatial hum when uncollected; decoy/harmful items have visually distinct/misleading traits or lack the harmonic cue; crushable ingredients transition from Raw to Crushed state when processed.

-Output: Emissive material intensity, 3D audio beacon playback, state mesh swap (Raw → Crushed), ingredient data payload sent to the Cauldron.

-Depends on: XR Interaction System, Spatial Audio System, Forest Evolution System.

4.3 Cauldron Brewing System
-What it does: Evaluates the ritual preparation sequence at the central altar—adding ingredients, verifying preparation state, and matching required fire intensity.

-Input: Ingredient collider entering the cauldron liquid zone; fire-control interaction (adding wood/bellows/valve gesture) setting fire state (Low, Medium, High).

-Rules: Compares dropped ingredient ID, Prepared state, and current FireLevel against the active recipe. Valid input advances the brew step; wrong, unprepared, or harmful ingredients trigger a mild error reaction (dark smoke + hiss) and reject/reset the bad input without punishing the player with a hard fail.

-Output: Liquid color/emissive change, crystalline chime (correct) or dark hiss + dark smoke burst (error), OnSpellCompleted(stageIndex) event.

-Depends on: XR Interaction System, Grimoire & Recipe System, Ingredient System, Spatial Audio System, Scene & Progression Manager.

4.4 Forest Evolution System
-What it does: Transforms the single star-shaped forest in place after each completed spell, opening previously inaccessible zones and changing atmosphere.

-Input: OnSpellCompleted(stageIndex) events from the Scene & Progression Manager.

-Rules:

Stage 1 (Firefly Light): Ignites cauldron flame permanently, activates firefly particle paths toward outer zones.

Stage 2 (Root Bridge): Plays root-growth animation/swap across the stream and enables walkable bridge collider.

Stage 3 (Rain Spell): Activates rain particles, switches ambient soundscape, spawns rain-exclusive ingredients.

Stage 4 (Initiation Portal): Reduces fog density, opens glowing portal trigger, transitions to completion state on player entry.

-Output: Mesh/VFX toggles, collider enable/disable, lighting/fog parameter interpolation, audio layer crossfades.

-Depends on: Scene & Progression Manager, Physics & Collision, Lighting & Atmosphere, Spatial Audio System, Ingredient System.

4.5 Crow Guidance System
-What it does: Guides the player across the fully unlocked forest during the Final Part to locate riddle-based ingredients.

-Input: Final stage activation; player proximity radius around the crow's current perch.

-Rules: The crow perches near a landmark, caws to attract attention, and when the player approaches within a set radius, flies along a predefined spline/waypoint path to the next clue zone, waiting until the player follows.

-Output: Waypoint flight animation, perched idle animation, spatialized caw and wingbeat sounds.

-Depends on: Scene & Progression Manager, XR Rig (player position), Spatial Audio System.


5. Agents and Virtual Humans (Optional)
-Virtual Humans: None. Ritual deliberately excludes human NPCs because the narrative centers on a solitary witch's initiation trial; keeping the player alone in the dark forest reinforces the contemplative, eerie mood and keeps character-rigging scope out of the project.

-Non-Human Agent — The Crow:

  -Purpose: Narrative companion and spatial guide during the final riddle sequence (and subtle atmospheric presence earlier).

  -Behaviour: Simple finite-state machine (Perched_Idle → Call_Player → Fly_To_Waypoint → Wait_At_Landmark). No pathfinding AI is needed—movement follows curated splines between safe   perches.

  -Modelling & Animation Implications: Requires one stylized low-poly crow mesh with three short looping/transition animations (Idle/Head-Tilt, Caw, Flap/Glide).


6. User and Interaction (Core Specification)
6.1 Point of View & Target Platform
-Point of View: First-Person VR. Seeing the clearing, holding glowing herbs, flipping Grimoire pages, and leaning over a steaming cauldron at 1:1 human scale is essential to make the player feel like the apprentice witch rather than an external observer.

-Target Platform: [Meta Quest 2/3 Standalone or PCVR via OpenXR], using standard 6DoF tracked controllers with Grip, Trigger, and Thumbsticks.

6.2 Locomotion & Controls
To maximize comfort in a dark, misty environment while preserving spatial exploration:

-Primary Movement: Teleportation (arc ray on left thumbstick forward, release to blink/fade-teleport onto valid navmesh terrain) to minimize cybersickness. Optional toggle: Smooth locomotion for experienced VR user.

-Rotation: Snap Turning (30° or 45° increments via right thumbstick left/right) to avoid rotational nausea.

-Hands & Grabbing: Grip button (left/right) for grabbing and holding physical objects (ingredients, pestle, firewood/bellows); Trigger button for secondary actions (turning Grimoire pages, activating bellows/fire adjustment).

-Menu / Comfort Toggle: Left controller Menu button opens a minimal pause/comfort panel.

6.3 Core Interaction Cards
Card 1 — Reading the Grimoire
-Interactor: Player's hands (Direct Touch / Poke or Grip).

-Mechanic: Lean in to read open pages; swipe or pinch/trigger the page corner to turn pages.

-Interactable: The Grimoire resting on the stone altar (~0.95m ergonomic height).

-Affordances & Cues: Illuminated softly by nearby altar/cauldron light; subtle corner highlight or gentle page rustle when hand hovers near the edge; clear visual icons alongside brief recipe text/riddles.

-Feedback:

  -Visual: Smooth page-flip animation; newly unlocked spells shimmer briefly.

  -Audio: Crisp parchment rustle / page turn SFX.

  -Haptic: Light, brief tap pulse on page flip.

Card 2 — Gathering Magical Ingredients (and Avoiding Decoys)
-Interactor: Left or right hand (Direct Grab via Grip; optional short-range distance grab for ground-level items to avoid uncomfortable floor bending).

-Mechanic: Approach micro-zone, distinguish true magical ingredients from useless/harmful plants, grab and carry (or place in a simple hip pouch/basket if carrying multiple).

-Interactable: Herbs, glowing mushrooms, roots, and decoy/harmful plants.

-Affordances & Cues: True magical ingredients emit a faint bioluminescent glow visible through fog and a distinct 3D spatial hum; hover outline/subtle scale pulse when within grab range. Harmful/useless items look duller or emit an uneasy crackle/discordant tone.

-Feedback:

  -Visual: Detaches cleanly from ground/bark with a small burst of glowing pollen/spores.

  -Audio: Soft pluck sound + brief harmonic chime (magical) or dull thud/dry snap (useless/harmful).

  -Haptic: Crisp grab click; slight rough buzz if touching a harmful plant.

Card 3 — Crushing / Preparing Ingredients
-Interactor: Hand holding a Pestle (or pressing ingredient inside a Mortar on the altar).

-Mechanic: Place a raw ingredient into the stone mortar socket and apply 2–3 downward/circular grinding motions with the pestle.

-Interactable: Stone Mortar (socket) + Wooden/Stone Pestle + Raw Ingredient.

-Affordances & Cues: Mortar sits immediately beside the cauldron and Grimoire; when holding a crushable ingredient near the mortar, a subtle ghost silhouette or rim glow signals snap placement; pestle handle is angled toward the player.

-Feedback:

  -Visual: Dust/sparkle particles rise on each crush; raw mesh swaps to crushed powder/paste pile ready to scoop or pour.

  -Audio: Rhythmic stone-on-herb grinding crunch, ending with a soft chime when preparation is complete.

  -Haptic: Textured rumble proportional to grinding motion, finishing with a confirmation pulse.

Card 4 — Adjusting the Cauldron Fire
-Interactor: Player's hand (Direct Grab on bellows / firewood / flame-damper lever).

-Mechanic: Pump bellows (or move heat-control damper) beneath the cauldron to cycle fire intensity (Low / Medium / High) as requested by the Grimoire recipe.

-Interactable: Bellows or hearth lever positioned at the base of the cauldron stand.

-Affordances & Cues: Distinct wooden handle near the hearth; clear visual states of flame size and ember color (dim blue-orange = Low, steady orange = Medium, roaring bright gold = High) readable without numbers.

-Feedback:

 -Visual: Flame scale, ember sparks, and cauldron light intensity shift smoothly.

 -Audio: Air whoosh (bellows) and intensifying/softening fire crackle.

 -Haptic: Soft resistance/pulse on each pump or detent click on each heat level.

Card 5 — Brewing at the Cauldron
-Interactor: Hand releasing an ingredient (or tipping the mortar) over the cauldron opening.

-Mechanic: Drop prepared ingredients into the boiling liquid in the order/state described by the Grimoire while fire intensity matches.

-Interactable: Cauldron liquid trigger zone.

-Affordances & Cues: Rising steam and glowing liquid surface invite dropping items inside; cauldron rim sits at comfortable waist-to-chest height (~0.9m).

-Feedback:

  -Visual (Correct): Liquid shifts color, rising luminous sparkles; on final ingredient, a bright pulse sweeps outward into the forest (triggering fireflies, roots, rain, or portal).

  -Visual (Wrong/Harmful): Thick dark smoke puffs upward and liquid briefly churns dark purple/green.

  -Audio: Splash + rising crystalline chime (correct) or dark hiss + bubbling groan (wrong); resonant magical swell on spell completion.

  -Haptic: Gentle rising vibration on success; sharp double-thud pulse on error.

Card 6 — Traversing Transformations & Entering the Initiation Portal
-Interactor: Full player rig (Locomotion / walking or teleporting).

-Mechanic: Walk/teleport across the newly grown root bridge over the stream; at the climax, step into the open Initiation Portal.

-Interactable: Root Bridge walkable surface; Initiation Portal trigger volume.

-Affordances & Cues: Fireflies form a luminous trail; tangled glowing roots clearly span the stream gap; the final portal stands framed in cleared mist with bright warm light.

-Feedback:

  -Visual: Fog lifts dramatically; entering the portal fades smoothly to warm light and ending credits/title.

  -Audio: Wooden creak footsteps on roots; rich harmonic resonance swelling as the player enters the portal.

  -Haptic: Gentle continuous hum on both controllers as the player crosses the portal threshold.


7. UI
Our design rule is zero flat HUD during gameplay. Everything related to recipes, progress, and navigation lives in the 3D world. Below are the only UI elements planned, categorized across the four VR UI types:

UI                                           Piece	         VR UI Kind	                                                       Purpose and Why the World Cannot Carry It Instead
Grimoire Pages (Recipes & Riddles)	         Diegetic	       Displays ingredients, preparation steps, and final riddles.	     Carried by the world—physical book on the altar.
Cauldron Flame & Liquid Color / Glow   	     Diegetic	       Communicates fire level and brew progress/error.	                 Carried by the world—flame size, steam, and liquid color                                                                                                                                     replace progress bars.
Subtle Grab / Mortar Highlight   	           Spatial	       Confirms an object is within reach or snapped to the mortar.	     Small objects in a dark forest need subtle proximity                                                                                                                                         confirmation so VR hand-depth misjudgments don't cause                                                                                                                                       frustration.
Teleport Fade / Optional Comfort Vignette    Meta	           Prevents motion sickness while blink teleport, smooth turning.	   Physiological comfort cue tied directly to the player's                                                                                                                                      visual field; cannot be represented by a world object.
Start / Pause & Comfort Settings Panel	     Non-Diegetic    Start/Restart experience, adjust audio volume, toggle snap turn.	 Meta-application settings (hardware comfort, restarting a                                                                                                                                    broken state, exiting) belong outside the fiction and must                                                                                                                                   remain accessible anytime via the Menu button.


8. Audio Glossary
Audio in Ritual is designed not only to build a mysterious, fairytale-eerie atmosphere, but also to act as a primary diegetic navigation and feedback system in a dark, mist-covered forest. Almost every sound source is spatialized in 3D so the player can orient themselves naturally by ear without relying on visual UI elements.

The base soundscape rests on a non-spatial (2D) ambient bed of soft forest wind and rustling leaves, enriched by subtle 3D spatial gusts moving through the canopy to establish quiet night presence and depth. Around this foundation, localized environmental details anchor the player in space: ancient trees produce occasional 3D creaking wood sounds that add subtle tension (later echoed underfoot when walking across the root bridge), while distant owl hoots trigger periodically from the outer perimeter in 3D space to suggest a wider woodland without distracting from nearby objectives. Near the water barrier, a continuous 3D spatial flowing stream acts as a natural auditory landmark, helping the player gauge their orientation toward or away from that micro-zone even through heavy fog.

During exploration, audio guides the player's choices diegetically. Valid magical ingredients emit a gentle 3D spatial harmonic hum over a short-to-medium radius, allowing players to locate collectibles in the dark by listening closely. Conversely, useless or harmful decoy plants emit only a very short-range 3D uneasy crackle, offering a subtle auditory warning when the player's hand or body gets close.

Back in the central clearing, every crafting action produces grounded 3D spatial feedback directly at the altar. Flipping through the Grimoire triggers a crisp 3D parchment page-turn sound, while grinding herbs inside the stone mortar produces a rhythmic 3D stone-on-herb crunch that confirms preparation progress. Beneath the cauldron, a steady 3D fire crackle anchors the hub audibly from a distance and shifts dynamically—accompanied by a 3D bellows air whoosh—whenever the player adjusts heat intensity. Dropping items into the cauldron produces a localized 3D liquid splash and simmer, immediately followed by either a bright 3D crystalline chime to reward a valid step or a sharp 3D dark smoke hiss to signal a wrong, raw, or harmful ingredient without breaking immersion.

Finally, the soundscape evolves across the four stages of the ritual to mirror the changing forest. Completing the Firefly Light Spell adds a soft 3D spatial shimmer along the newly illuminated firefly trails. Brewing the Root Bridge Spell triggers a heavy 3D wooden growth rumble from the direction of the stream, drawing the player's gaze toward the newly formed crossing. The Rain Spell introduces a 2D ambient rain bed layered with 3D drips hitting the canopy and water, signaling both the shift in mood and the sprouting of rare flora. In the final stage, 3D spatialized crow caws and wingbeats attached directly to the bird guide the player from landmark to landmark. At the climax, the Initiation Portal emits a deep 3D spatial resonance that swells seamlessly into a 2D harmonic wash as the player steps through, delivering the emotional payoff of the initiation.


9. User Journey
The experience begins as the player puts on the headset and finds themselves standing alone in the dim, fog-wrapped central clearing of an ancient night forest. Surrounded by the quiet rustle of wind, creaking wood, and distant owls, their attention is drawn immediately to a soft warm glow resting on the stone altar ahead. Stepping forward, the player inspects the open Grimoire on the altar and turns to the first recipe page, learning the ingredients and steps needed to brew the Firefly Light Spell while the unlit cauldron waits beside them.

Leaving the safety of the clearing, the player ventures along the first accessible edge of the woods. Guided through the darkness by faint bioluminescent glows and gentle 3D harmonic hums, they search for the required magical ingredients while learning to recognize and avoid duller, crackling decoys. Once they have gathered what they need, they carry the items back toward the warm sightline of the central clearing. At the altar, they prepare the components—crushing them in the stone mortar when required—adjust the hearth fire beneath the cauldron, and drop each ingredient into the simmering liquid. If a wrong or unprepared item is added, the cauldron responds with dark smoke and a low hiss, prompting the player to adjust; when the sequence is right, crystalline chimes build to a bright magical pulse. The cauldron ignites with steady warmth, and swarms of glowing fireflies burst outward into the woods, illuminating previously hidden trails.

Returning to the Grimoire, the player flips to the newly unlocked second recipe for the Root Bridge Spell. Following the firefly-lit paths toward landmarks such as the weathered Stone Ruins, they gather the next set of ingredients and return to the altar to brew. Upon completing the ritual, a deep wooden rumble echoes from the direction of the Stream: massive living roots grow and intertwine across the water, physically forming a walkable bridge where an impassable barrier stood moments before.

With the bridge open, the player reads the third recipe, crosses the creaking roots over the flowing stream, and explores the newly accessible areas—including the Hollow Tree. After collecting the needed components and brewing the Rain Spell back at the cauldron, the sky darkens slightly and rain begins to fall across the entire forest. The soundscape shifts into steady rainfall, and the moisture causes rare, previously absent ingredients to sprout across the micro-zones.

In the final stage, the player opens the last page of the Grimoire only to find it torn into cryptic riddles rather than straightforward instructions. Stepping back into the fully unlocked, rain-swept forest, they hear the spatial caw of the Crow perched near a nearby landmark. As the player deciphers each riddle and moves toward the bird, the crow takes flight along short trails, guiding them across the transformed zones to track down the final ingredients. Returning to the central clearing one last time, the player completes the final brew at the cauldron. As the ritual finishes, the heavy forest fog lifts completely and a radiant Initiation Portal opens before them, humming with harmonic resonance. Stepping forward across the glowing threshold, the player completes her trial and becomes a witch, fading cleanly into the closing sequence.


10. Space
Rather than attempting an open world, the environment of Ritual is organized around a compact, star-shaped layout centered on a single clearing. This central clearing acts as both the player's starting point and permanent home base, housing the stone altar, the cauldron, and the Grimoire. From here, short branching paths radiate outward toward distinct, intimate micro-zones—including the stream, the stone ruins, the hollow tree. Instead of relying on invisible barriers, the playable space is enclosed naturally by dense walls of modular trees and bushes, backed by flat distant tree silhouettes that suggest a much deeper, ancient forest while keeping rendering costs low. To validate this layout before bringing in final textured assets, we built an initial graybox block model of the forest in Unity during A1, blocking out the central clearing, the branching trails, the stream barrier, and the primary landmark silhouettes.  Walking through the block model in VR directly shaped our spatial decisions across scale, proportions, sightlines, and player flow (verify and adjust the measurements below against your actual A1 headset test). In terms of scale and proportions, testing at eye level showed that the stone altar and cauldron rim need to sit at a comfortable standing reach (~0.9–1.0 m) so the player can read the Grimoire, crush herbs in the mortar, and drop ingredients into the cauldron without hunching or straining. At the opposite end of the scale, the perimeter trees require substantial vertical height (~8–12 m+) and overlapping trunk density to create a convincing sense of enclosure and prevent the player from spotting the map edges through the mist.Testing sightlines revealed how easily a dark, fog-wrapped forest can become disorienting if every path looks identical. Keeping the central clearing slightly open and anchored by the warm glow of the altar ensures that the player can always catch a reassuring landmark when turning back from any outer micro-zone, while distinct landmark silhouettes—such as the broken arches of the stone ruins and the towering hollow tree—give each spoke an immediately readable identity through the fog. Finally, evaluating flow confirmed that keeping each branching path relatively short (~15–25 m per spoke) with gentle curves strikes the right balance for VR comfort: every micro-zone feels secluded and atmospheric as it emerges from the mist, yet return trips to the cauldron remain brisk enough to avoid locomotion fatigue as the player cycles repeatedly through the spell-brewing loop.




11. 3D Assets
To keep VR frame rates stable and production manageable, the environment relies on a compact modular kit turned into reusable Unity prefabs, varied via scale, rotation, and material/color tints:

-Modular Environment Kit: 3–4 stylized tree variants (used to build dense perimeter walls), flat distant tree silhouettes (background depth at minimal poly cost), 3–4 rock/boulder variants, low bushes/ferns, modular ground/path terrain tiles.

-Hero Altar Props: Stone Altar, Iron Cauldron (with liquid mesh), Grimoire (with turnable page setup), Stone Mortar & Pestle, Bellows / Hearth Fire prop.

-Micro-Zone Landmarks: Weathered Stone Ruins pieces (arches, broken pillars), Hollow Tree landmark, Stream bed & water plane, Root Bridge (grown state), Initiation Portal frame.

-Collectibles & Narrative Assets: 4–6 distinct magical ingredients (glowing mushrooms, luminous herbs, rain-sprouted flowers, etc.), 2–3 decoy/harmful plants, Stylized Crow (rigged/animated).

-VFX & Materials: Stylized bark/stone/ground textures, night/dusk skybox, firefly particles, fog volumes, cauldron smoke/sparkles, rain particles, portal shader.


12. Priorities
To ensure a playable, atmospheric experience from early development onward, production priorities are organized into three tiers governed by clear technical dependencies. At the Core tier sit the foundational elements required for the application to function end-to-end: first, establishing the Unity XR rig with comfortable teleportation, snap turning, and direct hand-grabbing, alongside building the star-shaped forest environment out of textured modular prefabs and baked lighting—which directly depends on validating spatial proportions in the A1 blockout. Layered onto this physical foundation are the diegetic Grimoire recipe display, the ingredient pickup mechanic supported by subtle bioluminescent glows and 3D spatial audio beacons, and the core cauldron validation logic that rewards correct mixtures with crystalline chimes or rejects mistakes with dark smoke and hisses. Completing the core loop are the first and final narrative transformations—the Firefly Light Spell that illuminates the woods and the Initiation Portal finale that clears the fog—both of which depend on the cauldron validation system triggering runtime lighting and particle changes.
Once the core loop is stable, development moves to the Important tier, which deepens tactile immersion and delivers the full multi-stage progression. This tier introduces physical ingredient preparation using the stone mortar and pestle as well as hearth fire intensity regulation, both of which extend the baseline grab interactions and feed additional state checks into the cauldron brewing system. On the environmental side, this tier implements the intermediate world transformations—specifically the Root Bridge Spell that enables a walkable collider across the stream and the Rain Spell that alters the atmosphere and spawns new ingredients—which depend on the forest evolution manager cleanly toggling scene geometry, physics, and collectible spawners. Alongside these mechanics, the full layered 3D spatial soundscape (combining wind, creaking wood, owls, flowing water, fireflies, and rain) is integrated once the spatial audio architecture and stage triggers are in place.
The Nice-to-Have tier encompasses polish and convenience features that enrich the experience without blocking core completion. These include the animated crow agent flying between landmarks to guide the player through the torn Grimoire riddles in the final stage (which depends on having the final stage unlocked and a rigged crow asset ready), a hip-mounted pouch or basket socket allowing players to carry multiple ingredients at once during longer trips, and optional quality-of-life additions such as a smooth locomotion toggle and fine-tuned controller haptic curves.
To protect scope and maintain stable VR frame rates, several features are explicitly placed on our Out-for-Now list. We are excluding an open-world or procedurally generated forest in favor of our compact, naturally bounded hub; we are omitting human NPCs, dialogue trees, and voice acting to preserve the solitary mood; and we are leaving out combat systems, enemies, health bars, or punitive game-over states. Technically, full real-time dynamic global illumination is excluded in favor of baked lighting, and both controllerless hand-tracking and multiplayer support fall outside the scope of this project.
Finally, if time or technical constraints require cutting scope before the final review, the project preserves a self-contained Minimal Viable Slice. This slice retains the central clearing and two distinct micro-zones (such as the stone ruins and the stream), supporting the complete diegetic gameplay loop—reading the Grimoire, locating glowing and sounding ingredients in the dark, and brewing at the cauldron—for the opening Firefly Light Spell leading directly into the Initiation Portal finale. Even without intermediate stages like the rain transformation or the crow guide, this slice guarantees a cohesive, atmospheric, and polished start-to-finish VR ritual.   


14. Open Questions
