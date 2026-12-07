# Balkan Hustler

Balkan Hustler is a top-down isometric action game inspired by classic GTA titles. Developed in Unity 6 as the final project of a six-month Unity game development education program at PISMO – Novska.

Explore the city, interact with NPCs, complete missions, and attract police attention by committing crimes. The project focuses on gameplay programming and city simulation, featuring police AI, a wanted system, pedestrian behavior, and an autonomous traffic simulation.

## Screenshots

<!-- Add 3–4 representative gameplay screenshots here -->

![Gameplay Screenshot](IMAGES/gameplay-1.png)

![Gameplay Screenshot](IMAGES/gameplay-2.png)

![Gameplay Screenshot](IMAGES/gameplay-3.png)

## Gameplay Video

[Watch the Gameplay Video on YouTube](YOUTUBE_VIDEO_URL)

## Features & Technical Implementation

### Police AI & Wanted System

- Centralized wanted system with crime reporting, configurable wanted duration, and automatic wanted-state clearing.
- Five-state police AI: Patrol, Move to Crime, Chase, Shooting, and Search.
- Police detection using configurable hearing radius, visual detection radius, field of view, and line-of-sight checks.
- Police investigate reported crime locations and pursue the player when detected.
- Search behavior when police lose sight of the player.
- Police combat behavior with ranged shooting.
- Randomized police reinforcements triggered by police kills.

### Autonomous Traffic Simulation

- Configurable, node-based road network system built directly into the Unity Editor.
- Road connections with configurable speed limits, turn directions, curved paths, and optional traffic-light references.
- Curved vehicle navigation using control points and Catmull–Rom spline interpolation.
- Autonomous vehicle movement with route selection, acceleration, deceleration, and rotation.
- Vehicle spawning using configurable spawn nodes and distance checks.
- Traffic-light coordination with alternating signal groups, configurable green and yellow durations, and all-red intervals.
- Intersection detection and vehicle priority handling, including left-turning vehicles yielding to vehicles going straight.
- Obstacle detection using forward raycasts.
- Pedestrian-aware crosswalk behavior, making vehicles stop while pedestrians are crossing, even when the traffic light is green.
- Functional brake lights and speed-dependent idle vibration.
- Stuck-vehicle detection and automatic despawning.

### Pedestrian AI

- Node-based pedestrian navigation using Unity NavMesh Agents.
- Configurable pedestrian routes with randomized next-node selection.
- Waiting behavior at designated nodes and crosswalks.
- Panic behavior allowing pedestrians to flee when attacked.
- Crime reporting integrated with the wanted system.
- Animation state handling for idle, walking, and running.

### Gameplay Systems

- Shooting mechanics and weapon interactions.
- NPC health, damage, death, and pickup-drop systems.
- Mission and objective systems.
- NPC dialogue interactions.
- Customized game UI using Unity's UI systems.

## Technologies & Tools

- **Engine:** Unity 6
- **Language:** C#
- **Tools:** Visual Studio, Git

## Platforms & Project Status

- **Android:** Completed build; primary target platform.
- **PC:** Unfinished development build.
- **Status:** Prototype. Core gameplay systems are implemented, but the project requires further development and polish.

## Play the Game

[Download and play the Android build on itch.io](ITCHIO_PAGE_URL)

## Contributors

- **Emil Mihalić** – Responsible for all programming, gameplay systems, and technical implementation.
- **Emily Stojanov** – Responsible for level design, map creation using existing assets, dialogue, and mission design and implementation.

## Assets & Credits

Character models, vehicle models, animations, and other visual assets were sourced from purchased or publicly available third-party assets. These assets were integrated into the project and were not created by me.

## License & Copyright

Copyright (c) 2026 Emil Mihalić and Emily Stojanov. All rights reserved.

This repository is publicly available for viewing and evaluation purposes.

The original source code is proprietary. You may not use, copy, modify, reproduce, redistribute, or use any part of the original source code in other projects without prior written permission from the respective copyright holder(s).

Third-party assets, including models, animations, textures, audio, and other resources, remain the property of their respective owners and are subject to their original licenses and terms of use.
