# vrtp

A lightweight VRChat UdonSharp teleport trigger script with optional VR-only restrictions and desktop interact-prompt hiding.

## Features

- **Local Teleportation:** Teleports the interacting local player to a target `Transform` position and rotation via `VRCPlayerApi.TeleportTo`.
- **VR-Only Toggle (`vrOnly`):** Restricts teleportation to VR users when enabled, ignoring desktop players on `Interact()`.
- **Hide Desktop Interact (`hideInteractOnDesktop`):** Sets `DisableInteractive = true` locally on `Start()` when `vrOnly` is active and the local player is not in VR, hiding the interact highlight and prompt without disabling the `GameObject`.
- **Non-Networked Sync Mode:** Uses `[UdonBehaviourSyncMode(BehaviourSyncMode.None)]` since teleportation executes locally per player.

## Setup in Unity

1. Create or select an interactive `GameObject` in your VRChat scene (such as a button, pad, or prop with a collider and interact prompt setup).
2. Attach `vrtp.cs` to the `GameObject`.
3. Assign a destination `Transform` to the **Teleport** slot (`teleport`) to define the target position and rotation.
4. Configure **VR Settings** in the Inspector:
   - **VR Only (`vrOnly`):** Enable to require `IsUserInVR()` before teleporting.
   - **Hide Interact On Desktop (`hideInteractOnDesktop`):** Enabled by default; sets `DisableInteractive = true` for non-VR players on `Start()` when `VR Only` is enabled.

## Inspector Properties

| Field | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `teleport` | `Transform` | `null` | Destination transform providing position and rotation for `TeleportTo`. |
| `vrOnly` | `bool` | `false` | When `true`, only VR players (`IsUserInVR()`) can trigger the teleport. |
| `hideInteractOnDesktop` | `bool` | `true` | When `true` alongside `vrOnly`, sets `DisableInteractive = true` at `Start()` for non-VR players. |


## License

MIT License

Copyright (c) 2026 kershvrc

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.