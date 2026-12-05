# Android experimental · 0.12.1

Extraia StardewRobotics-Android.zip na pasta Mods da instalação SMAPI para Android. A pasta StardewRobotics deve conter manifest.json. Instale apenas um pacote por dispositivo. Faça backup do save antes do teste. Android Consolizer e Virtual Keyboard têm versões independentes do SMAPI. Confira a versão do carregador na primeira linha do log.

Toque num robô adjacente para abrir o painel. Na aba Inventário, alterne Pilha/Unidade antes de tocar no item. As missões usam os botões do painel. Controle e teclado mantêm os atalhos existentes. Em compilação Android Debug, ShowMobileSpawnButton=true no config.json habilita o botão + Bot do anfitrião.

## Build and validation

Desktop targets .NET 6 and SMAPI 4.5.2. Android targets .NET 8 and the NRTnarathip SMAPI 4.3.2 API. The 4.3.2.1 distribution contains StardewModdingAPI assembly version 4.3.2.0 and references StardewValley 1.6.15.24354. Fork release 4.3.2.5 and the version actually installed on a phone are separate facts.

Build with dotnet build src/StardewRobotics -c Release passing GamePath for the installed desktop development dependencies. For Android also pass AndroidSmapiPath pointing to the fork DLLs and StardewValley.dll, a separate OutputPath and IntermediateOutputPath. Use Debug for the optional spawn button. The release does not bundle SMAPI or game assemblies.

The experimental package was compiled with real fork SMAPI assemblies and a desktop 1.6.15 game reference locally adapted to the Android assembly identity. Mobile game methods, MonoGame input, Harmony patches, virtual keyboard, safe areas and save/load still require on-device verification. Desktop regression checks cannot establish mobile ABI compatibility. Record device, game and SMAPI versions and the first exception in the log if loading or interaction fails.

Upstream: https://github.com/NRTnarathip/SMAPI-Android-1.6/releases
