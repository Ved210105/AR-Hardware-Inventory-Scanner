# AR Hardware Inventory Scanner

Point a phone at a piece of equipment and the app recognises it, counts it and can update a shared
inventory. Built with Unity, Vuforia and Firebase for the Smart India Hackathon 2024.

This is the AR scanning part of our hardware inventory system for Madhya Pradesh Police
(problem statement SIH1789, Team ID 17012), which reached the **finals of Smart India Hackathon 2024**.
Related repository: [Hardware-Inventory-Management-System](https://github.com/Ved210105/Hardware-Inventory-Management-System).

## What it does

- **Recognises equipment from images.** Vuforia image targets cover 21 items in three categories:
  10 vehicles, 8 weapons and 3 communication devices (walkie-talkie, transmitter and laptop).
- **Counts by category.** Each detection adds to a live on-screen total for its category.
- **Updates a shared inventory.** In the Firebase scene, each detection reads the item's record from
  Firebase Realtime Database and adds to its quantity, or creates the record if it is new.
- **Login and registration screen** in front of the scanner, for demo use.

## Scenes

| Scene | Purpose | In build settings |
|---|---|---|
| `LoginScreen` | Login and registration | Yes |
| `Main Detaction Scean` | Image detection and category counts | Yes |
| `Just Scane` | Image detection, category counts and Firebase updates | No |

## Main scripts

| Script | Role |
|---|---|
| `Assets/SIH SCRIPT/MotherObject.cs` | Keeps the category totals and updates the UI |
| `Assets/SIH SCRIPT/FirebaseImageUpdater.cs` | Reads and writes item quantities in Firebase |
| `Assets/Script/LoginManager.cs` | Login and registration |

## Built with

Unity 6000.3.23f1 · C# · Universal Render Pipeline · Vuforia Engine 10.28.4 ·
Firebase Unity SDK 12.4.1 · TextMesh Pro · Android 11 (API 30) or later

## Run it

1. Install [Git LFS](https://git-lfs.com), then clone the repository.
2. Open the folder in Unity 6000.3.23f1 with Android Build Support.
3. Add your own Vuforia license key in the Vuforia configuration.
4. To use the Firebase scene, create your own Firebase project with Realtime Database and replace
   `Assets/StreamingAssets/google-services.json` with your file.
5. Open `LoginScreen`, or `Just Scane` for Firebase updates, and build to an Android phone.

## Known limitations

- It recognises the specific printed or on-screen images in the target database, not any object of
  that type.
- The same item is counted again each time its image is found again.
- Firebase updates read and then write the whole list, so two phones scanning at once could overwrite
  each other. A database transaction per item would fix this.
- The login is a local prototype: accounts are stored on the device as salted PBKDF2-SHA256 hashes,
  with no server and no account recovery. Don't use a real password.
- The location shown on screen is fixed demo text, not GPS.

## Team and credits

Built by Team 17012 for Smart India Hackathon 2024.

Team members: _to be added by the team_.

Third-party software and its licences are listed in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
