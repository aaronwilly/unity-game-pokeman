# Lost Magic – Minimal Prototype

Small-scope prototype: turn-based combat + magic rune capture (Lost Magic / Johto-style). Portrait mobile.

## Requirements

- **Unity 2022.3 LTS** (or 2021.3+) with **2D** and **Android** modules.
- **TextMeshPro**: use Window → TextMeshPro → Import TMP Essential Resources when first opening the project.

## Quick start

1. Open the project in Unity.
2. **File → Build Settings**: ensure **Combat** (Assets/Scenes/Combat.unity) is in **Scenes In Build**; add it if missing.
3. **Play**: encounter starts automatically (2 allies, 1 wild). Use **Basic**, **Defend**, **Special**; when the foe is low HP, **Capture** and draw on the rune panel.

## Acceptance

- [x] Mock encounter: 2 allied creatures, 1 wild foe.
- [x] One move from each category: Basic (Strike), Defensive (Heal), Signature (Flare, SP + cooldown).
- [x] Capture: HP ≤ 35% → Capture → draw rune → success/fail feedback.

## Android build

1. **File → Build Settings** → Platform **Android** → Switch Platform.
2. **Player Settings** (or Edit → Project Settings → Player):
   - **Default orientation**: Portrait.
   - **Minimum API Level**: 22+.
   - **Other Settings** → Rendering: keep default (no Vulkan required).
3. **Build** or **Build And Run** → output APK.

## Structure

- **Combat**: `CombatEngine`, `CombatUnit`, `AbilityData` (Basic / Defensive / Signature).
- **Capture**: `CaptureSystem` (HP threshold, success chance by level/HP), `RuneDrawDetector` (drag = draw; min length/points = valid rune).
- **UI**: `CombatUI` (turn order, HP/SP bars, action buttons, capture panel); `UnitBar` (built at runtime if no prefab).
- **Bootstrap**: `GameBootstrap` runs on load, creates encounter and builds UI if none present.

Placeholder art: UI-only; swap sprites/backgrounds in your art pass.

## Reusable pieces

- **Combat framework**: `CombatEngine` + `CombatUnit` + `AbilityData` are data-driven; add units/abilities via code or scriptable objects later. Turn order is round-robin; extend with speed if needed.
- **Spell drawing**: `RuneDrawDetector` uses pointer drag path length + point count; plug in a different validator (e.g. shape match) by subscribing to `OnRuneComplete`. `CaptureSystem` is separate so you can reuse it for other capture flows.
