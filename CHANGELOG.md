# Steamwind · Changes

## 0.6.1 · Engineering controls · API 1

- Ships can expose their fitted machinery to optional engineering assistance. The host still validates commands and controls safety.
- The SDK adds equipment discovery, individual boiler selection, order examples and a guide to connecting custom machinery.
- Compatible ships can allow an existing engineering order to continue ashore with the drive isolated. New orders still require boarding.
- Steamwind works independently. You can run it without Puffin or Virtual Fireman.

## Earlier releases

These notes describe earlier releases. Use the [current installation guide](Documentation/Installation.md) for this version.

## 0.6.0 · First public beta · API 1

- Register your own vessel, connect controls and simulate a boiler, shaft and screw. Single-screw designs can use the framework’s save support.
- Build a launch with the separate SDK. Minnow demonstrates the basic machinery. Eider adds a custom instrument mount, dynamometer and moving flywheel.
- Check heat, fuel use and whistle steam consumption offline. Try the [builder guide](SDK/README.md) for dock trials.
- API 1 has no deprecated members. Track the runtime, API and vessel save versions separately.

Targets Sailwind 1.0.7 with BepInEx 5.4.23.5 on Windows x64. Puffin 0.6.0 is the first vessel using the framework.

[Release notes](RELEASE.md) · [Update guide](Documentation/Compatibility.md) · [API guide](Documentation/API.md)
