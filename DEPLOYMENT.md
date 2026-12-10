# Deployment guide - System Engineer Simulator

How the Android app (version 1.0) is built and how to install it on a phone. Two ways are described:

- **Part 1: install the ready-made APK.** No Unity needed. This is what most people want.
- **Part 2: build the APK yourself** from the source code with Unity.

An **APK** is the installation file of an Android app. This app only runs on Android phones with ARCore (Google's augmented reality system). It does not run on iPhones or in a normal PC window.

## Contents

1. [Install the ready-made APK](#1-install-the-ready-made-apk)
2. [Build the APK yourself](#2-build-the-apk-yourself)
3. [Install a self-built APK (file copy or adb)](#3-install-a-self-built-apk)
4. [ARCore requirement](#4-arcore-requirement)
5. [Troubleshooting](#5-troubleshooting)
6. [Publishing a release (for maintainers)](#6-publishing-a-release-for-maintainers)

## 1. Install the ready-made APK

**Before you start**

- An Android phone with Android 10 or newer that supports ARCore (see [section 4](#4-arcore-requirement)).
- About 40 MB of free space.

**Steps**

1. On the phone, open the [release page](https://github.com/MichaMeichtry/SystemEngineerSimulator/releases/tag/v1.0) and download `SystemEngineerSimulator-v1.0.apk` (about 37 MB). Or download it on a PC and copy it to the phone's `Download` folder with a USB cable (USB mode "File transfer").
2. Open the file on the phone (file manager app, folder `Download`). Android asks "Do you want to install this app?" and may first ask you to allow installing from this source. Allow it and tap **Install**.

   <img src="Docs/Screenshots/Install_01_apk.jpg" alt="Install dialog" width="250">

3. Google Play Protect may show "App blocked to protect your device", because the app does not come from the Play Store and Play Protect has not seen this developer before. Tap the small link **Install anyway**. Do not tap the big **Got it** button, it cancels the installation.

   <img src="Docs/Screenshots/Install_02_install_anyways.jpg" alt="Play Protect warning" width="250">

4. Open the app "SE Simulator". When it asks for the camera, tap **While using the app**. The camera is needed to show the real room behind the virtual rack. Nothing is recorded or sent anywhere.

   <img src="Docs/Screenshots/Install_03_allow_camera.jpg" alt="Camera permission" width="250">

5. The title screen appears. Enter a name, choose a rack size and start.

   <img src="Docs/Screenshots/README_01_title_screen.jpg" alt="Title screen" width="250">

If an older version of the app is installed and Android reports a conflict, uninstall the old one first (Settings > Apps > SE Simulator > Uninstall).

## 2. Build the APK yourself

### 2.1 What you need

| Item         | Details                                                                                                                                                           |
| ------------ | ----------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Unity        | Version **6000.6.9f1** (Unity 6), installed with Unity Hub                                                                                                        |
| Unity module | **Android Build Support**, including the sub-items **OpenJDK** and **Android SDK & NDK Tools** (add them in Unity Hub under Installs > the version > Add modules) |
| Git LFS      | Install from [git-lfs.com](https://git-lfs.com) and run `git lfs install` once before cloning. Videos and some assets use LFS                                     |
| Phone        | Android 10 or newer with ARCore, to test the result                                                                                                               |

**Packages.** You do not install any package by hand. The list is stored in `Packages/manifest.json` and Unity downloads it when the project is opened for the first time (internet needed). The app uses AR Foundation 6.6.2, Google ARCore XR Plug-in 6.6.2, Input System 1.20.1, Universal Render Pipeline 17.6.0 and Unity UI 2.6.0 (it contains TextMeshPro).

**Code editor (optional).** Not needed to build or install. To read or change the scripts in `Assets/Scripts`, use Visual Studio, Visual Studio Code, Rider or any text editor. The project already contains the Unity integration packages for Visual Studio and Rider. The editor Unity opens is set in **Edit > Preferences > External Tools > External Script Editor**.

### 2.2 Get the project and open the scene

1. Clone `https://github.com/MichaMeichtry/SystemEngineerSimulator`.
2. In Unity Hub, add the project folder and open it with Unity 6000.6.9f1. The first import takes a few minutes.
3. Open the scene `Assets/Scenes/Main.unity`. It is the only scene of the app.

### 2.3 Check the Player settings (version and Android settings)

Open **Edit > Project Settings > Player**, choose the **Android** tab (robot icon) and open **Other Settings**. These are the values of the 1.0 release:

| Setting                 | Value                                                              | Where                             |
| ----------------------- | ------------------------------------------------------------------ | --------------------------------- |
| Package Name            | `ch.hesso.systemengineersimulator`                                 | Identification                    |
| **Version**             | **1.0** (the version shown to the user)                            | Identification                    |
| Bundle Version Code     | 1 (a whole number, raise it by 1 for every new build you hand out) | Identification                    |
| Minimum API Level       | Android 10 (API level 29)                                          | Identification                    |
| Target API Level        | Automatic (highest installed)                                      | Identification                    |
| Scripting Backend       | IL2CPP                                                             | Configuration                     |
| Target Architectures    | ARM64 only (ARMv7 off)                                             | Android Application Configuration |
| Managed Stripping Level | Minimal                                                            | Optimization                      |
| Managed Code Variant    | Release                                                            | Optimization                      |

![Identification](Docs/Screenshots/Deploy_01_player_identification.png)

![Configuration](Docs/Screenshots/Deploy_02_player_configuration.png)

![Target architectures](Docs/Screenshots/Deploy_06_player_architectures.png)

![Optimization](Docs/Screenshots/Deploy_05_player_optimization.png)

### 2.4 Check the Build Profile

Open **File > Build Profiles**.

1. Click **Scene List** (top of the left column). Only `Scenes/Main` must be in the list and ticked. All build profiles share this list.

   <img src="Docs/Screenshots/Deploy_04_scene_list.png" alt="Scene list" width="450">

2. Click the **Android** profile (it is marked "Active"). For a release build:
   - **Development Build** is **off**.
   - **Build App Bundle (Google Play)** is **off**, so you get an `.apk` and not an `.aab`.
   - **Debug Symbols** is Disabled, **Compression Method** is LZ4.

   <img src="Docs/Screenshots/Deploy_03_build_profile.png" alt="Android build profile" width="450">

### 2.5 Build

1. Click the **Build** button at the bottom right of the Build Profiles window. Do not use "Build And Run", it needs a connected phone and starts the app immediately.
2. Unity asks where to save the file. Use a folder called `Builds` in the project root (it is ignored by Git) and name the file `SystemEngineerSimulator-v1.0.apk`.
3. Wait for the build. The first IL2CPP build can take 10 to 20 minutes on a laptop, later builds are faster. The result is an APK of about 37 MB.

The APK is signed with Unity's default debug key. That is enough to install it by hand, but not to publish it in the Google Play Store.

## 3. Install a self-built APK

**Option A: file copy.** Same as [Part 1](#1-install-the-ready-made-apk): copy the APK to the phone with a USB cable (USB mode "File transfer"), open it there and tap Install.

**Option B: adb (USB debugging).**

1. On the phone, enable Developer options and then **USB debugging**, connect the phone and accept the "Allow USB debugging" question.
2. On the PC, in the folder with the APK, run:

   ```
   adb devices
   adb install -r SystemEngineerSimulator-v1.0.apk
   ```

   `adb devices` must list your phone as "device" (not "unauthorized"). `-r` replaces an existing installation.

## 4. ARCore requirement

The app uses AR Foundation with Google's **ARCore** to find the floor and keep the virtual rack in place. Your phone needs:

- a place on Google's list of [ARCore supported devices](https://developers.google.com/ar/devices),
- the app **Google Play Services for AR** installed and up to date (Google Play Store),
- Android 10 or newer (the app's minimum API level is 29).

The app was tested on a Samsung Galaxy Note 20 (SM-N986B) and a Google Pixel. Use a floor or table with some texture. Plain or glossy surfaces are detected poorly.

## 5. Troubleshooting

| Problem                                                                                         | What to do                                                                                                                                     |
| ----------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------- |
| Play Protect says "App blocked"                                                                 | Tap the small link **Install anyway**, not **Got it**                                                                                          |
| Android says it may not install apps from this source                                           | Allow installing from the app you opened the APK with (file manager or browser) when asked                                                     |
| Android reports a conflict with an existing app                                                 | Uninstall the old SE Simulator first                                                                                                           |
| `adb devices` shows "unauthorized"                                                              | Turn USB debugging off and on, revoke the USB debugging authorizations in Developer options, reconnect the cable and accept the question again |
| The camera image is yellow or black (self-built version)                                        | The URP renderer of the quality level "Mobile" needs the **AR Background Renderer Feature**. Check it in the Mobile renderer asset             |
| The app starts but nothing is found                                                             | Check [section 4](#4-arcore-requirement), move the phone slowly over a floor with texture and good light                                       |
| Taps on screws or units do nothing in a build, but work in the editor                           | The build removed (stripped) unused code. Check that the code the objects depend on is referenced in a script                                  |
| Unity shows "NullReferenceException ... ExposablePopupMenu.OnGUI" in the Console during a build | These are messages of the Unity editor interface. They appeared during the 1.0 build, which still finished and produced a working APK          |

## 6. Publishing a release (for maintainers)

How version 1.0 was published:

The APK is not stored in the Git history, because a 37 MB binary file would stay in the repository forever with every new build. It is attached to a GitHub release instead.

1. Set the version (section 2.3), commit it, build the APK (section 2.5) and test it on a phone.
2. Push all commits to GitHub.
3. On the GitHub page of the repository open **Releases > Draft a new release**.
4. In **Choose a tag**, type `v1.0` and select "Create new tag: v1.0 on publish". Set the **Target** to the branch that holds the code of the APK.
5. Title: `v1.0 - System Engineer Simulator`. Drag the APK file into the attachment area at the bottom and publish the release. The README links to it.

For a new version, raise **Version** and **Bundle Version Code** first, and use a new tag such as `v1.1`.
