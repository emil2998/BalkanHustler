# Balkan Hustler

Balkan Hustler is a top-down isometric action game inspired by classic GTA titles, developed in Unity 6 as the final project of a six-month game development education program at PISMO – Novska.

Explore the city, interact with NPCs, complete missions, and attract police attention by committing crimes. The project focuses on gameplay programming and city simulation, with particular emphasis on police AI, autonomous traffic, and pedestrian behavior.

## Gameplay Video

[Watch the Gameplay Video on YouTube](https://youtu.be/6DSje-YzO4k)

## Screenshots

<table>
  <tr>
    <td align="center">
      <a href="https://github.com/user-attachments/assets/dffffb49-90a0-40af-957e-b36f0e4fa5aa">
        <img src="https://github.com/user-attachments/assets/dffffb49-90a0-40af-957e-b36f0e4fa5aa" width="400" alt="Road network">
      </a>
      <br>
      <b>Road Network</b>
    </td>
    <td align="center">
      <a href="https://github.com/user-attachments/assets/f0fa44af-3f93-4872-b080-74fc28059c66">
        <img src="https://github.com/user-attachments/assets/f0fa44af-3f93-4872-b080-74fc28059c66" width="400" alt="Mission">
      </a>
      <br>
      <b>Mission System</b>
    </td>
    <td align="center">
      <a href="https://github.com/user-attachments/assets/2f37cfaa-afbb-4b76-8e96-cc68e323e7b2">
        <img src="https://github.com/user-attachments/assets/2f37cfaa-afbb-4b76-8e96-cc68e323e7b2" width="400" alt="Wanted">
      </a>
      <br>
      <b>Wanted System</b>
    </td>
  </tr>
</table>

## Technical Features

### Police AI & Wanted System

- Developed a centralized wanted system with crime reporting, configurable wanted duration, and automatic wanted-state clearing.
- Implemented a five-state police AI: Patrol, Move to Crime, Chase, Shooting, and Search.
- Added police detection using configurable hearing radius, visual detection radius, field of view, and line-of-sight checks.
- Implemented crime investigation, player pursuit, ranged combat, and searching around the player's last known position.
- Added randomized police reinforcements triggered by police kills.

### Autonomous Traffic Simulation

- Developed a configurable, node-based road network system directly integrated into the Unity Editor.
- Implemented road connections with configurable speed limits, turn directions, curved paths, and optional traffic-light references.
- Developed curved vehicle navigation using control points and Catmull–Rom spline interpolation.
- Implemented autonomous vehicle movement, including route selection, acceleration, deceleration, and rotation.
- Developed vehicle spawning using configurable spawn nodes and distance checks.
- Implemented traffic-light coordination with alternating signal groups, configurable green and yellow durations, and all-red intervals.
- Added intersection detection and vehicle priority handling, including left-turning vehicles yielding to vehicles going straight.
- Implemented obstacle detection and pedestrian-aware crosswalk behavior, making vehicles stop while pedestrians are crossing, even when the traffic light is green.
- Added functional brake lights, speed-dependent idle vibration, and automatic despawning of stuck vehicles.

### Pedestrian AI

- Developed node-based pedestrian navigation using Unity NavMesh Agents.
- Implemented configurable pedestrian routes with randomized next-node selection and waiting behavior at designated nodes.
- Added panic behavior, allowing pedestrians to flee when attacked and report crimes to the wanted system.
- Integrated pedestrian movement with idle, walking, and running animations.

### Other Gameplay Systems

- Implemented shooting mechanics and weapon interactions.
- Developed NPC health, damage, death, and pickup-drop systems.
- Implemented mission and objective systems.
- Developed NPC dialogue interactions.
- Created and customized most of the game's UI using Unity's UI systems.

## Technologies & Tools

- **Engine:** Unity 6
- **Language:** C#
- **Tools:** Visual Studio, Git

## Platforms & Project Status

- **Android:** Completed build; primary target platform.
- **PC:** Unfinished development build.
- **Status:** Prototype. Core gameplay systems are implemented, but the project requires further development and polish.

## Download & Play

**Android Build:** [Download APK](https://github.com/emil2998/BalkanHustler/releases)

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
