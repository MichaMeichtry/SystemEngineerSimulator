# System Engineer Simulator

An Android augmented reality (AR) game for the phone. A virtual server rack appears on your real floor, and you work as an IT system engineer: pick devices from a storage wall, install them at the right height, screw them in and fulfil customer orders against the clock.

Made for the module **65-51 Interactive Technologies** at HES-SO, School of Management (Sierre), with Unity 6, AR Foundation and Google ARCore.

<p align="center">
  <img src="Docs/Screenshots/README_01_title_screen.jpg" alt="Title screen" width="250">
  <img src="Docs/Screenshots/README_02_rack_with_devices.jpg" alt="Rack with two installed devices" width="250">
  <img src="Docs/Screenshots/README_03_storage_wall.jpg" alt="Storage wall with six devices" width="250">
</p>

<p align="center"><em>Title screen, rack with installed devices, storage wall.</em></p>

## Download

**Version 1.0 for Android (APK, about 37 MB):** [SystemEngineerSimulator-v1.0.apk](https://github.com/MichaMeichtry/SystemEngineerSimulator/releases/download/v1.0/SystemEngineerSimulator-v1.0.apk)

**Promo video (68 s):** [SystemEngineerSimulator_Promo.mp4](Docs/Videos/SystemEngineerSimulator_Promo.mp4). The final presentation is in [Docs/Presentation](Docs/Presentation).

All files of the release are on the [release page](https://github.com/MichaMeichtry/SystemEngineerSimulator/releases/tag/v1.0). The step-by-step installation is in [DEPLOYMENT.md](DEPLOYMENT.md). It also explains the Google Play Protect warning you will see, because the app is installed by hand and not from the Play Store.

## How to play

1. **Start.** Enter your technician name, choose a rack size (8U, 12U, 16U or 24U) and a mode: **Start orders** or **Start freestyle**.
2. **Place the rack.** Point the phone at the floor and tap a detected surface. The rack appears and faces you.
3. **Place the storage wall.** Tap the **Mode** button until it shows "Placing: Wall", then tap the floor again. The wall holds boxes with the devices.
4. **Read the order.** The panel at the top lists the devices you need and the rack unit each one belongs to, for example "Firewall FW-2 (2U) at U5".
5. **Pick a device.** Tap a box on the storage wall (or open the **Storage list** button as a fallback).
6. **Install it.** Tap the free unit where the device should sit. A wrong height or a unit that is too small counts as a mistake.
7. **Screw it in.** Tap the 4 screws until they are tight. After the 4th screw the power LED lights up.
8. **Finish the order.** When every device of the order is in place and tight, tap **Next order**. After the last order you get your time, your mistakes and a rating of 1 to 3 stars.

In freestyle mode there are no orders, no timer and no counting. You can build any rack you like.

**Other controls**

| Action                                            | How                                                           |
| ------------------------------------------------- | ------------------------------------------------------------- |
| Remove an installed device                        | Press and hold the device for about 0.6 seconds, then confirm |
| Switch between placing rack, wall or locking both | **Mode** button                                               |
| Go back to the title screen                       | **Menu** button                                               |

## Features

- AR placement of a 3D server rack on real surfaces (ARCore plane detection). The detected planes are hidden once the rack stands, so the view stays clean.
- A second AR object, the storage wall, with two shelves and one box per device. Tap a box to take a device.
- Four rack sizes: 8U, 12U, 16U and 24U. The rack, its back plate and its unit numbers adapt to the choice.
- Six device types: two firewalls, a 24-port switch, a server, a storage array and a UPS, each with its own size and colour.
- Installing and screwing: a device must sit at the right height, 4 screws must be tightened, then the power LED lights up. A long press removes a device again.
- Order mode with a pool of 18 orders. Each round draws 3 random orders that fit the chosen rack size, and some need up to 3 devices at once.
- Timer, mistake counter and star rating (3 stars, minus one for many mistakes and minus one for being slow).
- Freestyle mode for free building.
- Title screen with technician name, shown again at the end of a round.
- Numbers on every unit and on both side rails, so they stay readable from every angle.
- Own look: one shared dark and orange UI style, app icon and soft floor shadows. The app runs in portrait mode.

## Requirements

- An Android phone with Android 10 or newer that supports ARCore, with "Google Play Services for AR" installed. Tested on a Samsung Galaxy Note 20 (SM-N986B) and a Google Pixel.
- A floor or table with some texture. Plain or glossy surfaces are detected poorly.
- Enough space: a 24U rack is about 1.1 m tall, so you have to step back.

iPhones are not supported (the project does not target iOS).

## Install and build

- **Install the app:** download the APK from the [release page](https://github.com/MichaMeichtry/SystemEngineerSimulator/releases/tag/v1.0) and follow [DEPLOYMENT.md](DEPLOYMENT.md), part 1.
- **Build it yourself:**
  1. Install [Git LFS](https://git-lfs.com) and run `git lfs install` once, then clone the repository. Videos and some assets are stored with LFS.
  2. Open the project with Unity Hub using **Unity 6000.6.9f1** (Universal 3D template, URP) with the Android build support module.
  3. Open the scene `Assets/Scenes/Main.unity`.
  4. In **Build Profiles**, use the **Android** profile and click **Build**.

  The exact settings (version, Android settings, build profile) with screenshots are in [DEPLOYMENT.md](DEPLOYMENT.md), part 2.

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
Docs/Screenshots/       screenshots for README and DEPLOYMENT.md
Docs/Videos/            one short demo video per milestone and the promo video
Docs/Presentation/      final presentation (PPTX and PDF)
DEPLOYMENT.md           how the APK is built and installed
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
| `PlaneHider`, `UIStyle`, `UIStyled`, `ContactShadow`                           | Hides AR planes after placing, shared UI style, soft floor shadow    |

The rack announces what happens (device installed, rejected, secured, removed) through events, and the order system listens. A new order is a new asset in the Inspector (menu **Server Simulator > Order**).

## Progress

The development is documented milestone by milestone in [PROGRESS.md](PROGRESS.md), with a short video for each step in [Docs/Videos](Docs/Videos).

## Team

- Bregy Noah
- Meichtry Micha

Module 65-51 Interactive Technologies, HES-SO School of Management, Sierre, 2026.

## Known limits

- The rack can drift slightly while the phone refines its tracking.
- A round with several multi-device orders can take a few minutes. The number of orders per round can be changed in the Inspector (field "Orders Per Round" on the OrderSystem).
- The app is not in the Google Play Store. The APK is signed with Unity's debug key and installed by hand (see [DEPLOYMENT.md](DEPLOYMENT.md)).
