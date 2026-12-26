# Last Ember · 余烬计划

Six survivors are stranded at a polar rail depot. A whiteout hits in 18 minutes.
Do you send the train as soon as it can run, or wait for the last scavenger?

This is an early Unity prototype. The evacuation rules run independently of the
editor. There is no playable scene yet.

## Departure rules

- Repair the engine and radio, load fuel and board at least one survivor.
- The clock stops while paused. At zero, the storm closes the line.
- Departure locks the passenger count, even if the simulation keeps ticking.

## Fuel handling

The depot and the train share a loading station. Picking up a can reserves a
slot in the tank, so two porters cannot claim the last slot. Cancelling the
delivery returns the can to stock. Only delivered cans count toward departure.

## Running the checks

With the .NET 8 SDK installed, run `./scripts/check.sh` from the repository root.
The checks cover competing carriers, missing repairs, an empty train, last-second departures and
the final outcome after a time step crosses the deadline.

## Seeded resources

The snowfield creates 12 visual wood and coal sites from a 32-bit integer seed.
The same seed always produces the same positions and types, independently of
Unity's random state. Set the Seed field on the SnowfieldView component before
entering Play mode; the default is 12345. The offline preview shows that default
layout. Resource sites are visual markers and do not yet support collection.

## Unity

Open the repository root with Unity 6000.0.62f1. Unity Package Manager needs
Git and internet access on first import to fetch
[CrashKonijn GOAP 3.1.2](https://github.com/crashkonijn/GOAP/tree/3.1.2)
([Apache-2.0](https://github.com/crashkonijn/GOAP/blob/3.1.2/LICENSE)).

Use **Tools → Last Ember → Check fuel transfer** to build the porter configuration
and exercise both action callbacks on a temporary object. This checks the
pickup and delivery effects without running the planner or requiring a scene.

## Snowfield and camera

For an offline visual preview, open `Preview/index.html` in a browser. Drag to
pan, scroll to zoom, use WASD or arrow keys to move, and use Reset view to
return to the starting view. The preview uses the same map coordinates and
colors as the Unity snowfield.

In Unity, choose **Tools → Last Ember → Open snowfield**, then enter Play mode.
Drag with the left mouse button or use WASD / arrow keys to pan; scroll to zoom.
The view is bounded by the map and centers on an axis when the viewport is
larger than the map. Save the generated scene if you want to keep it. The camera
uses Unity's legacy Input Manager (enable it or Both in Active Input Handling).
The snowfield is a visual prototype and is not yet connected to the simulation.
Unity import, rendering, and input have not been verified in an editor.

## Survivor movement

In the snowfield Play mode, right-click a clear location to send the survivor
around buildings, the train, trees and resource markers. A blocked or unreachable
destination stops the current route. The survivor swings its arms and legs while
walking and returns to an idle pose when stopped. Movement is a visual prototype;
it is not yet connected to the fuel simulation. Unity import, rendering, animation
and input have not been verified because the Unity editor is unavailable.
