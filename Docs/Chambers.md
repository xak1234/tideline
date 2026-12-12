# TideLine chamber construction

[Project overview](../README.md) · [Illustrated guide](TideLine-12-Guide.pdf)

## Scene construction

All twelve rooms use the 18 prefab types in the equipment kit. The builders under `Assets/OffsetLab/Course/Editor` save instances under `Scenes`. The dimensions below are in metres. Positive Y is up. The rear door is at the low end of Z and the green route exit is at the high end. Room extents exclude both transfer cabins.

| Scene | Inside dimensions X × Z × Y | Layout and Inspector links |
| --- | --- | --- |
| 00_Intake | 16 × 14 × 7 | Glass splits the deck at X = 0. Set Fixed Orange to the face at (4, 2, −5.77). The player starts on the left at (−4, 0.925, −3.7). The only Required signal is the right side arrival sensor. |
| 01_Breakwater | 18 × 20 × 7.5 | The gap runs from Z = −1.6 to 4.6. Put one tile on the near left wall and one on the far quay. The only Required signal is the far deck sensor. |
| 02_Cargobay | 20 × 17 × 7.8 | The main dock ends at X = −2 and the island starts at X = 4. Set the cube above (6.8, 0, 3.8). Set Relay and Required[0] to the plate at (−5.5, 0, 5). |
| 03_Undertow | 16 × 19 × 7.5 | Put ResetField at (−3.5, 0, 1) between the end tiles. Keep glass and walls solid beside it. Use the plate at (3, 0, 6.7) for Relay and Required[0]. The field clears cargo and links on contact. Rays can pass through its trigger. |
| 04_Headpressure | 16 × 19 × 13 | The start is 6 m above a tile centred at X = −4, Z = 0. Select that Face for Well. The outlet at (−7.69, 8.2, 0) points right. The pass sensor requires 7.9 m/s along +X. Land at deck height 3.2. |
| 05_Hightide | 24 × 27.5 × 14 | Set Required to the plate at (6, 6, −4.47) and the pass sensor. The plate directly opens the inner shutter. The well at X = 8, Z = 2.5 feeds the right wall outlet at (11.69, 8.2, 2.5). Require 7.9 m/s along −X. The ferry starts at (0, 3.2, 6.8) with Local Offset (0, 0, 5.1) and Speed 2.25. |
| 06_Twinlocks | 26 × 20 × 8 | The central tile faces −Z at (0, 2, 2.8). Add both cubes to Cubes. Require plates at (−2.23, 0, −2.13) and (2.23, 0, −2.13). |
| 07_Rainfall | 20 × 23 × 8.8 | Assign CargoGuide.Tile to the floor socket at X = 0, Z = −1.5. The underside at (−4, 5.75, 10) feeds the plate at (−4, 0, 10). Its direct output raises the bridge at X = 4. |
| 08_Refraction | 20 × 22 × 8.6 | Aim the lantern along +X at Z = −3.5. Require the LightCell at (9.46, 1.62, 8.55) and the far arrival sensor. The dial latches after 0.65 s of light. |
| 09_Switchyard | 24 × 25 × 10 | Dial A opens the cover on the far tile. Dial B raises the bridge at X = −4. Require both dials and the cargo plate at (−4, 0, −1.9). |
| 10_Updraft | 22 × 22 × 12 | Connect the plate at (−0.42, 0, −1.56) to the fan at (−4.5, 0, 2.34). Require the plate and the arrival sensor over the 6 m deck. |
| 11_Daybreak | 24 × 32 × 14 | The plate at (8, 3.2, −3.35) powers the lantern. The dial powers the fan at (−8, 0, −2.16). Require that plate, dial and the speed sensor after the shaft at X = −8, Z = 6.5. The last cabin opens the completion menu. |

### Inspector checklist

- The project uses Unity 6000.3.19f1 with URP 17.3.0, Input System 1.19.0 and Test Framework 1.6.0. Package versions and the pipeline assets are included. Wait for the first package import to finish. Use the new Input System or Both.
- Select the room's `00` root for `ChamberManager`, `CourseRoom` and `CourseHud`. Assign the scene's Carrier to Player, the front SlidingDoor to Exit Door and all signals in the table to Required. Leave Allow Empty off. Set Cubes to each owned LoadCube and Reset Also to the return door plus any controlled doors, bridges, covers, fans and moving decks. Required is an AND condition.
- Set CourseRoom Number to the scene index. Assign Manager, Motor and the forward Departure. Set Receiver to the PassSignal if present. Assign only the Fixed Orange, Well and Relay fields used by the room. Keep the player fall threshold at −1.65 and course cube Kill Y at −1.6. R or View resets the room through CourseRoom.Restart, which also restores the orange gate in Intake.
- Keep one Player root tagged Player with a CapsuleCollider and Rigidbody. Set its Eye child to MainCamera, keep a single AudioListener and point Carrier.Eye and Carrier.Portals at the Eye and the local PortalPair. Assign BlueGate, OrangeGate and Miss on PortalPair. Use CourseMotor with its Room assigned, BenchPilot disabled and GateView.Window Source set to View. The bench uses BenchPilot.
- The two frame colours are `#28a9ff` and `#ff7b1c`. Every usable panel has a 4 × 4 × 0.2 solid BoxCollider with a PanelFace set to PortalSurface and local +Z facing the player. A PortalFloor root at Y = −0.1 puts its top at zero. Use NonPortal for dark panels, catwalks and glass.
- Use built-in layer 0 Default for solid objects and moving bodies. Use layer 2 Ignore Raycast for plate and field triggers, door clearance sensors, pass and travel triggers, view surfaces and the projector renderers. Enable Default with Default and Default with Ignore Raycast in 3D physics. Use gravity (0, −9.81, 0) and fixed timestep 0.02. Other objects can remain Untagged.
- Set DoorEntry Start Open on and DoorExit Start Open off. Both rooms and doors have enclosed links. Put a 2.45 × 2.8 × 1.65 trigger 2.25 m inside each cabin with centre 1.37 above its floor. Assign Departure.Room, enable Returning only for the rear door, and assign the forward Departure on CourseRoom.
- Plate.Changed accepts a dynamic bool listener for a separate output. Direct Outputs takes an Actuator such as SlideDeck or SlidingDoor. In 05 only the intermediate shutter uses the plate's direct output. ChamberManager owns the final exit. Assign Ferry.Room and Ferry.Platform to the scene controller and the Shuttle's SlideDeck.
- The EquipmentBench scene remains editable in its original form. In Play Mode the scene load callback adds TideAnnex and the projector. Avoid adding duplicate instances to the saved bench. Both cabin pads there take the player into Intake.
- In the later rooms, match CourseRoom.Steps to ChamberManager.Required in the same order. Assign LightLink.Gates to the player's PortalPair. Assign Incident and Transmitted to separate line renderers using Sunbeam. Set Power only on the lantern in 11. On each LightCell set Room, Bars, Dark, Charging and Online. Use a solid sphere on the receiver and keep the beam path clear.
- GameControls reads the active keyboard, mouse and gamepad directly. No input action asset or controller driver package is required in the project. Right-stick sensitivity is separate from mouse sensitivity. The last active input selects the prompts.

### Source map

| Module | Purpose |
| --- | --- |
| Runtime / Actuator, PuzzleSignal, ContactVolume | Define activation, condition changes and overlap tracking for the equipment. |
| Runtime / ChamberManager, PressurePlate, SlidingDoor, SlideDeck | Check all conditions, move the plate cap and safe door leaves, move platforms and restore their initial state. |
| Runtime / PanelFace, PortalPair | Check each hit and gate fit, preserve a valid pair on a miss and transform the traveller and velocity through the link. |
| Runtime / Carrier, LoadCube, ResetField | Carry and drop cargo, dissolve and restore the same cube, and clear links at a field. |
| Play / Route, Departure, BenchLink | Route.Load selects a scene by path. Departure handles a forward or return crossing. BenchLink uses the two bench pads. |
| Play / CourseRoom, CourseMotor, CourseHud | Manage reset and solve events, make the chimes, control player motion and aiming, draw the objectives and provide room selection. |
| Play / PassSignal, Ferry | Latch an arrival or directional speed condition until reset. Send the ferry once the room is solved and the rider is centred for half a second. |
| Play / ProjectorRig, Optics.shader | Equip the prefab at the eye, animate the pulse and indicators, and shade the glass and blue core. |
| Play / GateView, Through.shader | Transform a camera through each paired gate, clip at the destination plane and display the moving image. Each view is limited to 1280 pixels wide. Nested gates are excluded. |
| Play / SeaRotor, TidalWater.shader, SignFace, HullType.shader | Turn the turbines, shade animated water and keep world signs bound to the active font texture. |
| Editor / TideBuilder, TideArt | Assemble the rooms, cabin links, shells, lights, materials and tile textures. |
| Editor / IntakePair, CargoPair, PressurePair | Provide the dimensions, props, hints and conditions of rooms 00–01, 02–03 and 04–05 respectively. |
| Editor / ProjectorModel, ProjectorDetail | Generate the curved panels, indicator geometry, optical surrounds and ribbed lower shell as editable assets. |
| Editor / BuildCourse, CaptureCamera | Build the thirteen scenes in order or capture the main camera to TidePreviews. |
| Tests / RouteTests, CargoTests, PressureTests | Exercise the saved route, cargo and reset behaviour, launches, ferry and completion menu. The original kit has a separate test suite. |
| Bench / GameControls, BenchPilot | Read arrows, WASD, mouse and Xbox controls, limit diagonal speed and use the shared mapping in the equipment bench. |
| Play / CargoGuide | Centre falling cargo near a paired floor tile in 07 and 11. PortalPair handles the transfer. |
| Play / LightLink, LightCell, Sunline.shader | Trace light through a linked pair, shade each segment, charge the dial while lit and latch a completed charge until reset. |
| Play / Updraft | Power the fan, animate lift rings, carry the player up and assist the step onto the deck. |
| Editor / Station, DeliveryPair, LightPair, AirPair | Assemble signs, beams, switches, cargo chutes, bridges and ventilation components in pairs 06–07, 08–09 and 10–11. |
| Tests / ControlTests, XInputTests | Inject keyboard, gamepad and Windows XInput reports. Check movement, gates, carry, aiming, menu selection and switching back to the keyboard. |
| Tests / DeliveryTests, LightTests, AirTests | Verify the new rooms, including resets, ordered signals, passage through exits and the finish condition. |

### Build and test

Use **Tools > Offset Lab > Generate missing scenes** in Edit Mode to create a missing pair or all missing scenes. The builders skip existing scene files and reuse existing art. To modify a saved scene, open it and edit the instances. Keep the scene names and paths used by Route.PathFor. Test regeneration in a separate project copy if changing the builders.

The default build list keeps the equipment bench. Use **Tools → Offset Lab → Build Windows player** to supply all thirteen scenes to the build.

For a minimal test select **WalkFromSpawnThroughIntakeWithoutRepositioning** under PlayMode in the Test Runner and run it. Expect one passing test. It places blue from the starting view, supplies forward movement and checks that the far cabin loads Breakwater. To check the same route by hand, follow the [first walk in the README](../README.md#run-it-in-unity).

For a quick input check in the Windows Editor, run **ArrowKeysShareMovementWithWasd** and **WindowsXInputTransfersCargoAndHandsOffToArrows** in PlayMode. Expect two passes. The tests move the player, place both gates, pick up and release a cube, and change input after disconnecting the virtual controller.

For the complete run on Windows, expect 37 passed and 0 failed. The XInput test is Windows-only. A physical Xbox controller was unavailable for this run. See [the results](Verification/PlayMode.csv) and [test scope](Verification/Run.md).
