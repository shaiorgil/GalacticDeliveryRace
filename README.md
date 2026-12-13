# Galactic Delivery Race

A .NET 10 console application for operators of an intergalactic delivery fleet. Operators manage **drivers**, **vehicles** and **routes**, then dispatch **trips** that run in the background, moving from checkpoint to checkpoint and logging events in real time.

---

## Features

- **Driver management**: add, update, remove and list drivers.
- **Vehicle management**: add, update, remove and list vehicles of a supported type:

  | Vehicle type | Capacity (tons) |
  |--------------|-----------------|
  | HoverTrack   | 500             |
  | RocketVan    | 200             |
  | SpaceCycle   | 50              |

- **Route management**: define routes with an origin, a destination and any number of named checkpoints in between.
- **Trip simulation**:
  - Start a trip by combining a route, a driver and a vehicle.
  - Each trip runs on its own background task and advances one stop every 7 seconds (origin → checkpoints → destination), recording a timestamped event at each stop.
  - Operators can add events to an active trip by hand: `AsteroidField`, `CosmicStorm`, `EmergencyMaintenance`, `NewZealandCrewBreak`, `Unexpected` or `ErrorOccured`.
  - Cancel an active trip, list all trips with their live progress, view a full summary of a completed trip, or delete a trip.

### Business rules

- A driver or vehicle can only be in **one active trip at a time**.
- Drivers, routes and vehicles **cannot be removed while used by an active trip**.
- IDs must be non-negative. Driver IDs and vehicle IDs are chosen by the operator; route IDs and trip IDs are assigned automatically.
- Names (drivers, routes, origins, destinations, checkpoints) may contain **letters and digits only**.
- A trip **summary is only available once the trip is no longer active** (it completed or was cancelled).
- When a trip starts, it stores **snapshots** of its route, driver and vehicle, so later edits to those records don't change trips already in progress or completed.

---

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

### Build

```powershell
dotnet build
```

### Run

```powershell
dotnet run --project GalacticDeliveryRace
```

### Test

```powershell
dotnet test
```

---

## Assumptions I made
- Invested in user experience. There is no setup, installation or config manipulation - just compile and run. 
- The menu is clear and user-input is validated - I hope you'll enjoy navigating through the different menus.
- The Data layer is in-memory, but as a data-tier that can be replaced later (I would go with SQLite and Dapper).
- Trip starts immediately upon creation, to avoid console date-time input and validation.
- Each step of the journey takes 7 seconds, and can easily be changed on line 28 of Program.cs. It's not in config to avoid breaking its structure for this play session - smoothest experience.
- Users provide Driver and Vehicle IDs. In real life they both should be unique and immutable, thus I relied on user input and didn't create a new increasing "identity id" for them.




