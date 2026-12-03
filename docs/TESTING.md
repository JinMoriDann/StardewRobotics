# Validação da F0

1. Confirmar versões da instalação, SDK e pacote. Ler manifesto, catálogos JSON e XML do projeto. Conferir ID, EntryDll, versão mínima do SMAPI, nomes de idiomas e paridade de chaves.
2. Restaurar o projeto e executar build Release. Registrar separadamente qualquer falha de acesso ao NuGet, referência ausente ou erro de compilação.
3. Abrir o ZIP gerado. Conferir DLL do mod, manifesto e ambos os catálogos dentro da pasta do mod. Rejeitar DLLs de terceiros, arquivos de jogo e caminhos absolutos.
4. Extrair em uma pasta temporária de mods. Iniciar StardewModdingAPI.exe com --mods-path apontando para essa pasta. Chegar ao menu e verificar no log o nome e a versão do mod, a mensagem de inicialização no idioma ativo e ausência de erros atribuídos ao mod. Sair sem abrir uma fazenda. Registrar idioma e resultado.
5. Revisar a entrada para confirmar ausência de eventos, gravação, renderização e alterações no mundo. Testes de domínio começam quando houver regras de domínio.

## Execução

Execução no Windows em 03/12/2026, na pasta do projeto.

| Verificação | Resultado observado |
| --- | --- |
| Instalação | Manifesto Steam 413150 localizado. DLL do jogo 1.6.15, SMAPI 4.5.2 e MonoGame 3.8.0.1641 em $env:STARDEW_GAME_PATH. Log de uma sessão anterior identifica o build 24356. |
| Ferramentas | Git 2.47.0.windows.2. SDKs 8.0.300, 9.0.308 e 10.0.202. Runtime e referências .NET 6.0.36 presentes. O inventário de workloads de dotnet --info encontrou restrição de acesso ao gerenciador de serviços. |
| Estrutura e idiomas | XML e JSON analisados com Python. Versões, ID, DLL, framework, pacote, deploy desativado e uso da chave mod.loaded conferidos. Ambos os catálogos têm a mesma chave com textos distintos e preenchidos. |
| Compilação isolada | Roslyn do SDK 10.0.202 compilou ModEntry.cs com C# 10, referências net6.0 locais e StardewModdingAPI.dll 4.5.2. Saída 0 com avisos tratados como erros. Nome do assembly lido da DLL igual a StardewRobotics. |
| Build oficial | dotnet build Release com GamePath explícito falhou no restore com NU1301. O host api.nuget.org não foi resolvido e o pacote não foi localizado no cache padrão. |
| Pacote e execução | Inspeção de ZIP e teste no menu pendentes do build oficial. O log antigo identifica o ambiente e antecede a criação do mod. |
| Revisão da entrada | Apenas consulta a tradução e escreve no log do SMAPI, sem manipular o estado do jogo. |
| Versionamento | git init -b main retornou Permission denied ao criar .git, diretório restrito nesta sessão. Sem histórico ou commit inicial. |
