# 坦克大战 (Tank Battle)

A classic-inspired 2.5D tank combat prototype for Windows, built with Unity 6.

## Current prototype
- Title screen with a start button and keyboard hints.
- Runtime-generated angled battlefield, player tank and destructible brick obstacles.
- Multi-wave single-player progression: enemy count increases by two per stage (up to 15).
- Three enemy classes: standard, fast scout and armored heavy tank.
- Enemy tanks have different movement, firing rates and durability.
- Supply drops occasionally appear after enemy destruction; collecting one restores armor/life and grants a temporary speed boost.
- Score, lives, armor, level, pause, victory and restart UI.
- Impact sparks and runtime-generated visuals; no external art assets are required.

## Controls
- WASD: move
- Mouse: aim turret
- Left mouse button: fire
- Esc: pause/resume
- Space: continue to the next stage after clearing a wave
- R: restart after game over

## Requirements
- Unity 6 (6000.0 or newer)
- Windows 10/11

## Open the project
Clone or download this repository, then open its root folder in Unity Hub. Unity will import assets and generate the solution files.

## Roadmap
1. Polish art, animation, audio and level layouts.
2. Add local two-player mode.
3. Add LAN/online multiplayer.
4. Configure and verify a Windows build.

> This is an early prototype. It has not yet been compiled or play-tested in the Unity Editor. Multiplayer and a distributable Windows build are not implemented yet.
