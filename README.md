<div align="center">

<img src="src/StardewRobotics/assets/farmbot-mk1.png" alt="FarmBot MK1" width="96" />

# Stardew Robotics

### Build. Customize. Automate.

**Meet your new farming companion.**

[![Release](https://img.shields.io/badge/alpha-v0.13.0-E6A23C?style=flat-square)](https://github.com/JinMoriDann/StardewRobotics/releases/tag/v0.13.0)
[![SMAPI](https://img.shields.io/badge/SMAPI-4.5.2%2B-5B8C5A?style=flat-square)](https://smapi.io/)
[![Stardew Valley](https://img.shields.io/badge/Stardew%20Valley-1.6.15-8B5E3C?style=flat-square)](https://www.stardewvalley.net/)
[![License](https://img.shields.io/github/license/JinMoriDann/StardewRobotics?style=flat-square&color=5B8C5A)](LICENSE)
[![Issues](https://img.shields.io/github/issues/JinMoriDann/StardewRobotics?style=flat-square)](https://github.com/JinMoriDann/StardewRobotics/issues)
[![Downloads](https://img.shields.io/github/downloads/JinMoriDann/StardewRobotics/total?style=flat-square&color=4C91BF)](https://github.com/JinMoriDann/StardewRobotics/releases)

**[Download the mod](https://github.com/JinMoriDann/StardewRobotics/releases/tag/v0.13.0) · [Roadmap](docs/PUBLIC-ROADMAP.md) · [Report an issue](https://github.com/JinMoriDann/StardewRobotics/issues/new/choose) · [Português brasileiro](README.pt-BR.md)**

</div>

---

## 🌱 A little help goes a long way

Stardew Robotics brings programmable-in-spirit robotic companions to Stardew Valley. Meet **FarmBot MK1**: a little robot that follows you, carries your belongings and runs errands while you tend to your farm.

Start by restoring an abandoned workshop with Robin, then build your own fleet — one FarmBot at a time.

> [!IMPORTANT]
> **Experimental alpha:** the current release is intended for single-player saves. Android support is experimental. Back up your save before installing or updating.

## 🤖 What can your FarmBot do?

| Capability | Description |
| :--- | :--- |
| 🧭 Companion | Follow you between supported maps or wait where you leave it. |
| 🎒 Mobile inventory | Carry 36 stacks per robot; transfer whole stacks or individual items. |
| 📦 Shipping | Send selected goods to the shipping bin. |
| 🎁 Gifts | Deliver a selected gift to a villager. |
| 🗃️ Chest logistics | Deposit or withdraw items at registered chests. |
| 🛒 Shopping | Purchase selected goods at supported shops, within a budget. |
| 🌾 Collection | Pick up nearby dropped items for 5 coal per robot per day; pauses during missions. |
| 🎩 Customization | Give each robot a name and equip hats. |
| 🛠️ Workshop | Discover, restore and assemble additional FarmBots. |

## ⬇️ Download & install

| Platform | Download | Requirements |
| :--- | :--- | :--- |
| 🖥️ Desktop | [Desktop ZIP](https://github.com/JinMoriDann/StardewRobotics/releases/download/v0.13.0/StardewRobotics-Desktop.zip) | Stardew Valley 1.6.15 · [SMAPI](https://smapi.io/) 4.5.2+ |
| 📱 Android (experimental) | [Android ZIP](https://github.com/JinMoriDann/StardewRobotics/releases/download/v0.13.0/StardewRobotics-Android.zip) | Stardew Valley 1.6.15 · [NRTnarathip's SMAPI Android](https://github.com/NRTnarathip/SMAPI-Android-1.6/releases) API 4.3.2+ |

1. Back up your save and install the appropriate SMAPI loader.
2. Download **one** ZIP for your device, not GitHub's source-code archive.
3. Extract it into your SMAPI `Mods` folder.
4. Confirm that `Mods/StardewRobotics/manifest.json` exists.
5. Launch through SMAPI and load a single-player save.

When upgrading, keep a copy of your existing `config.json`. On Android, check the SMAPI version in its log: Android Consolizer and Virtual Keyboard have independent version numbers. See [Android setup and limitations](docs/ANDROID.md).

## 🏡 Your robotics workshop

<table>
<tr>
<td align="center" width="50%"><img src="src/StardewRobotics/assets/workshop-abandoned.png" alt="Abandoned shed sprite" width="150" /><br/><b>Before · Abandoned shed</b></td>
<td align="center" width="50%"><img src="src/StardewRobotics/assets/workshop.png" alt="Restored workshop sprite" width="150" /><br/><b>After · Robotics workshop</b></td>
</tr>
</table>

1. Explore near the farmhouse and interact with the abandoned shed to discover it.
2. Visit Robin at the Carpenter's Shop and select the workshop repair.
3. Bring **500g, 50 wood and 25 stone**.
4. Return the next day, enter the restored workshop and activate the inactive FarmBot MK1 for free.
5. Assemble additional robots at the workbench.

| Assembly recipe · FarmBot MK1 | Quantity |
| :--- | ---: |
| Wood | 20 |
| Stone | 10 |
| Copper bar | 2 |
| Coal | 5 |

## 🎮 Using your robot

Right-click a nearby robot, face it and press **A** on a controller, or tap it on Android.

| Tab | What it does |
| :--- | :--- |
| **Inventory** | Manage the robot's 36 slots. On Android, select Stack or Single before transferring. |
| **Missions** | Send goods, deliver gifts, move chest items and shop. |
| **Settings** | Rename, switch Follow/Wait, equip hats and toggle automatic collection. |

## 🗺️ Roadmap

| Stage | Direction |
| :--- | :--- |
| 1 · Robot Companion | Stabilize movement, missions, controls and persistence. |
| 2 · Robotics Workshop | Basic workshop and assembly are implemented; manual validation continues. |
| 3 · Modular Robotics | Storage, motors, processors, batteries and upgrades. |
| 4 · Intelligent Companions | Gathering, mining, defense and more autonomous missions. |
| 5 · Autonomous Farming | Work areas, fleet management and automated logistics. |
| Long-term · Industrial Expansion | Factories, power networks, sensors, PLCs and SCADA. |

These are planned directions, not release commitments. Follow the [public roadmap](docs/PUBLIC-ROADMAP.md) and [open issues](https://github.com/JinMoriDann/StardewRobotics/issues) for progress.

## 🧪 Development status

Simultaneous map crossings, bridge and mine navigation, full save/reload scenarios and mobile input still require manual verification. Multiplayer is not validated.

- [Changelog](docs/CHANGELOG.md) · [Test evidence](docs/TESTING.md) · [Architecture](docs/ARCHITECTURE.md)
- [Contributing guide](CONTRIBUTING.md) · [Security policy](SECURITY.md) · [Code of conduct](CODE_OF_CONDUCT.md)

Found a bug or have an idea? [Open an issue](https://github.com/JinMoriDann/StardewRobotics/issues/new/choose) with your game and SMAPI versions, reproduction steps and relevant logs. Contributions are welcome through pull requests.

## 📜 License

Released under the [MIT License](LICENSE). Stardew Robotics is an independent fan-made mod and is not affiliated with Stardew Valley or ConcernedApe.

---

<div align="center">

**Built for farmers. Powered by curiosity.** 🌱🤖

If you enjoy the project, consider giving it a ⭐ on GitHub.

</div>
