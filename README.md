# Echo Heist

Echo Heist is a 2D top-down stealth game developed in Unity for ITCS-5236: AI in Gaming.

The player must infiltrate a secure facility, steal a protected artifact, and escape while avoiding AI-controlled security guards.

The game contains three progressively more difficult levels, with additional guards and more coordinated AI behavior introduced as the player progresses.

## Core AI Systems

Echo Heist uses several classical game AI techniques:

- Finite State Machine with Patrol, Chase, Search, and Alert Search states
- Field-of-view and line-of-sight perception
- A* pathfinding using a custom navigation-node graph
- Last-known-position memory
- Obstacle-aware movement and wall avoidance
- Shared memory between guards
- Coordinated multi-guard searching
- Area-based search behavior after the artifact is stolen

## Level Progression

### Level 1

- One security guard
- Basic patrol and chase behavior
- Field-of-view detection
- Last-known-position search
- A* navigation
- Alert Search after artifact theft

### Level 2

- Two security guards
- Separate patrol routes
- Shared player-location information
- Coordinated searching after detection
- Increased map complexity

### Level 3

- Three security guards
- Shared guard memory
- Multi-guard area-based searching
- Increased security coverage
- More difficult escape routes

## Gameplay

1. Enter the facility
2. Avoid the guards' fields of view
3. Use walls and alternate routes to remain hidden
4. Steal the artifact
5. Escape while the guards enter a higher-alert search state
6. Progress through increasingly difficult levels

The player wins by reaching the exit after collecting the artifact.

If a guard catches the player, the mission fails and the player can retry or return to the main menu.

## Features

- Main Menu
- Instructions screen
- Credits screen
- Three playable levels
- Win and loss states
- Restart and Main Menu options
- Debug display for AI state and navigation
- Original background music and sound effects

## Project Content

All gameplay code, AI systems, navigation logic, level design, UI setup, animations, music, sound effects, and game integration were created specifically for this project.

The visual sprites were custom AI-generated specifically for Echo Heist and were not taken from an existing online asset pack.

## Technology

- Unity
- C#
- Git
- GitHub

## Status

Completed Final Project

## Course

ITCS-5236-001: AI in Gaming
