# Setting up keys

This repository contains no API keys or licence keys. Add your own locally; the files below are
ignored by git.

## Vuforia Engine

1. Create a free Basic licence key at <https://developer.vuforia.com/license-manager>.
2. In Unity: **Window → Vuforia Configuration → Add License**, paste the key.
3. Vuforia writes the key into `Assets/Resources/VuforiaConfiguration.asset` (and may generate
   `Assets/VuforiaLicense.cs`, which is ignored). Keep the asset change out of commits:

   ```
   git update-index --skip-worktree Assets/Resources/VuforiaConfiguration.asset
   ```

## Firebase (only for the `Just Scane` scene)

1. Create a Firebase project with Realtime Database and add an Android app whose package name matches
   the Unity player settings.
2. Download `google-services.json` and place it at `Assets/StreamingAssets/google-services.json`
   (ignored by git). `Config/google-services.example.json` shows the expected shape.
3. In Google Cloud Console, restrict the Android API key to your package name and SHA-1, and set
   Realtime Database rules so only authenticated users can write.
