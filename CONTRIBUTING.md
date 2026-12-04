# Contributing

Use a feature or fix branch and open a pull request against main. For gameplay changes, first describe scope and observable acceptance criteria in docs/SPECIFICATION.md, design impact in docs/ARCHITECTURE.md and cases in docs/TESTING.md. Keep the domain independent of SMAPI. Review both locales and controller focus. Record actual results, pending cases and the changelog.

## Build locally

Use a licensed PC installation of Stardew Valley 1.6.15, SMAPI 4.5.2 and an SDK with the .NET 6 targeting pack. Set STARDEW_GAME_PATH to the game's installation directory. From the repository root in PowerShell:

~~~powershell
dotnet build src/StardewRobotics -c Release "-p:GamePath=$env:STARDEW_GAME_PATH"
dotnet run --project tests/DomainChecks -c Release "-p:GamePath=$env:STARDEW_GAME_PATH"
dotnet run --project tests/PortableChecks -c Release
~~~

Public CI runs the portable suite on .NET 8. The full suite adds native item integration and requires the game locally.

## Release

Build the matching manifest version and test using an isolated mods profile. Use the ModBuildConfig distribution ZIP from the Release output, add the repository LICENSE as StardewRobotics/LICENSE.txt and name the final archive StardewRobotics.zip. Its seven entries must be the mod DLL, manifest, both locale files, both original sprites and LICENSE.txt. Never include game assemblies, dependency DLLs, debug symbols or local configuration. Test ZIP integrity, inspect the version and compare installed payload hashes. Tag the reviewed main commit with v followed by the version and attach the installable ZIP to a GitHub pre-release. List observed and outstanding manual cases.

## Rights and media

MIT covers original project material, including the robot sprites. Third-party material remains under its own terms. Stardew Valley, its art and game assemblies belong to their respective owners. Dependencies retain their own licenses. Ship only the original mod payload. For screenshots and GIFs, submit genuine gameplay captures you have permission to publish, with alt text, under docs/media/.

The green README button uses the explicit alpha asset URL. GitHub excludes pre-releases from `releases/latest`; switch to `releases/latest/download/StardewRobotics.zip` only after publishing a stable release with that asset. Keep the experimental label until manual acceptance is complete.
