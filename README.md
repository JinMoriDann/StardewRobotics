# Stardew Robotics

Mod de automação para Stardew Valley. Esta primeira versão contém o ponto de entrada SMAPI e uma mensagem localizada de inicialização. O projeto está na F0. Os robôs jogáveis começam na F1.

## Compilar no Windows

Use um SDK .NET com suporte ao alvo net6.0, os assemblies de referência do .NET 6, Stardew Valley para PC e SMAPI instalados na mesma pasta. O projeto adota Stardew Valley 1.6.15 e SMAPI 4.5.2 como base local. O NuGet precisa fornecer Pathoschild.Stardew.ModBuildConfig 4.4.0 durante a primeira restauração.

Na raiz do workspace, execute em PowerShell:

```powershell
$project = '.\src\StardewRobotics\StardewRobotics.csproj'
$game = $env:STARDEW_GAME_PATH
dotnet restore $project "-p:GamePath=$game"
dotnet build $project -c Release --no-restore "-p:GamePath=$game"
```

Em outro computador, ajuste a variável ao diretório que contém StardewModdingAPI.exe. O pacote oficial resolve as referências do jogo, SMAPI e MonoGame. O build mantém o deploy automático desativado e solicita um ZIP em src/StardewRobotics/bin. Antes de testar, confira o conteúdo conforme [TESTING.md](docs/TESTING.md).

Para testar em um perfil de mods isolado, extraia o ZIP gerado e inicie o SMAPI a partir da pasta do jogo:

```powershell
$testMods = Join-Path $PWD ('.local\smoke-' + [guid]::NewGuid())
$zip = Get-ChildItem .\src\StardewRobotics\bin -Recurse -Filter '*.zip' |
    Sort-Object LastWriteTime -Descending | Select-Object -First 1
Expand-Archive -LiteralPath $zip.FullName -DestinationPath $testMods
Push-Location $game
try { & '.\StardewModdingAPI.exe' --mods-path $testMods } finally { Pop-Location }
```

Ao chegar ao menu, confira a mensagem de inicialização em `%APPDATA%\StardewValley\ErrorLogs\SMAPI-latest.txt`. O ID escolhido é `CaioPariz.StardewRobotics`. Mantenha-o estável após publicação.

## Versionamento

O projeto inclui .gitignore para saídas de compilação e arquivos locais. Para criar o histórico inicial em uma sessão que possa gravar em .git:

```powershell
git init -b main
git add .gitignore AGENTS.md README.md docs src
git diff --cached --stat
git commit -m "Configura infraestrutura inicial do Stardew Robotics"
```

## Documentos do projeto

- [AGENTS.md](AGENTS.md) e [CONSTITUTION.md](docs/CONSTITUTION.md) orientam manutenção e decisões de design.
- [SPECIFICATION.md](docs/SPECIFICATION.md) define escopo e aceite. [ARCHITECTURE.md](docs/ARCHITECTURE.md) descreve responsabilidades.
- [ROADMAP.md](docs/ROADMAP.md) apresenta F0–F9. [TASKS.md](docs/TASKS.md) registra o andamento.
- [TESTING.md](docs/TESTING.md) registra o ambiente, os testes e os bloqueios da primeira execução. [CHANGELOG.md](docs/CHANGELOG.md) registra alterações.

## Referências consultadas antes da escolha das versões

- [Guia de criação de mods e alvo .NET 6](https://stardewvalleywiki.com/Modding:Modder_Guide/Get_Started)
- [SMAPI e compatibilidade](https://smapi.io/)
- [Versão publicada do ModBuildConfig](https://www.nuget.org/packages/Pathoschild.Stardew.ModBuildConfig/4.4.0)
- [Configuração do build, caminho do jogo e empacotamento](https://github.com/Pathoschild/SMAPI/blob/develop/docs/technical/mod-package.md)
- [Catálogos de tradução e código pt](https://stardewvalleywiki.com/Modding:Translations)
