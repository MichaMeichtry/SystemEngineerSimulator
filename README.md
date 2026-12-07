# SystemEngineerSimulator

System Engineer Simulator

# System Engineer Simulator

An Android augmented reality (AR) game for the phone. A virtual server rack appears on your real floor, and you work as an IT system engineer: pick devices from a storage wall, install them at the right height, screw them in and fulfil customer orders against the clock.

Made for the module **65-51 Interactive Technologies** at HES-SO, School of Management (Sierre), with Unity 6, AR Foundation and Google ARCore.

## How to play

1. **Start.** Enter your technician name, choose a rack size (8U, 12U, 16U or 24U) and a mode: **Start orders** or **Start freestyle**.
2. **Place the rack.** Point the phone at the floor and tap a detected surface. The rack appears and faces you.
3. **Place the storage wall.** Tap the **Mode** button until it shows "Placing: Wall", then tap the floor again. The wall holds boxes with the devices.
4. **Read the order.** The panel at the top lists the devices you need and the rack unit each one belongs to, for example "Firewall FW-2 (2U) at U5".
5. **Pick a device.** Tap a box on the storage wall (or open the **Storage list** button as a fallback).
6. **Install it.** Tap the free green unit where the device should sit. A wrong height or a unit that is too small counts as a mistake.
7. **Screw it in.** Tap the 4 yellow screws until they are tight. After the 4th screw the power LED lights up.
8. **Finish the order.** When every device of the order is in place and tight, tap **Next order**. After the last order you get your time, your mistakes and a rating of 1 to 3 stars.

In freestyle mode there are no orders, no timer and no counting. You can build any rack you like.

**Other controls**

| Action                                            | How                                                           |
| ------------------------------------------------- | ------------------------------------------------------------- |
| Remove an installed device                        | Press and hold the device for about 0.6 seconds, then confirm |
| Switch between placing rack, wall or locking both | **Mode** button                                               |
| Go back to the title screen                       | **Menu** button                                               |

## Features

- AR placement of a 3D server rack on real surfaces (ARCore plane detection).
- Four rack sizes: 8U, 12U, 16U and 24U. The rack, its back plate and its unit numbers adapt to the choice.
- Six device types: two firewalls, a 24-port switch, a server, a storage array and a UPS, each with its own size and colour.
- Order mode with a pool of 18 orders. Each round draws 3 random orders that fit the chosen rack size, and some need up to 3 devices at once.
- Timer, mistake counter and star rating (3 stars, minus one for many mistakes and minus one for being slow).
- Freestyle mode for free building.
- Title screen with technician name, shown again at the end of a round.
- Numbers on every free unit, so they stay readable when you look from above.

## Requirements

- An Android phone with Android 10 or newer that supports ARCore, with "Google Play Services for AR" installed. Tested on a Samsung Galaxy Note 20 (SM-N986B) and a Google Pixel.
- A floor or table with some texture. Plain or glossy surfaces are detected poorly.
- Enough space: a 24U rack is about 1.1 m tall, so you have to step back.

iPhones are not supported (the project does not target iOS).

## Build and install

1. Install [Git LFS](https://git-lfs.com) and run `git lfs install` once, then clone the repository. Videos and some assets are stored with LFS.
2. Open the project with Unity Hub using **Unity 6000.6.9f1** (Universal 3D template, URP).
3. Open the scene `Assets/Scenes/Main.unity`.
4. In **Build Profiles**, switch to the **Android** profile.
5. Enable USB debugging on the phone, connect it and use **Build And Run**. Or build an APK and copy it to the phone.

Packages used: AR Foundation, Google ARCore XR Plug-in, Input System, TextMeshPro.

## Project structure

```
Assets/
  Scenes/Main.unity     the only scene
  Scripts/              game code (see below)
  Prefabs/              Rack, StorageWall, DeviceButton, AR plane
  Data/Devices/         device definitions (ScriptableObjects)
  Data/Orders/          order definitions (ScriptableObjects)
  Materials/            screws, units, LEDs
Docs/Videos/            one short demo video per milestone
PROGRESS.md             progress log with milestone table and evidence
```

| Script                                                                         | Job                                                                  |
| ------------------------------------------------------------------------------ | -------------------------------------------------------------------- |
| `PlaceOnPlane`                                                                 | Handles taps: placing rack and wall, picking boxes, units and screws |
| `Rack`, `RackUnit`, `InstalledDevice`, `Screw`                                 | The rack, its units, installed devices and their screws              |
| `StorageWall`, `StorageBox`                                                    | The shelf with one box per device                                    |
| `DeviceData`, `OrderData`                                                      | Devices and orders as data assets, so new ones need no code          |
| `OrderSystem`                                                                  | Rounds, orders, mistakes, timer and rating                           |
| `TitleScreen`, `ConfirmDialog`, `DeviceListUI`, `ListToggle`, `SelectedDevice` | UI and the currently selected device                                 |

The rack announces what happens (device installed, rejected, secured, removed) through events, and the order system listens. A new order is a new asset in the Inspector (menu **Server Simulator > Order**).

## Progress

The development is documented milestone by milestone in [PROGRESS.md](PROGRESS.md), with a short video for each step in [Docs/Videos](Docs/Videos).

## Team

- Meichtry Micha
- Bregy Noah

Module 65-51 Interactive Technologies, HES-SO School of Management, Sierre, 2026.

## Known limits

- The rack can drift slightly while the phone refines its tracking.
- A round with several multi-device orders can take a few minutes. The number of orders per round can be changed in the Inspector (field "Orders Per Round" on the OrderSystem).
