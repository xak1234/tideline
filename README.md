# TideLine

TideLine is an experimental first-person puzzle game inspired by Valve’s *Portal* (2007). It uses Unity to simulate the mechanics that made the original interesting to play. When you fall through one opening and emerge from another, how do you make the view, your movement and the object in your hands agree about where you are going?

The experiment takes place in a tidal power station. Twelve original chambers explore one idea at a time, from a first walk through a wall to a final sequence involving cargo, light, an air lift and a momentum jump.

![Looking through the blue gate at the exit on the other side of the glass in Intake](Docs/intake.jpg)

[Illustrated play guide](Docs/TideLine-12-Guide.pdf) · [Chamber layouts and Inspector wiring](Docs/Chambers.md) · [Test results](Docs/Verification/PlayMode.csv)

## Run it in Unity

1. Clone the repository with `git clone https://github.com/xak1234/tideline.git`.
2. In Unity Hub, add the **tideline** folder containing `Assets`, `Packages` and `ProjectSettings`. Open with **Unity 6.3 LTS (6000.3.19f1)** and let the packages import.
3. Choose **Tools → Offset Lab → Play route → Open 00 Intake**. Press **Play** and click the Game view or move a controller stick.
4. The orange gate is already in place. Aim at the white panel, press **LT** or left-click and walk forward. The view through the blue gate leads to the other side of the glass. Step onto the pad inside the exit cabin to reach Breakwater.

The project also includes an equipment bench. If Unity opens there, use the room menu above or walk through the green **DIRECT** door to enter Intake.

To build for Windows x64, install Windows Build Support, leave Play Mode and choose **Tools → Offset Lab → Build Windows player**. Select an empty output folder. The [build command](Assets/OffsetLab/Course/Editor/BuildCourse.cs) includes all 12 chambers and the bench. The saved editor build list contains the bench alone.

## Controls

| Action | Xbox controller | Keyboard and mouse |
| --- | --- | --- |
| Move | Left stick | Arrows or WASD |
| Look | Right stick | Mouse |
| Place blue / orange | LT / RT | Left / right click |
| Jump | A | Space |
| Pick up or drop a cube | X | E |
| Clear gates | B | C |
| Toggle a hint | Y | H |
| Restart the chamber | View | R |
| Pause or resume | Menu | Esc |
| Select a chamber | D-pad and A | Arrows and Enter |

Adjust the right stick or mouse sensitivity in the pause menu. On the equipment bench, **RB** or **L** toggles the lifts.

## What the simulation tests

- **Camera alignment.** Stand in front of a linked gate in Intake and sidestep. The [second camera](Assets/OffsetLab/Course/Play/GateView.cs) moves relative to the exit and clips the view at the receiving wall. Each gate renders one view, with no recursive views inside it.
- **Momentum.** In **04 Head pressure**, link the floor below the six-metre drop to the upper wall. Walk off the edge without jumping. [PortalPair](Assets/OffsetLab/Runtime/PortalPair.cs) rotates the falling velocity into the exit direction. A [sensor](Assets/OffsetLab/Course/Play/PassSignal.cs) checks for at least 7.9 m/s towards the far walkway.
- **Solid cargo.** Carry a cube through a gate in **06 Twin locks**. The transfer checks clearance for the player and the cube. A [pressure plate](Assets/OffsetLab/Runtime/PressurePlate.cs) needs a continuing load, so picking the cube back up changes the puzzle state.
- **Light and memory.** In **09 Switchyard**, redirect the beam and interrupt it before a dial fills. Compare that with moving the gate after a full charge. The [light path](Assets/OffsetLab/Course/Play/LightLink.cs) changes immediately, while a [charged dial](Assets/OffsetLab/Course/Play/LightCell.cs) stays on until reset. That leaves the same pair of gates available for the next task.

![An amber beam crosses the first set of gate panels in Switchyard](Docs/switchyard.jpg)

## Build your own experiment

Open the [equipment bench](Assets/OffsetLab/Generated/EquipmentBench.unity) to isolate a mechanism, or start with a [saved chamber](Assets/OffsetLab/Course/Scenes). The [scene builders](Assets/OffsetLab/Course/Editor) generate missing rooms in pairs and preserve existing scene files. The [construction notes](Docs/Chambers.md) list room dimensions, switch connections, physics layers and reset behaviour.

The project uses C#, Universal Render Pipeline 17.3.0 and Input System 1.19.0. [GameControls](Assets/OffsetLab/Bench/GameControls.cs) supplies the shared keyboard, mouse and gamepad mapping.

## Verification

In **Window → General → Test Runner → PlayMode**, run `WalkFromSpawnThroughIntakeWithoutRepositioning`. It places the first gate, walks from spawn and checks that the exit loads Breakwater.

The recorded Windows run passed **37 of 37 tests**. The input tests use virtual devices, including Windows XInput reports. A physical Xbox controller and an uninterrupted manual playthrough remain unverified. See [test scope](Docs/Verification/Run.md).

## About the project

TideLine is an independent gameplay experiment. The chamber layouts, station setting and Unity implementation were developed for this project. It uses no Valve game files and requires no installation of *Portal*. Valve has no affiliation with or endorsement of this project.
