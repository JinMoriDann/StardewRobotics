# Stardew Robotics

*Your farm. Your robots. Your future.*

![Alpha](https://img.shields.io/badge/status-alpha-orange) ![Version](https://img.shields.io/badge/version-0.9.0-blue) ![Code license](https://img.shields.io/badge/code-MIT-green)

![FarmBot MK1](src/StardewRobotics/assets/farmbot-mk1.png)

[Português brasileiro](README.pt-BR.md) · [**⬇ Download the installable mod**](https://github.com/JinMoriDann/StardewRobotics/releases/download/v0.9.0/StardewRobotics-0.9.0.zip) · [All releases](https://github.com/JinMoriDann/StardewRobotics/releases)

Build a little companionship into farm life. Your FarmBot MK1 follows you through town, carries a second backpack, and can walk a shipment to the farm bin or take a gift to a villager.

## Install

1. The reference setup is Stardew Valley 1.6.15 for PC, SMAPI 4.5.2 and singleplayer. Install [SMAPI](https://smapi.io/) by extracting its installer and running the script for your operating system.
2. Download **StardewRobotics-0.9.0.zip** from the release assets. The separate **Source code** archives are for developers.
3. Extract into the game's Mods directory. Check for Mods/StardewRobotics/manifest.json. Launch through SMAPI. Players need no compiler.

## Meet your FarmBot

Outside on the farm, press **F8** or enter **robot_spawn Lata** in the SMAPI console. Right-click the robot's feet or face it and press **A**. Use LB/RB, Tab or the tab headings to switch panels. Navigate with the D-pad, stick or arrow keys. B or Esc goes back.

| Panel | What you can do |
| --- | --- |
| Inventory | Move full stacks with A, Enter or left click. Move one unit with X, Space or right click. Each robot has its own 36 slots. |
| Sale | Mark individual stacks, review the estimate and confirm. The robot walks to the shipping bin, deposits the goods for overnight payment and returns to you. |
| Settings | Rename the robot, switch Follow/Wait, equip a native hat, or dismantle an empty, unequipped robot without an active mission. |
| Gifts | Select a known villager and a cargo stack. Confirm one gift. The robot seeks the recipient, delivers at close range and returns. Cancel from the panel while accessible. |

Companions avoid obstacles, follow across supported map transitions and yield like NPCs after brief sustained contact. Each save keeps its robots, inventory and equipment. English and Brazilian Portuguese are included.

**Debug console** — robot_list shows IDs and locations. robot_spawn_cancel cancels a pending spawn. robot_remove followed by the full GUID targets one robot. DebugSpawnKey in config.json changes F8.

## Alpha validation

The 0.9.0 report records **147 automated checks passed**. Players confirmed following, common map transitions, cargo transfers, separate robot inventories, save-after-sleep persistence and an autonomous shipping trip ending at a moving player. Opening the panel with a controller was observed. End-to-end controller navigation, hats and native gift friendship effects still need playtesting. Dynamic mines and inaccessible routes limit autonomous trips. See the [test record](docs/TESTING.md) for individual pending cases.

## Project

[Roadmap](docs/PUBLIC-ROADMAP.md) · [Changelog](docs/CHANGELOG.md) · [Build and contribute](CONTRIBUTING.md) · [Report bugs or suggest features](https://github.com/JinMoriDann/StardewRobotics/issues/new/choose)

Created by Caio Pariz. Built with SMAPI and Pathoschild's ModBuildConfig for Stardew Valley by ConcernedApe. The image above is the mod's own sprite. Contributions of genuine in-game screenshots and short gameplay clips are welcome.
