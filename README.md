<div align="center">

# Stardew Robotics

<img src="src/StardewRobotics/assets/farmbot-mk1.png" width="96" alt="FarmBot MK1 — the mod's original robot sprite">

**Build. Customize. Automate.**

![Version](https://img.shields.io/badge/version-0.9.0-blue)
![Experimental alpha](https://img.shields.io/badge/status-experimental_alpha-orange)
[![MIT license](https://img.shields.io/badge/license-MIT-green)](LICENSE)

[![Download Stardew Robotics](https://img.shields.io/badge/Download-StardewRobotics.zip-2ea44f?style=for-the-badge&logo=github)](https://github.com/JinMoriDann/StardewRobotics/releases/download/v0.9.0/StardewRobotics.zip)

[Português brasileiro](README.pt-BR.md) · [Release notes](https://github.com/JinMoriDann/StardewRobotics/releases/tag/v0.9.0) · [Report a bug](https://github.com/JinMoriDann/StardewRobotics/issues/new/choose)

</div>

Bring a little robotic companionship to farm life. Your **FarmBot MK1** follows you, carries a second backpack, takes selected goods to the shipping bin and delivers gifts to villagers.

**0.9.0 is an experimental, singleplayer alpha.** Back up your saves before trying it. Farming automation, a robotics workshop and crafting progression are future plans; spawning currently uses a debug key or console command.

## Requirements

| Requirement | Reference setup |
| --- | --- |
| Stardew Valley | PC, version 1.6.15 |
| SMAPI | 4.5.2 or newer; [install SMAPI](https://smapi.io/) |
| Play mode | Singleplayer; multiplayer is unvalidated |
| Other mods | No additional mod dependency |

The local evidence uses Windows. Linux, macOS and other game/SMAPI versions remain unvalidated. Players do not need a compiler or the source code.

## Install in four steps

1. Install [SMAPI](https://smapi.io/): extract its download, run the installer for your system and follow its instructions.
2. Download **StardewRobotics.zip** with the green button above, or from the release's **Assets**. GitHub's separate **Source code** downloads are for development.
3. Extract the ZIP into the game's **Mods** folder. The result must be `Mods/StardewRobotics/manifest.json`, alongside `StardewRobotics.dll`. Avoid an extra nested folder.
4. Start the game through **SMAPI** and load your backed-up save.

For updates, close the game and replace the mod's files. Keep a copy of your saves and any customized `config.json`. Before uninstalling, recover the items and hats from your robots and back up your save.

## Meet your FarmBot

Outside on the farm, press **F8** or enter `robot_spawn Lata` in the SMAPI console. Right-click the robot's feet or face it and press **A** on a controller. Switch tabs with **LB/RB**, **Tab** or the tab headings. Navigate with the D-pad, stick or arrow keys; **B/Esc** goes back.

| Panel | What you can do |
| --- | --- |
| Inventory | Carry 36 stacks per robot. Transfer a stack with A, Enter or left click; one item with X, Space or right click. |
| Sale | Select cargo stacks, review the estimate and confirm. The robot deposits them in the farm shipping bin, then returns. Payment happens overnight. |
| Settings | Rename, switch Follow/Wait and equip a native hat. Dismantle only an empty, unequipped robot with no active mission. |
| Gifts | Choose a known villager and a cargo stack, then confirm delivery of one item. The robot seeks the recipient and returns after handoff. Cancellation is available during the trip. |

Robots avoid obstacles, cross supported map transitions and yield after brief sustained contact. Names, equipment and cargo are stored per save. English and Brazilian Portuguese are included.

`robot_list` shows IDs and locations; `robot_spawn_cancel` cancels a queued spawn. `robot_remove` followed by the full GUID targets a robot. Change `DebugSpawnKey` in `config.json` to replace F8, then restart the game.

## Tested and pending

**147 full local checks and 93 portable checks passed.** Earlier gameplay evidence covers following, common map transitions, cargo transfers, separate inventories, persistence after sleeping and a shipping trip returning to a moving player. Opening the panel with a controller was observed.

Still pending: a full physical-controller walkthrough, hat appearance, native gifting friendship effects and limits, inventory after a full game restart, and dynamic mines/inaccessible routes. Automated checks do not replace these playtests. See [test evidence](docs/TESTING.md) and [0.9.0 notes](docs/RELEASE-0.9.0.md).

## Explore the project

[Public roadmap](docs/PUBLIC-ROADMAP.md) · [Changelog](docs/CHANGELOG.md) · [Build and contribute](CONTRIBUTING.md) · [Nexus listing kit](docs/NEXUS.md) · [Security](SECURITY.md) · [Community guidelines](CODE_OF_CONDUCT.md)

Created by **Caio Pariz / JinMoriDann**. The header uses the mod's real sprite. No gameplay screenshots or GIFs are published yet; [genuine, privacy-safe captures](docs/media/README.md) are welcome.

Original project material is distributed under [MIT](LICENSE). Stardew Valley belongs to ConcernedApe and its respective rights holders. SMAPI and ModBuildConfig are independent projects; their dependencies and game files are not included in this download.
