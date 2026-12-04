# Android CI Requirements

## Local status

Unity 6000.0.64f1 is not installed in the Dev Space.
Android SDK/NDK/adb are not installed.
The local project disk has limited space, so a local editor download is not the preferred path.

## Cloud build

GitHub Actions workflow `android-build.yml` uses Unity Builder for Android target.
The workflow requires Unity activation in repository secrets.

Required repository secrets:

- `UNITY_LICENSE`, or Unity email/password activation secrets.

Recommended settings:

- one production AAB build.
- signed release keystore stored in repository secrets or Play Console app signing.
- upload to Play Internal Testing only after artifact verification.

## Not claimed yet

- Unity project has not been compiled by Unity Editor.
- APK/AAB artifact does not exist.
- Android SDK/NDK compatibility has not been tested.
- Play signing and Google Play API upload have not been configured.
