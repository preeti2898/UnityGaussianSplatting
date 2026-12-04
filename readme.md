# Gaussian Splat Character Game

A small Unity game where the playable character is a 3D Gaussian splat of myself.
Created by ____ for the course project "Create a game character using yourself".

## What it is
I scanned myself with the Scaniverse app, cleaned the splat in SuperSplat, and loaded it into Unity as the player. You move with the arrow keys and collect 7 coins in 60 seconds. If you fall off the floor, you lose.

## How to run it
1. Install Unity 6000.0 or newer (I used: ____).
2. Open the folder `projects/GaussianExample-URP` as a Unity project.
3. Open the scene `GSTestScene` and press Play.
4. The character splat file is `Assets/StreamingAssets/Cropped-Character-Floor-Rem.ply`.

Windows needs DX12 or Vulkan. Mac uses Metal.

## Controls
Arrow keys: move

## Pipeline
Scaniverse (capture and scan) -> SuperSplat (remove floor, export PLY) -> Unity (game)

## My scripts
All in `projects/GaussianExample-URP/Assets`:
- `PlayerMove.cs`: arrow-key movement
- `PlayerGame.cs`: score, 60 s timer, win/lose, fall limit
- `PlayerScore.cs`: coin score
- `CameraFollow.cs`: camera follows the player
- `WalkBob` (bounce and sway on the character)

## Future work
Rigged walking animation, more levels and enemies, sound, menus, a proper environment, a desktop or WebGL build.

## Credits and license
The Gaussian splat renderer for Unity is
[aras-p/UnityGaussianSplatting](https://github.com/aras-p/UnityGaussianSplatting) (MIT license, see LICENSE.md). My game scripts and scene are built on top of it.
The scan was made with Scaniverse and edited with SuperSplat.
