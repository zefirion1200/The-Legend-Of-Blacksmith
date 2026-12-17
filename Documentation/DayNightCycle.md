# Day/Night Cycle

## Overview
This showcase component advances a normalized time-of-day value and switches between day and night based on configurable progress thresholds.

## Main Features
- Advances the in-game clock using `Time.deltaTime`.
- Wraps time at the configured day duration.
- Detects day/night periods.
- Changes directional-light intensity and enabled state.
- Adjusts ambient lighting.
- Rotates the directional light during daytime.

## Unity Requirements
- A directional `Light` assigned in the Inspector.
- Configurable day duration and day/night progress thresholds.

## Note
The original `GameProcessor` also manages skyboxes, rain, cameras, time acceleration, and displayed clock formats. These features are outside this focused sample.
