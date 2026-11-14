# Lava Climb

*Game Engines (GT2), HTW Berlin – Project 1 · Unity 6000.6.9f1 (URP) · Windows*

## What the game is about and how to play
Lava Climb is a small endless 2D climbing game. You are trapped in a tower and lava is rising from below.
Jump between the left and right walls to climb as high as you can, avoid the red spikes, collect coins for
bonus points, and don't let the lava catch you. Your score is the highest point you reached plus 5 points per
coin, and your best score is saved on the device.

| Input | Action |
|---|---|
| Left mouse button | Jump to the left |
| Right mouse button | Jump to the right |
| Esc | Pause / resume |

The player sticks to walls and slowly slides down, and can jump twice before touching a wall again.
The lava starts slowly and gets faster over time, so every run eventually ends. It never stays far behind
the player, so climbing fast does not make it irrelevant.

**Features:** main menu with highscore, pause menu, score HUD, endless random level chunks, coins placed at
random free spots, rising lava with increasing speed, animated lava shader (HLSL), death effects (particle burst,
sound, camera shake, red vignette and desaturation post processing), GameManager singleton, highscore saved with
`PlayerPrefs`. All sprites (player, spikes, coins), the music and the sound effects are self-made with small
generator scripts, so the game uses no external assets.

## Main challenges and how I solved them
- **Making the game harder over time.** In the starter project the score grew every second, so a player could
  just cling to a wall and gain points without climbing. I changed the score to the highest point reached and
  added rising lava whose speed increases each second up to a maximum.
- **The lava was never visible.** The lava followed the player at a distance larger than the camera's view, so
  the player never saw the danger. I reduced the maximum distance so the lava edge is always at the bottom of
  the screen.
- **Death particles did not show.** The particle material was opaque, so it was drawn before the transparent
  sprites, which then painted over it. Moving the material to the transparent render queue (and turning off
  depth writing in the lava shader) fixed the draw order.
- **Coins in free spots.** Coins must not appear inside walls or spikes. When a chunk spawns, random
  positions are tested with `Physics2D.OverlapCircle` and only free ones are used. Because the wall check of
  the player is a raycast, it also hit the coin triggers, so triggers are now ignored there.

## What went well, what went badly
- **Went well:** all base requirements work together in one consistent idea (escape the lava), and the
  code stays small, with one script per responsibility.
- **Went badly:** I started late, so time was very short. The walls and background are still plain
  coloured shapes, and there is no progression beyond the score (no power-ups or new obstacle types).
- **I'm happy with:** the lava shader and the death feedback, which make dying feel clear and readable,
  and that every asset in the game is self-made.
