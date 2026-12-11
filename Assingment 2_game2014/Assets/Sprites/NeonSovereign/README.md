# Neon Sovereign — Free Pixel Art Sidescroller Shooter Kit (16x16) — v1.1
By SiriusForge. 312 original pixel-art sprites: a 16x16 tileset, a 32x32 animated nano-suit hero, 2 enemy types, FX, props, gold-filigree sports cars, street palms and 4 parallax layers. One 30-colour palette (black, polished gold, chrome, emerald, molten orange, red), 1px dark outlines, key light from the top-left with a red back-light rim.

## What's new in v1.1 (2026-11-05)
- **Hero rim-light pass**: red back-light rim on every hero frame, chrome speculars on the helmet, shoulders and rifle, a gold crest highlight, and red shoulder and thigh accents. Cyber trooper frames inherit the rim.
- **Sports-car props (new)**: a side-view black car with baroque gold filigree, a gold front claw and red rims, plus 2 colour variants (chrome with red rims, midnight emerald with gold rims). Each has 2 frames: tail-light pulse and headlight sparkle. 96x32. props/vehicles/
- **Street palms (new)**: a tall (76x108) and a short (60x76) palm with a red rim-lit trunk. props/palms/
- **Richer parallax**:
  - far sky: dithered gradient, emerald and deep-red nebula, a haloed gold moon and a two-depth skyline with horizon haze.
  - mid towers: gold pilasters, cornices, chevrons, neon bands, red spire beacons and dithered depth haze.
  - near street: art-deco facades with gold cornices, arched lit windows and red awnings, palm silhouettes, wet flagstones with sign, window and tail-light reflections, and more embers.
- **New layer**: bg_4_light_shafts_overlay (semi-transparent god rays). Draw it on top of the other layers.
- **New previews**: a cinematic cover, a new scene mockup, an animated parallax scene GIF (shot_6_parallax_scene.gif, 32 frames) and a cars + palms sheet (shot_7_cars_palms.png).
- Brand name unified to SiriusForge.

## Folders
- hero/ (32 frames, 32x32): idle 4, run 8, jump 3, fall 2, shoot 3, hit 2, death 6, land 2, crouch_shoot 2. Single frames are in hero/frames/<anim>/. Strips and a full sheet are in hero/spritesheets/
- enemies/gold_drone/ (18 frames, 32x32): idle 4, move 4, attack 4, death 6
- enemies/cyber_trooper/ (20 frames, 32x32): idle 4, move 6, attack 4, death 6
- fx/ (40 frames): muzzle flash 3, explosion 6 (32x32), coin 6, health 4, energy cell 4, sparks 4, impact 4, embers 6, bullets 3. Strips are in fx/*_strip.png
- tiles/ (147 tiles, 16x16):
  - steel and black-marble/gold-circuit blocks: 3x3 autotile, inner corners, single and variants
  - one-way platforms
  - walls: panel, light, window, filigree, vent, warning
  - light strips: 4-frame pulse, horizontal and vertical
  - each of the above in emerald, red and molten accents
  - common: ladder, grates, puddles, gold trims, filigree, sun ornament
  - atlases: tiles/tileset_<accent>_16x16_atlas.png
- props/ (51):
  - crates 4, barrels 3, pipes 7
  - terminals (4 frames), vent fan (4 frames)
  - street lamps (2 colours x 2 frames)
  - blast door (4-frame opening)
  - neon signs (6 x 2 flicker frames)
  - marble gold sun emblem
  - vehicles: 3 sports cars x 2 frames
  - street palms 2
- backgrounds/ (4 layers, 480x320):
  - bg_1 far skyline + moon
  - bg_2 mid art-deco towers
  - bg_3 near neon street with wet reflections
  - bg_4 light-shaft overlay

  Scroll at about 0.1 / 0.33 / 0.5 of camera speed. Lock the overlay to bg_1.
- previews/: cover, scene mockup, GIFs, sheets.

## Use
Import with Nearest / Point filtering and no mipmaps. Frames are numbered _f0, _f1, and so on. Play them at 8–12 fps. Sprites face right, so flip them horizontally for left. Draw bg_4_light_shafts_overlay with normal alpha blending, or with additive blending for a stronger glow. Works in Godot, Unity, GameMaker, Construct, Defold, LÖVE and RPG Maker MZ.

## Changelog
- v1.1 (2026-11-05): hero rim-light and accent pass, 3 gold-filigree sports cars (6 frames), 2 street palms, richer parallax, new light-shaft layer, new cover, scene mockup and parallax GIF, rebrand to SiriusForge. 303 → 312 sprites.
- v1.0 (2026-11-05): first release with 303 sprites.

All art is drawn with Python code. No generative AI was used. See LICENSE.txt: commercial use is allowed, but you may not resell the raw assets.
