# Asset Change Log

Date: 2026-05-07

## Observed Changes In Assets

- `Assets/Scripts` now exists at the root of `Assets`.
- The script category folders are under `Assets/Scripts`:
  - `Core`
  - `Enemies`
  - `Gameplay`
  - `Managers`
  - `Player`
  - `Projectiles`
  - `UI`
  - `Utilities`
  - `Weapons`
- `Assets/_Project/Scripts` is no longer present.
- `Assets/_Project/Scripts.meta` still exists, but its matching folder is missing.

## Current Note

No script source files were found yet. Only folders and Unity `.meta` files are present.

## 2026-05-07 Basic Gameplay Scripts

- Added `Assets/Scripts/Environment`.
- Added `Assets/Prefabs`.
- Added `Assets/Scripts/Core/IDamageable.cs`.
- Added `Assets/Scripts/Core/Health.cs`.
- Added `Assets/Scripts/Player/PlayerController2D.cs`.
- Added `Assets/Scripts/Environment/Obstacle.cs`.

## 2026-05-08 Player Physics Fix

- Updated `Assets/Scripts/Player/PlayerController2D.cs` to freeze `Rigidbody2D` rotation in `Awake`.
- This prevents the player from tipping over while moving or colliding with ground and walls.
