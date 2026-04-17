# UnityFirstGame

A simple 2D Unity game prototype where you move around an auto-generated level, fight enemies, collect pickups, and progress through portal-based runs.

## Features

- Auto-generated 2D level on play (floor, walls, trees, enemies)
- Player movement with **WASD / Arrow keys**
- Mouse/keyboard aiming and firing
- Start screen with weapon selection (**Bow** or **Sword**)
- Enemy spawning over time
- Pickups (extra arrows, key pickup)
- Portal progression and run state persistence helpers
- Basic UI flow (start screen and game over)

## Controls

- **Move:** `W A S D` or Arrow Keys
- **Fire / Attack:** Left Mouse Click or `Space`
- **Start Menu:**
  - `1` = Bow
  - `2` = Sword
  - `Enter` = Start Game

## Project Structure

- `Assets/Scenes/` – Unity scenes (main scene: `SampleScene.unity`)
- `Assets/Scripts/` – Core gameplay scripts (player, enemies, pickups, UI, auto setup)
- `ProjectSettings/` – Unity project settings
- `Packages/` – Unity package manifest and lock file

## Getting Started

### Requirements

- Unity Editor (recommended: the version in `ProjectSettings/ProjectVersion.txt`)

### Run Locally

1. Open Unity Hub.
2. Add/open this folder: `My project`.
3. Open scene: `Assets/Scenes/SampleScene.unity`.
4. Press **Play**.

## Build Notes

- The project includes auto setup scripts (`GameAutoSetupBootstrap` / `GameAutoSetup2D`) that prepare a playable scene at runtime.
- If you change scene contents manually, these setup scripts may still spawn required objects during play.

## Uploading to GitHub

For Unity projects, commit these folders/files:

- `Assets/`
- `Packages/`
- `ProjectSettings/`

Do **not** commit generated folders like:

- `Library/`
- `Temp/`
- `Logs/`
- `UserSettings/`

If you have not already, add a Unity `.gitignore` before pushing.

## Status

This is an in-progress learning/project prototype.
