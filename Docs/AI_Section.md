# Last Flame — AI System Documentation (Wanderer AI)

**Author:** A. Sayed  
**Core Scripts:** `WandererAI.cs`, `WaypointPath.cs`, `WandererConfig.cs`, `ContactZone.cs`, `WandererFootsteps.cs`

---

## 1. Overview

In *Last Flame*, the **Wanderer** is the primary threat patrolling the darkness across all three levels. Rather than relying on fixed sight cones or arbitrary difficulty spikes, the Wanderer AI is directly coupled to the player's `FlameSystem`, reinforcing the game's **"Less Is More"** theme:

- A **brighter flame** lets the player see further, but expands the Wanderer's detection radius proportionally.
- A **dimmed or low flame** combined with crouching shrinks the player's signature, allowing stealthy passage past patrolling enemies.
- **Fuel pickups** act as both survival resource and defensive countermeasure: collecting fuel while in danger repels nearby chasing Wanderers.

---

## 2. Finite State Machine (FSM)

The Wanderer uses a three-state Finite State Machine defined by `WandererState` (`Patrolling`, `Chasing`, `Returning`), extended with temporary **Repelled** flee behavior and a **Dissolved/Respawn** recovery coroutine when its health reaches zero.

```mermaid
stateDiagram-v2
    [*] --> Patrolling : Start / EnterPatrol

    Patrolling --> Chasing : CanSeePlayer == true
    Chasing --> Returning : Lost sight or out of range >= 4s
    Chasing --> Returning : PlayerHealth.OnRepel and health > 0
    Chasing --> Dissolved : PlayerHealth.OnRepel and health <= 0
    Returning --> Chasing : CanSeePlayer == true
    Returning --> Patrolling : Reached current waypoint
    Dissolved --> Patrolling : Wait 20s and Warp to WP0
```

### State Summary

| State | Movement Speed | Target Destination | Behavior |
| --- | --- | --- | --- |
| `Patrolling` | `patrolSpeed` (`2.5` u/s) | Current `WaypointPath` point (`wpIndex`) | Walks the waypoint loop continuously and checks `CanSeePlayer(dist)`. |
| `Chasing` | `chaseSpeed` (`4.2` u/s) | Live `player.position` | Pursues the player every frame; `ContactZone` registers contact damage while in this state. |
| `Returning` | `patrolSpeed` (`2.5` u/s) | Flee point (on repel) or `wpIndex` | Walks back to patrol route; can re-engage into `Chasing` once `ignoreUntil` expires. |
| `Dissolved` (coroutine) | Disabled | Respawns at `path.Get(0)` | Disables `NavMeshAgent`, renderers, and colliders for `respawnDelay` (`20s`), then resets health and returns to `Patrolling`. |

---

## 3. Waypoint Patrol & Stuck Recovery

### `WaypointPath`
- Each Wanderer follows an assigned `WaypointPath` component holding an ordered array `Transform[] points`.
- `Get(int i)` wraps indices safely (`((i % Count) + Count) % Count`), forming a continuous patrol loop.
- `OnDrawGizmos()` renders yellow spheres (`0.25f` radius) and connecting lines in the Scene view so level designers can verify patrol routes against corridors.
- When the agent arrives within `agent.stoppingDistance + 0.1f` while `Patrolling`, `wpIndex` advances to `(wpIndex + 1) % path.Count`.

### Stuck Detection (`CheckStuck`)
- Runs at the end of `Update()` whenever the Wanderer is **not** `Chasing`, `agent.enabled` is true, and `agent.isOnNavMesh` is true.
- Monitors two conditions:
  1. `notMoving && farFromGoal`: `agent.velocity.sqrMagnitude < 0.01f` while `!agent.pathPending` and `agent.remainingDistance > agent.stoppingDistance + 0.5f`.
  2. `badPath`: `!agent.pathPending && agent.pathStatus != NavMeshPathStatus.PathComplete`.
- If either condition persists for more than `2.0s` (`stuckTimer > 2f`), the Wanderer skips to the next waypoint, updates its destination, and logs a warning so misplaced waypoints can be adjusted onto the NavMesh.

---

## 4. Perception System

Perception combines **flame-linked distance**, **stealth crouching**, and **line-of-sight occlusion**:

1. **Dynamic Notice Range (`NoticeRange`)**
   - Base detection radius equals `playerFlame.Radius`, where `FlameSystem.Radius = 0.08f * (IsDimmed ? Mathf.Min(energy, 50f) : energy)`:
     - At `100` energy (bright): `NoticeRange = 8.0` units.
     - At `50` energy or dimmed (scroll wheel down): `NoticeRange = 4.0` units.
   - If the player is crouching (`PlayerController.IsCrouching`), `NoticeRange` is multiplied by `crouchMultiplier` (`0.7f`, a **30% reduction** — e.g., `8.0` -> `5.6` units, or `4.0` -> `2.8` units).

2. **Line of Sight (`HasLineOfSight`)**
   - Casts `Physics.Linecast(from, to, obstacleMask)` from Wanderer eye level (`transform.position + Vector3.up * eyeHeight`, default `1.4f`) to player torso height (`player.position + Vector3.up * 1.0f`).
   - `obstacleMask` is configured to `Obstacle` + `Gate` so closed walls and locked gates block detection.

3. **Detection & Give-Up Rules**
   - `CanSeePlayer(dist)` returns `true` only when `Time.time >= ignoreUntil`, `dist <= NoticeRange`, and `HasLineOfSight()` is `true`.
   - During `Chasing`, `outOfRangeTimer` increments whenever `dist > NoticeRange + giveUpExtraDistance` (`+3.0` units) **or** `!HasLineOfSight()`. Once `outOfRangeTimer >= giveUpTime` (`4.0s`), the Wanderer transitions to `Returning`.

---

## 5. Pathfinding (Unity NavMesh & `NavMeshAgent`)

- **NavMesh Surface:** Baked per level on `Environment` using `Agent Type = Humanoid` (`Radius = 0.4`, `Height = 1.8`). Walls and props sit on layer `Obstacle`, while `Gate` is excluded from the static bake (`Include Layers`) and instead uses a `NavMeshObstacle` (`Carve = true`) on `Door` that disables once opened.
- **NavMeshAgent Settings:** `Speed = 2.5` (patrol) / `4.2` (chase), `Angular Speed = 360`, `Acceleration = 12`, `Stopping Distance = 0.3`, `Radius = 0.4`, `Height = 1.8`, paired with a Kinematic `Rigidbody` (`Use Gravity = false`) for reliable trigger detection.
- **Flee & Respawn Navigation:**
  - On repel, `NavMesh.SamplePosition(transform.position + away * fleeDistance, out hit, 3f, NavMesh.AllAreas)` finds a valid walkable retreat point (`fleeDistance = 10f`).
  - On respawn after dissolving, `agent.Warp(spawn)` cleanly repositions the agent onto the NavMesh at `path.Get(0)`.

---

## 6. Contact Damage, Repel & Checkpoint Integration

- **`ContactZone` (`Radius = 0.9` trigger):** Calls `PlayerHealth.RegisterContact()` in `OnTriggerStay` **only** when `ai.State == WandererState.Chasing`. A patrolling Wanderer does not passively drain health unless alerted.
- **Fuel Repel (`HandleRepel`):** Subscribes to `PlayerHealth.OnRepel`. When triggered while `Chasing` and not dissolved:
  - Reduces `health` by `repelDamage` (`30f`, meaning 4 repels dissolve a `100` HP Wanderer).
  - Fires `OnRepelled` (used by `WandererAnimation` to trigger the `Stagger` animation).
  - Sets `ignoreUntil = Time.time + 4f` so the Wanderer cannot immediately re-aggro.
  - Either flees (`EnterReturning()`) or starts `DissolveAndRespawn()` (`20s` cooldown) if `health <= 0f`.
- **Checkpoint Respawn (`ResetToPatrol`):** Called by `CheckpointManager.Respawn()` on all Wanderers in the level, setting a `3s` ignore window and returning them to patrol so the player does not get spawn-camped.

---

## 7. Data-Driven Tuning & 3D Audio Cue

- **`WandererConfig` (`ScriptableObject`):** Stores `patrolSpeed`, `chaseSpeed`, `crouchMultiplier`, `giveUpExtraDistance`, `giveUpTime`, `repelDamage`, and `respawnDelay` in per-level assets (`WandererConfig_Default`, `WandererConfig_L1`, `WandererConfig_L2`, `WandererConfig_L3`) for iteration during playtests without modifying code.
- **`WandererFootsteps` (3D Audio Telegraph):** Tracks `agent.velocity.magnitude * Time.deltaTime` and plays a random clip from `steps[]` every `strideLength` (`1.6` units) via a 3D `AudioSource` (`Spatial Blend = 1`, `Linear Rolloff`, `Min Distance = 1`, `Max Distance = 14`), giving players an audible warning of approaching Wanderers in the dark.
