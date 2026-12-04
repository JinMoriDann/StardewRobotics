# Stardew Robotics 0.9.0 · Experimental alpha

**Build. Customize. Automate.**

FarmBot MK1 follows you, carries 36 stacks, ships selected goods and delivers individual gifts to villagers. Rename it, change Follow/Wait and equip a native hat. Gift delivery is the 0.9.0 addition; workshop construction, crafting and farming automation are future plans.

## Download and install

[Download StardewRobotics.zip](https://github.com/JinMoriDann/StardewRobotics/releases/download/v0.9.0/StardewRobotics.zip). Install [SMAPI](https://smapi.io/), extract into Mods and check `Mods/StardewRobotics/manifest.json`. Launch through SMAPI. Outside on the farm, use F8 or `robot_spawn Lata` in the SMAPI console.

Reference: Stardew Valley PC 1.6.15, SMAPI 4.5.2, Windows, singleplayer. Other platforms, versions and multiplayer remain unvalidated. Back up your saves. GitHub's Source code archives do not install the mod. Guides: [English](../README.md) · [Português brasileiro](../README.pt-BR.md).

## Validation and limitations

- Release build succeeded; 147 full local checks and 93 portable checks passed.
- This build reported two NU1900 warnings because the NuGet vulnerability feed was unavailable. No compiler errors occurred; package vulnerability status was not verified.
- ZIP integrity, manifest version, both locale key sets and all six runtime payload hashes were checked against the existing isolated installation. The seventh file is the MIT license. Game files, dependency DLLs, personal configuration and debug symbols are excluded.
- Pending in-game acceptance: full controller navigation, hat appearance, native gift limits and friendship effects, inventory after a full restart, dynamic mines and inaccessible paths. Native gifting receipts use a controlled callback in the automated suite. See [detailed evidence](TESTING.md).
- Hosted CI is reported independently by GitHub Actions; local test results do not imply a successful hosted run.

SHA-256 of **StardewRobotics.zip**:

```text
5eb213d2c83c5d46eba2724082fc3ade00bfda4f96908f595e316ab7775d56a1
```

## Português brasileiro

Alpha experimental: o FarmBot acompanha, transporta 36 pilhas, envia mercadorias à caixa e entrega presentes. Baixe **StardewRobotics.zip**, extraia em **Mods** e inicie pelo SMAPI. Na fazenda, use **F8**. Faça backup dos saves. Os testes manuais listados acima continuam pendentes; multiplayer e outras plataformas não foram validados.
