# Progress log - System Engineer Simulator AR

Module 65-51 Interactive Technologies, HES-SO School of Management (Sierre).
Android AR phone app built with Unity 6 (6000.6.9f1), AR Foundation and ARCore.
Idea: a virtual server rack (8U to 24U) appears on a real surface and the player installs devices from a storage wall in it.

## Milestones

| Milestone                       | Result                                                                                                                          | Target | Status        | Evidence                                                                                                                                   |
| ------------------------------- | ------------------------------------------------------------------------------------------------------------------------------- | ------ | ------------- | ------------------------------------------------------------------------------------------------------------------------------------------ |
| M0 Pipeline                     | Test cube runs as an Android app and in AR on two phones                                                                        | 20 Nov | Done (19 Nov) | -                                                                                                                                          |
| M1 Rack placement               | Tap a surface and the 12U rack with numbered units appears, facing the player                                                   | 27 Nov | Done (20 Nov) | [M1 video](Docs/Videos/M1_rack_placement.mp4)                                                                                              |
| M2 Slot demo                    | Pick a device from a list and place it in a free slot, wrong height is rejected                                                 | 4 Dec  | Done (20 Nov) | [M2 video](Docs/Videos/M2_device_slots.mp4)                                                                                                |
| M2.1 Colors and removal         | Devices have own colors and labels, long press removes a device                                                                 | -      | Done (27 Nov) | [M2.1 video](Docs/Videos/M2_1_colors_and_remove.mp4)                                                                                       |
| M3 Screwing                     | 4 screw taps and power on                                                                                                       | 8 Dec  | Done (4 Dec)  | [M3 video](Docs/Videos/M3_screwing.mp4)                                                                                                    |
| M4 First order                  | One complete order with mistakes counter (stage 1 done)                                                                         | 11 Dec | Done (4 Dec)  | [M4 video](Docs/Videos/M4_first_order.mp4)                                                                                                 |
| M5 Storage wall                 | Pick the device at a storage wall, install it in the rack                                                                       | 18 Dec | Done (4 Dec)  | [M5 video](Docs/Videos/M5_storage_wall.mp4)                                                                                                |
| M6 Orders and modes             | Several orders in a row, timer and rating, freestyle mode                                                                       | 8 Dec  | Done (6 Dec)  | [M6 orders video](Docs/Videos/M6_orders_and_rating.mp4), [M6 freestyle video](Docs/Videos/M6_freestyle_mode.mp4)                           |
| M7 Title screen                 | Title screen with technician name, mode choice and rack size 8U, 12U, 16U or 24U                                                | 11 Dec | Done (6 Dec)  | [M7 video](Docs/Videos/M7_title_screen.mp4)                                                                                                |
| M7.1 Multi-device orders        | UPS device and orders with up to 3 devices, 18 orders in the pool                                                               | -      | Done (7 Dec)  | [M7.1 video](Docs/Videos/M7_1_multi_device_orders.mp4)                                                                                     |
| M8 Polish                       | Visual and UI polish: hide planes, portrait lock, app name and icon, UI theme, title screen with logo, 3D look (feature freeze) | 14 Dec | Done (9 Dec)  | [M8 video](Docs/Videos/M8_polish.mp4)                                                                                                      |
| M9a Release 1.0                 | Release build (version 1.0, no development build), tested on the phone, GitHub release v1.0 with the APK                        | 11 Dec | Done (10 Dec) | [Release v1.0](https://github.com/MichaMeichtry/SystemEngineerSimulator/releases/tag/v1.0)                                                 |
| M9b Deployment guide and README | DEPLOYMENT.md (build and install with screenshots), README with screenshots, features and APK link                              | 12 Dec | Done (10 Dec) | [DEPLOYMENT.md](DEPLOYMENT.md), [README.md](README.md)                                                                                     |
| M9c Video and presentation      | Promo video (68 s), presentation (about 10 min), hand-in check                                                                  | 18 Dec | Done (10 Dec) | [Promo video](Docs/Videos/SystemEngineerSimulator_Promo.mp4), [Presentation](Docs/Presentation/System_Engineer_Simulator_Presentation.pdf) |

## Optional features (only if time remains)

- Paper stack: take an order from a stack of papers in the room.
- Cabling: connect power or network cables.
- Repair orders: for example replace a failed disk.

## Log

### 2026-12-10 - M9c Promo video and presentation

- Promo video: 68 seconds, silent, with on-screen captions. It is cut from our own phone recordings (new clips of the final app plus the M8 video), no generated footage. It shows the title screen, rack placement, storage wall, installing at the right height, a wrong move, screws, orders with several devices, the timer and removing a device, then an end card with the download link. File: Docs/Videos/SystemEngineerSimulator_Promo.mp4, also attached to the v1.0 release.
- Presentation: 13 slides in the HES-SO template, English, about 10 minutes. It starts with the promo video, then shows how the app evolved in four phases using short clips from the milestone videos, then problems and lessons, how we worked with an AI assistant, and next ideas. Speaker notes with timings are in the file. A PDF copy is in Docs/Presentation.
- Hand-in: Friday 18 Dec, through GitHub only (repository and release v1.0).

### 2026-12-10 - M9a Release 1.0 and M9b Deployment guide

- Version: the app version is now 1.0 (Bundle Version Code 1). Release settings checked: Development Build off, Build App Bundle off, IL2CPP, ARM64 only, Managed Code Variant Release, only the scene Main in the Scene List.
- APK: built with the Build button (37.30 MB), copied to a Samsung Galaxy Note 20 and installed from the file. Google Play Protect shows a warning because the app does not come from the Play Store. "Install anyway" is the way through, it is described in the guide.
- Phone test of the release APK: a full orders round with rating, storage wall, a wrong move counted as mistake, removing a device by long press, freestyle with a 24U rack, portrait lock and a restart of the app. Everything worked.
- Release: GitHub release v1.0 with the APK attached. The hand-in goes through GitHub only.
- Documents: new DEPLOYMENT.md (build and install, Android settings, ARCore requirement, troubleshooting, screenshots). README updated with three screenshots, a feature list, the APK link and a link to the guide.
- Decision: no sound effects and no Google Play Store deployment.
- Known limit: the APK is signed with Unity's debug key, so it can be installed by hand but not published in the Play Store.

### 2026-12-09 - M8 Polish

- Technical: the AR planes are hidden as soon as a rack exists. Plane detection keeps running, so a tap on the floor still moves the rack, and planes found later stay hidden too. If the rack is replaced (new rack size), the planes show again until the new rack is placed. The app is locked to portrait.
- Names: company name "HES-SO", Android package name "ch.hesso.systemengineersimulator". The name under the app icon is "SE Simulator" so it fits on the home screen, the title screen still shows "System Engineer Simulator".
- Cleanup: removed the template leftovers (Spinner script, Readme asset, TutorialInfo folder), three unused test scenes and a local adb notes file.
- UI style: one shared style script (colors, font sizes, rounded boxes) for the title screen, the remove dialog, the order panel, the info panel and all buttons. One orange accent marks the main action and the selected rack size, red is only used for "Remove".
- Title screen and icon: new logo on the title screen, a new app icon (adaptive icon with separate background and foreground), a better layout and a dark name field with an orange cursor.
- Texts: wording pass over all hints and messages (for example "Correct. Tap all 4 screws", "Screws 2 of 4 tight", "Device done. 2 more to go"). After placing the rack or the wall the message tells the player what to tap next.
- 3D look of the rack: dark rack with side rails and a top cap, dark free units with light unit numbers, and the unit numbers also on the front of both side rails so they are readable from every angle.
- 3D look of the devices: dark end plates where the screws sit and thin vent slits on devices of 2U or more. The screws on 1U devices are smaller so they fit on the flat front.
- 3D look of the floor: a soft contact shadow under the rack and under the storage wall, and dark shelves on the wall so the colored boxes stand out.
- Decoration parts have no colliders, so they never catch taps meant for units and screws.
- Tested in the Unity editor and on an Android phone, including one complete orders round.
- Known limit: the shadow is only a flat picture, it does not react to the real lighting of the room.

### 2026-12-07 - Plan update

- Focus for the last weeks: a finished, professional look. M8 now covers hiding the AR planes, portrait lock, app name and icon, a consistent UI style, the title screen with logo, better texts and a better 3D look of rack and devices.
- Sound effects moved to optional work in M9, only if time remains.
- README rewritten (how to play, requirements, build steps, project structure).

### 2026-12-07 - M7.1 Multi-device orders and UPS

- New device "UPS PW-2" (2U, purple). It fills the free place on the storage wall and is also in the device list.
- An order can now need several devices (up to 3). The order panel shows one line per device, and finished devices are grayed and struck through. The order is complete when every device sits at its unit with all screws tight. Taking out a finished device makes it unfinished again.
- 10 new orders: the pool now has 18 orders. A round still draws 3 random orders that fit the chosen rack size (10 orders for 8U, 13 for 12U, 15 for 16U and 18 for 24U, of which 4, 5, 6 and 8 need several devices).
- The time limit for the rating now counts per device (45 seconds each).
- The order text shrinks automatically when an order has more lines.
- The device list buttons now share the screen width, so six or more devices fit.
- Tested in the Unity editor and on an Android phone.
- Known limit: a round with several multi-device orders can take a few minutes. The number of orders per round can be lowered in the Inspector.

### 2026-12-06 - M7 Title screen

- The app now starts with a title screen: technician name (up to 16 characters), rack size and two buttons, "Start orders" and "Start freestyle". The name appears at the end of a round ("Round complete, Micha!").
- The "Menu" button replaces the temporary mode button and opens the title screen again. Every start begins with a fresh round.
- Rack size 8U, 12U, 16U or 24U: the rack, its back plate and its unit numbers follow the choice. If the size changes, the old rack is replaced when the player taps the floor again.
- Orders come from a pool of 8. Each round draws 3 random orders that fit the chosen rack size, and "Play again" draws new ones.
- Free units now show their number on the green panel, so they can be read from above without counting.
- Taps on the title screen do not place the rack.
- Tested in the Unity editor and on an Android phone.
- Known limits: the title screen is plain (logo and colors come in M8). A 24U rack is about 1.1 m tall in AR, so the player has to step back.

### 2026-12-06 - M6 Orders and modes

- A round now has 3 orders in a row. When an order is complete, a "Next order" button clears the rack and shows the next one. After the last order, "Play again" starts a new round.
- Mistakes are counted for the whole round.
- A timer starts when the first device is picked (from the shelf or the list) and pauses while the "Next order" button is shown.
- At the end of a round the app shows the time, the mistakes and a rating of 1 to 3 stars. One star is lost for more than 3 mistakes, one more for more than 9, and one for being slower than 45 seconds per order.
- A new button switches between orders and freestyle mode. Freestyle has no orders, no timer and no counting. Switching in either direction empties the rack, and going back to orders restarts the round.
- Two new order assets were added (a switch at U1 and a server at U8). New orders still need no code.
- Tested in the Unity editor and on an Android phone.
- Known limit: the mode button is temporary, the title screen in M7 will replace it.

### 2026-12-04 - New plan

- The deadline is now 18 December, the remaining milestones were re-planned.
- Added: several orders, timer and rating, freestyle mode, title screen with technician name, rack sizes 8U, 12U and 24U.

### 2026-12-04 - M5 Storage wall

- A storage wall with two shelves and one box per device can be placed on the floor with a second tap (option A: tap to place).
- Tapping a box selects that device, then tapping a free unit installs it. The wall and the list set the same selection, so rack and order logic did not change.
- One button switches what a floor tap does: place the rack, place the wall, or locked.
- The device list is hidden by default and can be shown with a button as a fallback.
- Fixed: detected planes could catch taps in front of the wall. Taps now look for rack and wall parts first.
- Tested in the Unity editor and on an Android phone.

### 2026-12-04 - M4 First order (stage 1 done)

- An order is shown at the top of the screen: one device at one rack unit ("Firewall FW-2 (2U) at U5").
- Orders are data assets (ScriptableObjects), so a new order needs no code.
- A wrong device, a wrong unit or an install that does not fit counts as a mistake.
- The order is complete when the right device is at the right unit and all 4 screws are tight. The screen then shows the number of mistakes.
- The rack announces what happens through events and the order system listens, so the rack does not depend on the order system.
- Tested in the Unity editor and on an Android phone.
- Known limit: one order per app start.

### 2026-12-04 - M3 Screwing

- An installed device now has 4 yellow screws at its left and right edges.
- Tapping a screw tightens it (it turns gray) and a message counts the progress ("Screw 2 of 4 tightened").
- When all 4 screws are tight, the device is secured and a green power LED appears.
- Tapping the device shows how many screws are tight or that it is powered on. Removing the device also removes its screws and LED.
- Fixed: screws could not be tapped on the phone although they worked in the editor. The build had stripped the CapsuleCollider used by the cylinders, referencing the type in code solved it.
- Tested in the Unity editor and on an Android phone.

### 2026-11-27 - M2.1 Device colors, labels and removal

- Each device type has its own color (firewall red, server blue, switch teal, storage orange).
- An installed device is one colored box over all its units, with the model name on the front (devices of 2U or more also show type and height).
- The rack now starts empty, the preset occupied units are gone.
- A short tap on an installed device shows its model, type and position.
- A long press (0.6 s) opens a "Remove" / "Cancel" dialog. Removing frees the units so they can be used again.

### 2026-11-20 - M2 Slot demo

- Devices are data assets (ScriptableObjects) with model, type and height in rack units. Five test devices from 1U to 4U.
- A device list at the bottom of the screen shows one button per device. The chosen device is shown in a label ("Selected: ...").
- Tapping a button no longer places the rack: taps on UI areas are ignored by the placement script.
- Tapping a free unit on the rack installs the selected device there (the tapped unit is the bottom of the device). The units it covers turn from green to occupied.
- A device is rejected with a message if nothing is selected, if it would stick out of the top of the rack, or if one of its units is already occupied.
- Free units are now flat panels at the front of the rack, so a tap on a free unit is not blocked by a box above it.
- Tested on a Samsung Galaxy Note (SM-N986B) and in the Unity editor with mouse clicks.
- Known limits: units are only about 4 cm tall, so they are small tap targets. Plan if needed: scale the rack up. The selected device stays selected after an install.

### 2026-11-20 - M1 Rack placement

- Tap on a detected surface places a 12U rack, which turns to face the player.
- The rack is built from a prefab with a script that creates 12 numbered units (U1 to U12): occupied units are gray boxes, free units are green panels.
- Numbers are 3D text (TextMeshPro).
- Tested on a Samsung Galaxy Note (SM-N986B).
- Known limits: plain or glossy tables are detected poorly, floors work better. The rack can drift slightly while the phone refines its tracking.

### 2026-11-19 - M0 Pipeline

- Android build with Build and Run over USB works on a Samsung and a Google Pixel.
- AR scene with AR Foundation and ARCore works on both phones.
- Fixed a missing camera image (yellow screen) by adding the AR Background Renderer Feature to the URP renderer of the Mobile quality level.
- Plane detection (horizontal) with a visible plane overlay works.

## Next

- Rehearse the presentation once with the video and the phone (both presenters).
- Hand-in on Friday 18 Dec through GitHub. No more features. No sound effects and no Play Store (decision 10 Dec).
