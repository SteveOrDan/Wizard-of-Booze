# Wizard of Booze

A top-down survival game where you cast spells by drawing them. Enemies drop drinks that make you stronger, but the drunker you get, the harder it is to draw straight.

Made with Unity 6. The game is an early prototype.

## How to play

Enemies keep coming from every side. Draw a glyph with the mouse to cast a spell. Glyphs can have several strokes: the spell is cast about a third of a second after you release the button, so start the next stroke quickly.

| Input | Action |
|---|---|
| `W` `A` `S` `D` | Move |
| Hold left mouse button | Draw a glyph |
| `1` `2` `3` | Drink from that slot |

### Spells

| Spell | Glyph | Effect |
|---|---|---|
| Fireball | An X | Flies towards the spot where you drew it and hits the first enemy in its way |
| Void | A circle crossed by a diagonal line | Opens where you drew it, pulling enemies in and damaging them for 3 seconds |
| Zoltraak | A small circle with a line coming out of it | Fires a ray in the direction of the line, hitting every enemy along it |

- Strokes can be drawn in any order and in either direction.
- Neater glyphs hit harder: a sloppy one does as little as half damage, and a very sloppy one fizzles.
- Fireball and Void must be drawn roughly upright. Zoltraak can be drawn at any angle, and that is how you aim it.

### Drinks

Enemies sometimes drop a drink. You can carry three, and each effect lasts 10 seconds.

| Drink | Effect | Drunkenness |
|---|---|---|
| Beer | Regenerates 3 health per second, stacks twice | +35% |
| Wine | +50% movement speed | +20% |
| Cocktail | +20% critical chance | +50% |

Drunkenness slowly wears off if you stop drinking. Until then:

- **From 40%**, the cursor wobbles, and so do your glyphs.
- **From 80%**, your movement controls are inverted for a few seconds at a time.

### Enemies

- **Chaser**: runs at you and hits you up close.
- **Shooter**: keeps its distance and fires projectiles.

## Running the project

1. Clone the repository.
2. Open it with Unity **6000.3.31f1** from Unity Hub.
3. Open `Assets/Scenes/SampleScene.unity` and press Play.

It uses the Universal Render Pipeline, the Input System and Cinemachine. Unity installs them when you first open the project.

### Building for itch.io

1. Install the Web Build Support module for your Unity version.
2. In **File → Build Profiles**, select the **Itch.io** profile and build. It uses the template in `Assets/WebGLTemplates/Itch`, which fills the whole frame.
3. Zip the contents of the build folder, with `index.html` at the top level.
4. On itch.io, choose **Embed in page**, set a 16:9 viewport such as 1280×720 and tick **Fullscreen button**.

## How glyph recognition works

The code is in `Assets/Scripts/GlyphRecognition`.

1. Each stroke is resampled to 32 evenly spaced points. The glyph is then centred and scaled, so its size and position don't matter.
2. The drawing is compared with every equipped spell that has the same number of strokes.
3. For each spell, the recognizer finds the pairing of strokes, drawing directions and rotation that gives the smallest distance. Closed strokes, such as circles, can start from any point.
4. The closest spell wins, and its distance sets how accurate the cast is.

Glyph templates are XML files in `Assets/Resources/GestureSet/Spells`.

### Adding a spell

1. Create a class that extends `SpellScrObj` in `Assets/Scripts/Spells/ScriptableObjects` and implement `Cast`.
2. In the Inspector, right-click the header of `Assets/ScriptableObjects/SpellsDB` and choose **Sync spells** to create its asset.
3. Add a glyph template to `Assets/Resources/GestureSet/Spells`. `SpellTestUI` can save one from a drawing, but it writes to Unity's persistent data folder, so copy the file over. Add `Oriented="true"` to its `Gesture` element if the spell can be drawn at any angle.
4. Assign the template, icon and values on the spell's asset.
5. Add the asset to **Initial Loadout** on the player's `SpellCaster`, which holds up to four spells.

## Project status

Not in the game yet:

- Losing: nothing happens when health reaches zero or drunkenness reaches 100%.
- Two more spells, Leech and Swirl, which only have glyph templates so far.

## License

The project is released under the [MIT License](LICENSE).
