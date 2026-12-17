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

## Unity

Open the repository root with Unity 6000.0.62f1. Unity Package Manager needs
Git and internet access on first import to fetch
[CrashKonijn GOAP 3.1.2](https://github.com/crashkonijn/GOAP/tree/3.1.2)
([Apache-2.0](https://github.com/crashkonijn/GOAP/blob/3.1.2/LICENSE)).

Use **Tools → Last Ember → Check fuel transfer** to build the porter configuration
and exercise both action callbacks on a temporary object. This checks the
pickup and delivery effects without running the planner or requiring a scene.
