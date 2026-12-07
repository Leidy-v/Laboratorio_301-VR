# Laboratorio 301 - VR Interactive Experience

An interactive experience set in a laboratory that has lost its energy supply. The player's mission is to explore the environment, find three energy gems scattered throughout the laboratory, and place them into the central core before the countdown timer reaches zero.

The game combines object interaction, immersive navigation, visual effects, dynamic lighting, and sound to create an interactive VR experience.

## Gameplay Overview

The main objective is to restore the laboratory's energy by collecting all three gems and placing them into the central core.

**Main Features:**

- VR Interaction: Grab and interact with objects using VR controllers.
- Energy Gem Collection: Find and collect three gems distributed throughout the laboratory.
- Magnetic Core Interaction: Gems are automatically attracted to the central core when brought close enough.
- Countdown Timer: Complete the objective before time runs out.
- Gem Counter: Keep track of the collected energy gems.
- Game Menu: Access the main menu, instructions, and gameplay options.
- Pause and Restart: Pause the game or restart the current session.
- Win and Lose States: Different screens are displayed depending on the player's performance.
- Visual and Audio Effects: Particle effects, emergency lights, screen flickering, background music, and sound feedback.

## Technologies Used
- **Unity 6.3 LTS** (Universal Render Pipeline - URP)
- **XR Interaction Toolkit** (XR Grab Interactable, Teleportation Area, World Space UI)
- **OpenXR** & **Meta Quest Support** (Single Pass Instanced / Multi-view rendering)
- **C#** (custom gameplay, UI flow, lighting, screen flicker, and audio scripts with XML comments)
- **Blender** (3D modeling and creation of some textures used in the environment)

## How to Build and Install the APK

**Requeriments**
- Unity 6.3 LTS.
- Android Build Support configured in Unity Hub.
- XR Interaction Toolkit.
- OpenXR configured for Android and Meta Quest.
- A Meta Quest headset for installation and testing.

**Build Instructions**
1. Clone or download this repository.
2. Open the project using Unity 6.3 LTS.
3. Go to File > Build Profiles and select Android as the active platform.
4. Open Edit > Project Settings > XR Plug-in Management and verify that OpenXR is enabled for Android.
5. Check the Meta Quest features and controller profiles in the OpenXR settings.
6. Open Project Validation and review the configuration to identify any pending issues.
7. Make sure the main scene, which contains both the initial menu and the laboratory environment, is included in the build configuration.
8. Configure the Android signing settings if required.
9. Select Build to generate the .apk file.

**Installing on Meta Quest**
Once the APK has been generated, it can be installed on a Meta Quest headset using one of the following tools:
- Meta Quest Developer Hub (MQDH).
- SideQuest.
- Android Debug Bridge (ADB).
Example installation command using ADB: adb install -r path/to/Laboratorio_301.apk

## Known Issues and Future Improvements
- **Known Issues:**
The following points were identified during development and testing:
- Editor Warnings: Some warnings related to XR simulation, optional eye-tracking devices, or controller haptics may appear in the Unity Editor. These warnings did not prevent the gameplay from running during the tests performed or the APK from being generated.
- **Future Improvements:**
  Some possible improvements for future versions of the project include:
    - Making more laboratory objects breakable to add variety and realism to the environment.
    - Adding new interactive features and activities to expand the gameplay experience.
    - Incorporating particle effects into the gems to make them more visually appealing, especially when the player collects or places them in the central core.
    - Improving audio transitions and visual effects to make the experience more immersive.
    - Optimizing materials, lighting, and rendering performance to maintain smooth gameplay on Meta Quest devices.

## AI Tools Used (Declaration Summary)
Artificial intelligence tools, including ChatGPT and Google Gemini, were used as support during the development of this project.They helped explore possible solutions to Unity and C# issues, particularly those related to:

- Collision settings and physics behavior in the VR environment.
- Material and particle compatibility with URP.
- The magnetic attraction and snapping behavior of the energy gems.
- The delayed victory sequence, including particle and sound effects.
- The organization of the main menu and gameplay within a single scene.
- Troubleshooting interface behavior and other gameplay-related issues.

AI suggestions were reviewed and tested directly in Unity before being included in the project. These tools were used as technical assistance throughout development, while the implementation and verification of the changes were carried out by the student.

## Links
- **Compiled APK:** (https://unadvirtualedu-my.sharepoint.com/:u:/g/personal/lkbuitragov_unadvirtual_edu_co/IQBOTlZuQGc4SbrVz_N12VVxAX4VGFprwDRme4GP7hzQvXM?e=RmEqFE)
- **itch:** (https://leidy-301.itch.io/laboratorio-301-vr)

_____________________________________________________________________________________________________________________________________

Developed by: Leidy Karina Buitrago Vanegas.
Institution: Universidad Nacional Abierta y a Distancia (UNAD).
Program: Multimedia Engineering.
Course: Virtual Reality – 213043.
