# TideLine 00–11 verification

Recorded on Windows on 12 December 2026 with Unity 6000.3.19f1.

| Check | Result |
| --- | --- |
| Unity Play Mode | 37 passed in 95.10 seconds. No failures, skips or inconclusive cases. The CSV gives each test and duration. |
| C# compilation and analysis | C# 9 compiled against the Unity assemblies. .NET SDK 8 analysers enabled, warnings treated as errors. Zero warnings and zero errors. |
| Input | Arrow keys, WASD, both sticks, triggers, buttons, D-pad selection, pause and controller removal passed with virtual devices. The Windows-specific test injects complete XInput reports and checks two gate placements and a cargo pickup and release. |
| Build | Windows x64 player, 12 numbered chambers plus the equipment bench. Zero build warnings or errors. All 194 installed files matched the build by SHA-256. |
| Startup | The installed Windows player initialised the Input System, PhysX and Direct3D 11 on an RTX 3080. It stayed running for a 10-second unattended startup check. |
| Editor | The updated project compiled and opened 06 Twin locks. The guide uses in-engine camera captures with the HUD hidden. |

The 23 route and input checks run alongside 14 equipment checks. The Intake walking test uses movement from spawn. Other tests position the player or cube at selected points, then check inputs, physics, switch conditions, resets, crossings and completion. The input tests call the same control mapping and gameplay methods as the player. Batch mode disables live desktop polling. No physical controller or uninterrupted manual run through all twelve chambers was tested.

For a hardware check, start Twin locks, move the left stick and pan with the right. Place blue on the central wall with LT and orange on an island with RT. Carry a cube through the pair with X and press X again to release it. Unplug the controller, then walk with the arrow keys and aim with the mouse. Press R to return both cubes and clear the links.
