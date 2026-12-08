# Stardew Robotics

*Build. Customize. Automate.*

![FarmBot MK1](src/StardewRobotics/assets/farmbot-mk1.png)

[Português brasileiro](README.pt-BR.md) · [Download and release notes](https://github.com/JinMoriDann/StardewRobotics/releases)

FarmBot MK1 companions follow you through Stardew Valley, carry their own inventory and run errands while you farm.

## Community Center beta

Download the [Desktop ZIP](beta/StardewRobotics-Desktop.zip) or the [experimental Android ZIP](beta/StardewRobotics-Android.zip). Open the robot panel and choose **Missions → Community Center** after learning to read Junimo text. The host can donate from the robot inventory. Use one stack per requirement. Claim rewards and make the final donation of each room in person. In-game validation is pending.

## Install 0.13.0 alpha

| Platform | Package | Requirements |
| --- | --- | --- |
| Desktop | `StardewRobotics-Desktop.zip` | Stardew Valley 1.6.15 and [SMAPI](https://smapi.io/) 4.5.2 or newer |
| Android (experimental) | `StardewRobotics-Android.zip` | Stardew Valley 1.6.15 and [NRTnarathip's SMAPI Android](https://github.com/NRTnarathip/SMAPI-Android-1.6/releases) API 4.3.2 or newer |

Back up your save and install one package per device. Extract the ZIP into your SMAPI `Mods` folder and check for `Mods/StardewRobotics/manifest.json`. Launch through SMAPI and load a single-player save. When upgrading, keep a copy of your existing `config.json`. On Android, check the SMAPI version in the log. Android Consolizer and Virtual Keyboard have separate version numbers.

## Restore the robot workshop

1. Explore around the farmhouse and interact with the abandoned shed to discover it.
2. Visit Robin at the Carpenter's Shop and select the workshop repair. Bring **500g, 50 wood and 25 stone**.
3. Return the next day and enter the restored shed. Interact with the inactive FarmBot MK1 to activate it for free.
4. Use the workbench to assemble more robots. Each one costs **20 wood, 10 stone, 2 copper bars and 5 coal**.

![Abandoned shed](src/StardewRobotics/assets/workshop-abandoned.png) ![Restored workshop](src/StardewRobotics/assets/workshop.png)

## Using your robot

Right-click a nearby robot, face it and press **A** on a controller, or tap it on Android. The panel has three tabs.

- **Inventory** holds 36 slots per robot. Transfer whole stacks or individual items. On Android, select Stack or Single first.
- **Missions** lets you ship goods, deliver gifts, deposit or withdraw items at registered chests, and shop at supported stores.
- **Settings** lets you rename the robot, switch between following and waiting, equip hats and enable automatic collection. Collection costs **5 coal per robot per day** and pauses during missions.

## Validation

This is an alpha. Simultaneous map crossings, bridge and mine navigation, and mobile input still need manual checks. See the [test record](docs/TESTING.md), [Android notes](docs/ANDROID.md), [changelog](docs/CHANGELOG.md) and [license](LICENSE).
