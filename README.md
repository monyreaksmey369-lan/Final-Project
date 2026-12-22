# The Forgotten Hospital: 1989

> A first-person psychological horror game built with Unity 3D — explore an abandoned asylum, collect clues, solve puzzles, and survive the monster that patrols its halls.


![Genre](https://img.shields.io/badge/Genre-Horror%20%2F%20Survival%20%2F%20Exploration-darkred)
![Engine](https://img.shields.io/badge/Engine-Unity%206-black)
![Platform](https://img.shields.io/badge/Platform-Windows%20PC-blue)
![Team](https://img.shields.io/badge/Team-Group%2008-green)

---

##  📖 Table of Contents

- About the Game
- Game Goal
- Rules (Win & Lose)
- Controls
- Unity Version & Requirements
- Setup Instructions
- Project Structure
- Team Members & Contributions
- Asset Credits
- Development Process
- Submission Links
- Future Improvements
- License

---

## 🎮 About the Game

**The Forgotten Asylum: 1989** is a single-player, first-person psychological horror game set in the year 1989. A person has mysteriously disappeared near an old, long-abandoned asylum. You play as an investigator who arrives at an abandoned park and discovers a hidden path leading to the asylum.

Inside, the building is not empty. Old patient records, photographs, notes, keys, and cassette tapes reveal the asylum's dark past — but a dangerous creature still patrols the corridors.

The game features a VHS-inspired 1980s visual style, dark environments, flickering lights, and atmospheric horror audio.

---

##  🎯 Game Goal

Explore the asylum and **discover the truth about the missing person**:

1. Explore the abandoned park and find the entrance to the asylum.
2. Investigate 5–8 connected rooms inside the asylum.
3. Collect clues — patient records, photographs, notes, keys, and cassette tapes.
4. Solve simple puzzles to unlock doors and restricted areas.
5. Avoid the monster — hide, run, or stay out of its detection range.
6. Reach the Final Room to uncover the truth and finish the story.

---

## 📜 Rules (Win & Lose)

| Condition | Description |
|---|---|
| Win | Collect the required clues, unlock the path to the Final Room, and discover the truth about the missing person. The ending screen is shown. |
| Lose | If the monster catches the player, the Game Over screen is shown. The player can restart and try again. |

---

## 🕹️ Controls

| Key | Action |
|---|---|
| W | Move forward |
| A | Move left |
| S | Move backward |
| D | Move right |
| Mouse | Look around |
| Shift | Run |
| E | Interact (pick up items, open doors) |
| F | Toggle flashlight on/off |
| Esc | Pause game |

---

## 🛠️ Unity Version & Requirements

| Component | Requirement |
|---|---|
| Unity Version | Unity 6.3 LTS (6000.3.8f1) |
| Render Pipeline | Universal Render Pipeline (URP) |
| Language | C# |
| Input | Active Input Handling: Both (Edit → Project Settings → Player) |
| Platform | Windows PC (Windows 10/11, 64-bit) |

---

## ⚙️ Setup Instructions

### 1. Clone the repository

Open a terminal and run:

    git clone https://github.com/YOUR-USERNAME/the-forgotten-asylum-1989.git

### 2. Open in Unity Hub

1. Open Unity Hub
2. Click Add → Add project from disk
3. Select the cloned project folder
4. Make sure Unity 6.3 LTS (6000.3.8f1) is selected
5. Click the project to open it

### 3. Fix pink materials (first time only)

The project uses the Karlheinz Asylum asset pack, made for Unity's Built-in pipeline. If materials appear pink:

1. Go to Window → Rendering → Render Pipeline Converter
2. Select Built-in to URP
3. Check Material Upgrade
4. Click Initialize Converters → Convert Assets

### 4. Check Input settings

1. Go to Edit → Project Settings → Player → Other Settings
2. Set Active Input Handling → Both

### 5. Open the main scene

1. In the Project window: Assets → Scenes → Main_horror
2. Double-click to open it

### 6. Press Play

The game starts in the asylum. Use the controls above to play.

---

## How to Play (Build Only)

If you only want to play the game without Unity:

1. Download the latest build (link in Submission Links below)
2. Extract the .zip file
3. Run TheForgottenAsylum1989.exe
4. Enjoy — and don't let the monster catch you.

---

## 📁 Project Structure

    Assets/
    ├── Scenes/
    │   ├── Main_horror.unity     # Main gameplay scene (asylum)
    │   └── MainMenu.unity        # Main menu scene
    ├── script/
    │   ├── PlayerMovement.cs     # WASD movement, run, gravity
    │   ├── MouseLook.cs          # First-person camera control
    │   ├── PlayerInteract.cs     # Raycast interaction system (E key)
    │   ├── Interactable.cs       # Pickup items (keys, clues)
    │   ├── Door.cs               # Locked/unlocked door logic
    │   ├── Flashlight.cs         # Flashlight toggle (F key)
    │   └── ...                   # Monster AI, UI, etc.
    ├── Abandoned_Asylum/         # Karlheinz Asylum asset pack
    │   ├── Materials/
    │   ├── Models/
    │   ├── Prefabs/
    │   └── Textures/
    ├──GhostCharacter_Free       # Ghost follow
    |   ├── Scripts/
    |   ├── Scense/
    |   ├── Prefabs/
    |   └── ...
    └── Settings/                 # URP pipeline settings

---

## 👥 Team Members & Contributions

**Group 08 — Three-member development team**

| No. | Name | Role | Main Contributions |
|---|---|---|---|
| 1 | Sorm Monyreaksmey | Leader | Project coordination, task management (Jira), documentation (GDD/proposal), weekly progress reports, communication with lecturer |
| 2 | Vun Devit | Programmer | Player controller (movement, mouse look), interaction system (key pickup, door unlock), flashlight system, monster AI (patrol/chase), UI implementation |
| 3 | Thai Chansothymon | Designer / Tester | Environment and level design (room selection, layout), lighting setup (VHS atmosphere, flickering lights), material conversion (URP), playtesting and bug reporting |

All members contributed to game design decisions, story development, and the final presentation.

---

## 🎨 Asset Credits

| Asset | Source | License |
|---|---|---|
| Karlheinz Asylum environment pack (24 rooms, 109 models, 144 materials) | [Unity Asset Store link] | [License type] |
| Ghost/monster character | GhostCharacter_Free | Free asset |
| Sound effects | [Source] | [License] |
| Background/chase music | [Source] | [License] |

All third-party assets used in this project are free or legally licensed for academic use.

---

## 📋 Development Process

This project was managed using agile practices:

- Task board (Jira): tasks organized by epics — Player Controller, Interaction & Items, Monster AI, UI & Menus, Testing & Delivery
- Workflow: To Do → In Progress → Done (Kanban)
- Weekly progress updates presented to the lecturer
- Version control: Git + GitHub (see commit history for the development timeline)

| Phase | Content | Status |
|---|---|---|
| 1 | Planning and project setup | Done |
| 2 | Environment and level design | Done |
| 3 | Player movement and camera | Done |
| 4 | Interaction and clue collection | Done |
| 5 | Monster AI development | In progress |
| 6 | Lighting, sound, and VHS effects | In progress |
| 7 | Testing and bug fixing | Planned |
| 8 | Final presentation and delivery | Planned |

---

## 🔗 Submission Links

| Deliverable | Link |
|---|---|
| GitHub Repository | https://github.com/YOUR-USERNAME/the-forgotten-asylum-1989 |
| Playable Build (.exe) | [Google Drive link] |
| Demo Video | [YouTube / Drive link] |
| Presentation Slides  | https://canva.link/hitqv52ppqs844p |
| Jira Board | https://vundevit705.atlassian.net/jira/software/projects/KAN/boards/2?filter=&groupBy=none&atlOrigin=eyJpIjoiYzQwNTg4NTAwY2EzNDFkMTg1ZjM3NTU0OTc1NDE1MDQiLCJwIjoiaiJ9 |

---

## 🚀 Future Improvements

- More asylum rooms (expand from 8 to all 24 rooms in the asset pack)
- Additional puzzles (keypad codes, item placement)
- More monster behaviours (searching, investigating sounds)
- Cassette tape audio recordings for deeper storytelling
- Flashlight battery system
- Improved VHS effects (scanlines, tape distortion)
- Additional environments and multiple endings

---

## 📄License

This project was created for academic purposes as part of the Game Development course at CADT (Cambodia Academy of Digital Technology), lectured by Dr. VA Hongly. Not for commercial use.

---

Group 08 — The Forgotten Asylum: 1989 — December 2026
