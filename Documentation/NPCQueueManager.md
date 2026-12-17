# NPC Queue Manager

## Overview
This sample demonstrates visitor queue management: spawning a visitor, assigning an order point, storing the visitor in the queue, and refreshing queue positions when the queue changes.

## Main Features
- Randomly selects a visitor prefab.
- Limits the number of visitors in the queue.
- Assigns an order point to a spawned visitor.
- Updates visitor queue indices.
- Removes a visitor after order completion.
- Calculates world positions along the queue.

## Dependencies
- Project `Client` component.
- Project `ClientGenerator` component (used by `Client.Initialize`).
- Prefabs with the `Client` component.
- Spawn point and order-point transforms assigned in the Inspector.

## Note
This is a focused excerpt. The original `ClientGenerator` also includes a coroutine, reputation-based spawn intervals, save restoration, and editor context-menu actions.
