# How to use WaterPhysics

Use this guide if you are connecting a creature to the water in this Unity project. Start with the cube that ships with the project. Once that works, replace the cube with your own mesh.

**The water code tells you where water pushes and how hard it pushes. Your creature code decides what moves.** Opening the test scene alone will not make the cube float.

| If you want to… | Start here |
| --- | --- |
| See the water results without writing code | [Try the test scene](#1-try-the-test-scene) |
| Set up a scene of your own | [Connect the objects](#2-connect-the-objects) |
| Read the results from C# | [Read the forces](#3-read-the-forces-from-your-script) |
| Make a single object respond to water | [Apply the forces](#5-optional-apply-the-forces-to-one-rigidbody) |
| Use a generated creature | [Prepare a creature mesh](#6-prepare-a-creature-mesh) |
| Track down missing or unexpected results | [Troubleshooting](#8-troubleshooting) |
| Change the water code | [Find the right script](#9-find-the-right-script) |

## 1. Try the test scene

1. Check out the branch containing this guide. The water work is on `feature/water-physics`.
2. In Unity Hub, open the repository folder that contains `Assets`, `Packages` and `ProjectSettings`. The project records Unity **6000.7.1f1** in [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).
3. In the Project window, open [Assets/WaterPhysics/Scenes/WaterTest.unity](Assets/WaterPhysics/Scenes/WaterTest.unity).
4. Enter Play Mode. Use the **Scene** tab so you can see the drawing tools. Turn on **Gizmos** in that tab.
5. Select **TestCube** in the Hierarchy. In its Inspector, find **Water Mesh Geometry**. Confirm that **Preview Water** points to **Water** and **Show Clipped Triangles** is checked.
6. In **Transform → Position**, set X to `5`, Y to `0` and Z to `0`. Leave rotation and scale alone. Move your pointer over the Scene view and press **F** to frame the selected cube.
7. Let the game run for a moment. In the Console, look for a message about registering TestCube in Water. Move the cube back to `(-8, 1, 0)` and look for the matching message about removing it.
8. Stop Play Mode to restore the saved scene. Make a copy of the scene before saving experiments for your own creature.

### What you should see

| Mark on the selected cube | Meaning |
| --- | --- |
| Faint white lines | Original triangles on the cube |
| Bright blue-green lines | Parts of the triangles inside the pool |
| Yellow dot | Middle of a wet triangle |
| Red ring | Point where the water push belongs |
| Purple line | Direction facing out of the surface |
| Green arrow | Direction of the water push, starting at the red ring |
| Net | All water pushes added together, listed in X, Y, Z order |

The green arrows have a maximum display length so you can still see the cube. Use the numbers in the label to compare large forces. The red ring and yellow dot can share the same spot. The back of the cube is drawn more faintly.

Try these positions on the original cube. Keep X at `5` and Z at `0`. These checks use the saved cube size, the default water settings and the project's normal gravity.

| Cube Y | What to expect | Wet pieces | Net water force in newtons |
| --- | --- | ---: | --- |
| `1` | Above the water | 0 | `(0, 0, 0)` |
| `0` | Halfway in | 14 | `(0, 4905, 0)` |
| `-2` | Completely inside | 12 | `(0, 9810, 0)` |

A triangle that crosses the surface can leave two smaller triangles underwater. This is why the half-covered cube can return more pieces than the fully covered cube. Turn **Show Clipped Triangles** off to see which original triangles are dry (green), partly wet (orange) or fully wet (blue).

**The drawing and the game use different ways to find water.** The drawing reads **Preview Water** directly. The running game needs a trigger event and a registered detector. You can see arrows even if you forgot to connect the manager. Use the Console check and the script in section 3 to confirm the game receives the results.

## 2. Connect the objects

For your first setup, use three GameObjects. A GameObject is an entry in Unity's Hierarchy. Select one and use **Add Component** in the Inspector to attach each script or built-in Unity component.

### Water

1. Create a cube named **Water**. Keep its rotation and its parents' rotations at zero.
2. For a copy of the test pool, set Position to `(5, -2.5, 0)` and Scale to `(20, 5, 20)`. Keep the standard cube's Box Collider centered with Size `(1, 1, 1)`.
3. Turn on **Is Trigger** on the **Box Collider**. A trigger reports when another object enters or leaves. It lets the object pass through.
4. Add **Flat Water Body** to the same object as that collider. Leave **Density** at `1000` for the test. The top of the box is the water surface. The other sides mark where the water ends.
5. If the visible cube blocks your view, give it a transparent material or turn off just its **Mesh Renderer**. Keep the collider, water script and GameObject enabled.

The water trigger does not build solid walls or a floor. Add separate solid colliders where the creature should stop. A creature that passes through a pool wall or floor can receive surprising sideways or downward pushes because some of its faces are outside the water.

### Creature or TestCube

For the first test, keep these components together on **one GameObject**.

| Component | What to set |
| --- | --- |
| Mesh Filter | Assign a mesh the script can read. A standard Unity cube already has one. |
| Mesh Renderer | Keep enabled to see the cube and the preview label. |
| Box Collider | Leave **Is Trigger** off. Make it cover the mesh closely. |
| Rigidbody | For manual testing, check **Is Kinematic** and uncheck **Use Gravity**. The saved cube has Mass `500`. |
| Water Detector | Add it to the object that receives the water trigger events. |
| Water Mesh Geometry | Place it beside the detector and Mesh Filter. Set **Preview Water** to the pool for Scene view drawings. |

The collider tells Unity when to start checking the creature. The mesh supplies the actual shape used for the water results. A collider that is too small can delay entry or cause an early exit.

Use Unity's 3D components. A `BoxCollider2D` or `Rigidbody2D` will not send the events these scripts listen for. If you use custom layers, check that the water and creature layers can interact under **Project Settings → Physics**.

### WaterManager

1. Create an empty GameObject named **WaterManager**.
2. Add the **Water Manager** script.
3. Drag the creature with **Water Detector** into the manager's **Detector** field. Do this before entering Play Mode.
4. Keep the manager enabled. The manager starts listening to the assigned detector when it becomes enabled. If the field is empty at that time, the Console reports an error.

The existing manager listens to **one assigned detector**. Calling it with a different creature's detector does not register that creature. For a small test with two creatures, use a separately assigned manager for each. For many creatures, extend the manager to listen to each detector before spawning them all.

## 3. Read the forces from your script

The main call is `waterManager.CollectForces(detector, results)`. You supply the detector and a list. The manager clears that list and fills it with the current water results. It returns nothing directly.

Here is a complete example that reports changes in the number of wet pieces. It keeps the cube under manual control. The example is printed here so you can add it to a copy of the scene without changing the shared test scene.

1. Create a C# script named `CreatureWaterReader.cs` under Assets and paste in the code below. The filename and class name should match.
2. Attach it to **TestCube** or the creature that has **Water Detector**.
3. Drag the **WaterManager** GameObject into the new script's **Water Manager** field.
4. Enter Play Mode and move the creature into and out of the pool. Watch the Console.

```csharp
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(WaterDetector))]
public class CreatureWaterReader : MonoBehaviour
{
    [SerializeField] private WaterManager waterManager;
    private WaterDetector detector;
    private readonly List<TrianglePressureForce> results = new();
    private int previousCount = -1;

    private void Awake()
    {
        detector = GetComponent<WaterDetector>();
        if (waterManager == null)
        {
            Debug.LogError("Assign Water Manager on CreatureWaterReader.", this);
            enabled = false;
        }
    }

    private void FixedUpdate()
    {
        waterManager.CollectForces(detector, results);

        if (results.Count != previousCount)
        {
            Debug.Log($"Wet pieces on {name} — {results.Count}", this);
            previousCount = results.Count;
        }
    }
}
```

`Awake` runs when Unity prepares this component. It saves the detector reference so the script can use it again. `FixedUpdate` is where Unity calls your code for each physics step. The list is created once and used again each time. Only the message depends on whether the count changed. **The forces can change while the count stays the same.** Read or apply them on every physics step.

If you already have a creature controller, put the list and references there. Call the manager once from that controller and share the results with other parts of your code. You can skip adding the example reader.

## 4. Understand one result

Each entry is a `TrianglePressureForce`. It holds three fields that stay together.

| Field | What your script gets |
| --- | --- |
| `result.Piece` | The small triangle inside the water. Its corners are `A`, `B` and `C`. You can also read `Area` and `Centroid`. |
| `result.Force` | The push from the water in newtons, expressed along the scene's X, Y and Z directions. |
| `result.CenterOfPressure` | The position in the scene where this particular push should act. |

The positions are already in **world space**, meaning they use the same coordinates as the scene. Pass them directly to code that expects a world position. Calling `TransformPoint` again would move the point a second time.

The fields are read-only. Your code can read them, copy a result or create a different local value. The water code does not edit the creature mesh. The list contains a snapshot of this request. Use the current step's results before asking the manager to fill the same list again.

- Pass a real list. Passing `null` fails because the first operation is `results.Clear()`.
- An empty list is normal on land, before registration, after exit, or when no mesh surface lies in the water. Disabled or missing required components can also produce an empty list.
- A piece can have a zero force. Skip it when applying pushes. A zero force needs no application point.
- Treat the list order as temporary. An entry at index 3 can describe a different piece on the next step. The result has no permanent triangle ID or body-part ID.
- Use `results.Count` to see how many pieces were returned. For swimming or movement modes, use the trigger events when you need to know about collider overlap. These answer different questions.

## 5. Optional. Apply the forces to one Rigidbody

Skip this section if your team already controls movement in another script. Nothing in the supplied water scripts moves a Rigidbody. Decide which one script owns that job before enabling movement.

For a quick experiment, make a copy of the test scene and use the reader from section 3. Keep **Rigidbody**, **Water Detector** and the reader on the same cube. Add this field inside `CreatureWaterReader`, beside `private WaterDetector detector;`.

```csharp
private Rigidbody body;
```

Inside `Awake()`, add this line after getting the detector.

```csharp
body = GetComponent<Rigidbody>();
```

Inside `FixedUpdate()`, put this loop immediately after `CollectForces`. Keep it outside the block that prints the message.

```csharp
foreach (TrianglePressureForce result in results)
{
    if (result.Force.sqrMagnitude == 0f) continue;
    body.AddForceAtPosition(result.Force, result.CenterOfPressure, ForceMode.Force);
}
```

1. Before entering Play Mode, place the cube directly over the pool at `(5, 1, 0)`.
2. On its Rigidbody, uncheck **Is Kinematic** so Unity can move it. Check **Use Gravity**. Leave Mass at `500`.
3. Enter Play Mode. Check that the cube falls into the water and the Console reports wet pieces. The cube can keep bobbing. This version does not slow movement through water or simulate waves.
4. Stop Play Mode before making more setup changes. Restore the original settings to return to the manual test.

The loop gives Unity each push at its own position so the object can turn as well as move. Use the force as supplied with `ForceMode.Force`. Do not multiply it by the time between frames. Avoid applying another floating force or applying the total again. That would count the same push twice.

A creature moved by a `CharacterController` needs its own movement code to decide how to use these results. This example assumes one Rigidbody. For a creature with several moving body parts, decide how to identify the owner of each piece before applying any forces.

## 6. Prepare a creature mesh

**Start with a creature that changes position and rotation while its shape stays the same.** The current code reads the mesh's corners and triangle connections once when `WaterMeshGeometry.Awake()` runs. It uses the GameObject's current position, rotation and scale when you ask for results.

### Imported models

1. Select the model file in the Project window. In its import settings, enable **Read/Write** if the Console says the mesh must be readable. Apply the change.
2. Find the actual GameObject with **Mesh Filter**. Put **Water Mesh Geometry** and **Water Detector** there. The manager looks for the mesh script on the detector's own GameObject. It does not search parents or children.
3. Start with a closed outer surface. Remove duplicate internal faces from the mesh used for water. The code checks every triangle you give it. Extra faces can add extra pushes.
4. Check the preview. The purple lines should point out of the creature. A sideways or upside-down creature is supported. If only some faces point inward, inspect the order of the corners used to build those faces.

A model that has only a **Skinned Mesh Renderer** needs extra work. The current code reads a **Mesh Filter**. For an initial test, provide a simpler, separate mesh that follows the body. A shape that bends with the bones needs a way to refresh the mesh data as it changes.

### Generated models

Prepare the mesh before the water component first wakes up. One practical setup is to start with an inactive GameObject, finish building the mesh, assign it to `MeshFilter.sharedMesh`, then activate the object. Have the manager's detector field assigned before enabling the manager. Start outside the pool so the first entry is easy to see.

Changing the mesh after startup does not refresh the stored corners or triangle connections in Play Mode. The current code has no public refresh method. If the creature grows or changes shape during play, add a refresh path to `WaterMeshGeometry` before relying on the new shape. Turning the component off and on does not run `Awake` again.

A simpler mesh can speed up repeated checks. Test with a shape that follows the creature's outside closely enough for your game. Keep the visible model separate if it needs extra detail.

## 7. Follow one trip through the pool

1. When **WaterManager** becomes enabled, it starts listening for `EnteredWater` and `ExitedWater` on the assigned detector.
2. Unity tells **WaterDetector** when the creature's collider enters a trigger. The detector looks for a **WaterBody** on the exact object that owns the other collider.
3. If it finds water, the detector raises `EnteredWater`. The manager remembers which water belongs to this detector. This is what “registered” means in the Console.
4. Your controller asks for results in `FixedUpdate`. The manager empties your list first. If the detector has no registered water, it stops there.
5. For a registered creature, the manager reads each triangle in its current scene position. It skips dry triangles, keeps fully wet ones and cuts away the dry part of triangles that cross the pool boundary.
6. The manager collects a separate result for each remaining triangle. Your controller can now use the list.
7. On exit, the detector raises `ExitedWater`. The manager removes the matching water entry. The next request clears the old list and returns no pieces.

A trigger event can arrive after a physics step has run. Allow the game to advance after moving the creature. If you keep a list while your controller is disabled, request fresh results before using it again.

### Current limits to plan around

- A detector tracks one water body at a time. Overlapping pools can produce missing results when the creature leaves the first pool while still inside another.
- Start with one collider on the creature and one trigger on the water. The manager does not count separate contacts. One exit can remove a registration even while another collider is still touching.
- Disabling the manager clears registrations. If you enable it while a creature is already in water, move the creature out and back in to establish a new entry. Reassigning **Detector** while the manager is enabled does not move its existing event listeners. Disable the manager before changing the field.
- The supplied pool uses a level surface and a box aligned with the scene's X, Y and Z directions. Rotating the box can make the checked region larger than the visible pool. The current code assumes gravity points down along Y.
- The water code supplies pressure forces for still water. It has no current, swimming controls, drag, splash effects or automatic choice of which creature body part to move.

## 8. Troubleshooting

| What you see | First checks |
| --- | --- |
| “Assign a WaterDetector to WaterManager.” | Stop Play Mode. Select WaterManager, fill **Detector** with the creature's detector, and run again. |
| “Water geometry needs a readable mesh.” | Check **Mesh Filter → Mesh**, the model's Read/Write setting and when a generated mesh is assigned. |
| No drawing | Select the creature, enable Gizmos in the Scene tab, assign **Preview Water** and check **Show Clipped Triangles**. Keep the renderer enabled for the label. |
| Arrows appear but the list stays empty | Check the registration message. Verify the reader and manager point to the same detector. Check the water trigger, the Rigidbody and layer settings. |
| Registered but no pieces | Check that the mesh itself reaches the water. Make sure Water Mesh Geometry is enabled on the detector object. Check the actual pool in the entry message against Preview Water. |
| Pieces appear but every force is zero | Check **Density** on the pool and gravity in the project. Try the original cube halfway inside the pool. |
| The object stays still | The reader in section 3 only prints results. If testing section 5, check the loop, the Rigidbody's Is Kinematic setting and any frozen movement settings. |
| The object suddenly moves too fast | Check that only one controller applies the results. Look for duplicate faces, an incorrect model size or a second buoyancy script. |
| The list has fewer entries than last time | The list refreshes on each call. The number of wet pieces changes with the creature's position and rotation. |
| The object keeps receiving old forces on land | Request fresh results before each use. Verify exit messages. Check for multiple colliders, overlapping triggers or a detector that changed while the manager was running. |

## 9. Find the right script

All water scripts live in [Assets/WaterPhysics/Scenes/Scripts](Assets/WaterPhysics/Scenes/Scripts). Only the first four scripts below attach to objects in the current scene.

| File | Where to look when making changes |
| --- | --- |
| [FlatWaterBody.cs](Assets/WaterPhysics/Scenes/Scripts/FlatWaterBody.cs) | On the pool. Reads the Box Collider and decides which parts of a triangle lie inside the water. |
| [WaterDetector.cs](Assets/WaterPhysics/Scenes/Scripts/WaterDetector.cs) | On the creature. Reports water entry and exit. |
| [WaterManager.cs](Assets/WaterPhysics/Scenes/Scripts/WaterManager.cs) | On the manager object. Tracks the assigned detector and provides `CollectForces`. |
| [WaterMeshGeometry.cs](Assets/WaterPhysics/Scenes/Scripts/WaterMeshGeometry.cs) | On the creature. Reads the mesh, provides `GetWorldTriangle` and draws the selected-object preview. |
| [WaterBody.cs](Assets/WaterPhysics/Scenes/Scripts/WaterBody.cs) | Shared settings and methods for all water shapes. Attach a specific water type such as FlatWaterBody. |
| [WaterTriangle.cs](Assets/WaterPhysics/Scenes/Scripts/WaterTriangle.cs) | Decides whether a triangle is dry, partly wet or fully wet. |
| [TriangleClipper.cs](Assets/WaterPhysics/Scenes/Scripts/TriangleClipper.cs) | Cuts triangles at the water boundary and defines `SubmergedTriangle`. Its temporary `Pieces` list is reused on the next call to `Clip`. |
| [HydrostaticPressure.cs](Assets/WaterPhysics/Scenes/Scripts/HydrostaticPressure.cs) | Produces a push and the position where it belongs. The four-argument `CalculateForce` returns the complete result. |
| [TrianglePressureForce.cs](Assets/WaterPhysics/Scenes/Scripts/TrianglePressureForce.cs) | Defines the three read-only fields your creature code receives. |

### If you add a different water shape

Start with a new class that inherits from `WaterBody`. Use `FlatWaterBody` as the working example. Keep the trigger on the same GameObject as the new component.

- `GetSurfaceHeight` tells the caller where the surface is at a scene position.
- `GetSignedDepth` tells the caller how far a point is below or above the surface. A point outside the sides can still be below the surface. Use `ContainsPoint` to check whether a point is actually inside the water.
- `TryClassifyBoundary` returns true when the water shape can give a final answer for a triangle. Returning false asks the shared code to check the three corners against the surface.
- `ClipPartialTriangle` keeps the part that lies in water. Make sure it agrees with the region checked by the other methods.

Changing only the visible surface or the height method will leave the old box boundaries in use if you keep the existing box code. A curved surface or a shape with gaps may need smaller pieces and different cutting code. Test the sides, bottom and surface separately before using it with a creature.

### Before handing a creature to another teammate

- [ ] The original cube passes the three position checks in section 1.
- [ ] The creature enters, returns results and then returns an empty list on land.
- [ ] The manager's detector and the controller's detector refer to the same GameObject.
- [ ] The mesh is ready before the water script reads it.
- [ ] Only one script decides how to apply the water pushes.
- [ ] The game still receives results with Gizmos off and the creature deselected.
