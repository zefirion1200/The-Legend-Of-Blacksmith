# Click-to-Move Controller

## Overview
The player can click a walkable floor surface to set a destination for a Unity `NavMeshAgent`.

## Main Features
- Converts mouse screen position into a world-space ray.
- Ignores clicks over UI.
- Checks whether the ray hit a floor surface.
- Sends the hit position to the navigation agent.
- Exposes methods for moving to a position or stopping.

## Unity Requirements
- `NavMeshAgent` component on the player.
- Camera reference (or a camera tagged `MainCamera`).
- Floor colliders recognized by the tag, name, or layer check.
- EventSystem for UI pointer checks.

## Note
The original player controller also contains animation, audio, rotation, and destination-marker behavior. Those concerns are omitted here to keep this code sample focused.
