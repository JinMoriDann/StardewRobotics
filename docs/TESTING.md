# Testes e evidências

## Validação conjunta F3/F4/F5 — 0.5.0

Reabra o jogo com o perfil isolado. A partir da raiz do projeto:

```powershell
$mods = (Resolve-Path '.local\Mods-Robotics-Test').Path
Push-Location $env:STARDEW_GAME_PATH
try { & '.\StardewModdingAPI.exe' --mods-path "$mods" } finally { Pop-Location }
```

1. Confira versão 0.5.0 no console e carregue um save de teste anterior com dois robôs. Anote os GUIDs de A e B via robot_list. Clique com o direito em A. Confira nome, modelo, bateria, 36 slots e a mochila. Abra B e confira sua carga independente.
2. Deposite em A uma ferramenta e uma pilha de produto de qualidade conhecida. Clique esquerdo transfere a pilha disponível; direito transfere uma unidade. Retire uma unidade. Confira contagem total, qualidade e características da ferramenta. Encha os 36 slots e repita com pilha compatível quase cheia. O excedente deve ficar na mochila. Repita a retirada com mochila cheia.
3. Feche o menu logo após um clique direito, reabra e confira os dois saldos. Cada clique conclui a transferência entre slots. Com carga em A, tente robot_remove e a confirmação de robot_remove_nearest. Ambos devem recusar.
4. Alterne A para Aguardando e anote o tile. Saia e volte, mantendo B em Seguindo. A deve estar no mapa original com sua carga. Reative A e atravesse cidade, floresta, praia, montanha, um interior e dois andares da mina. Confira GUIDs distintos, tiles livres e acesso à carga por clique direito; inclua transições rápidas e destino lotado do roteiro F3 abaixo.
5. Salve dormindo com A aguardando e B seguindo. Feche o jogo, reabra e confira identidade, carga e modo. Alterne entre fazendas de teste na mesma sessão. Confira também em inglês. Ao esvaziar A numa fazenda de teste, a remoção explícita deve voltar a funcionar.

**Executado nesta entrega:** build Release do mod com zero erros e avisos; 73 verificações aprovadas. O projeto de testes emitiu NETSDK1138 pelo alvo .NET 6. Testes de carga usaram Item, Inventory e o dicionário nativo de inventários da equipe; o teste sem janela inicializou apenas esse dicionário e dados mínimos de item. Foram exercitados pilha inteira e parcial, capacidade, sobra na origem, metadados, propriedade orderData, referência de ferramenta, falha de serialização, rollback de inserção, proteção de remoção, persistência XML de Item[] e modo salvo. As seis entradas do ZIP foram verificadas; config.json comparado byte a byte antes e depois da instalação.

**Pendentes:** validação visual, uso real do menu/controle, salvar e reabrir o jogo com carga e modos, mapas/andares e demais cenários manuais anteriores sem evidência. O round trip de Item[] não equivale ao ciclo completo de salvar o jogo.

## Validação manual da F3 — 0.4.0

1. Feche o jogo. Na raiz do projeto execute em PowerShell:

   ```powershell
   $mods = (Resolve-Path '.local\Mods-Robotics-Test').Path
   Push-Location $env:STARDEW_GAME_PATH
   try { & '.\StardewModdingAPI.exe' --mods-path "$mods" } finally { Pop-Location }
   ```

2. Confirme a versão no console. Abra um save de teste da 0.3.0 com dois robôs e anote nomes e GUIDs via robot_list. Faça o trajeto fazenda → casa → cidade → floresta → praia → montanha, passando pelas conexões normais. Em cada chegada, confira tiles distintos, lista, clique direito e retomada do movimento quando afastar mais de três tiles.
3. Entre na mina, desça dois andares, suba pelo elevador e saia. Compare os GUIDs e os identificadores dos andares. Repita duas transições rápidas. Conte os robôs antes e depois.
4. Em uma entrada apertada, deixe vagas para apenas parte da frota. Veja as posições com robot_list. Afaste-se para abrir espaço ou atravesse outra porta; os restantes devem se reunir ao jogador. Feche o dia, reinicie e confira identidade, bateria e localização no novo carregamento.
5. Em mapa diferente da fazenda, execute robot_remove_nearest. A prévia deve manter a contagem. Teste um GUID errado e depois uma nova prévia seguida de robot_remove_nearest confirm <GUID> para um robô de teste. Verifique a remoção apenas do alvo. A mais de três tiles deve faltar candidato. Para remoção por GUID fora do mapa, use um robô pendente listado na origem.
6. Registre mapas, andares, configuração da frota, GUIDs, colisões observadas e eventuais erros do SMAPI. Comparar desempenho com 1 e 5 seguidores em mina e cidade.

Executados: build Release do mod com 0 avisos e 0 erros; 55 verificações automatizadas passaram (43 regressões, 12 de F3). O projeto de testes emitiu NETSDK1138 pelo alvo .NET 6. As seis entradas do ZIP foram conferidas e comparadas com a instalação isolada. A execução interativa dos casos F3 e a medição de FPS real estão pendentes.

## Validar a F2 no jogo — 0.3.0

1. Feche o jogo. Na raiz do projeto execute em PowerShell:

   ```powershell
   $mods = (Resolve-Path '.local\Mods-Robotics-Test').Path
   Push-Location $env:STARDEW_GAME_PATH
   try { & '.\StardewModdingAPI.exe' --mods-path "$mods" } finally { Pop-Location }
   ```

2. Confira 0.3.0 no console. Abra seu save de teste da 0.2.2. Confira GUID, nome e posição ao carregar. Use F8 ou robot_spawn Lata se precisar de outro companheiro.
3. Em terreno livre, pare a até 3 tiles de distância Manhattan de um robô parado. Afaste-se até 4. Ele deve começar a andar, aproximar-se até 1 tile e parar. Ande e corra em quatro direções, vire esquinas e pare de repente. Observe orientação, passada e estabilidade da câmera.
4. Percorra uma cerca com uma abertura, uma árvore e uma construção. Feche o corredor com um objeto enquanto o robô se aproxima. Observe a parada ou recuo e o desvio; desobstrua a passagem e confirme que retoma por um tile livre. Teste também uma região completamente cercada.
5. Repita por 60 segundos com um e cinco robôs. Faça-os entrar numa passagem estreita. Confira que não ocupam o mesmo tile e observe eventuais engasgos. Quando os quatro lados imediatos estão ocupados, os demais podem aguardar no segundo anel. Anote FPS, quantidade de robôs e local em que ocorrer eventual travamento.
6. Ao passar ao seu lado, clique com o botão direito nos pés do robô. Compare nome e GUID com o log de criação. Abra um menu, feche e continue andando. Entre em casa e volte; o robô só se desloca no exterior da fazenda. Teste remoção pelo GUID durante o acompanhamento.
7. Durma e reabra o save. Confira GUID e último tile concluído. Repita o teste A/B da F1 separadamente. Registre resultados e erros do SMAPI antes do aceite da F2.

### Verificações executadas

Build Release do mod com zero avisos e erros. Passaram 43 verificações (28 anteriores e 15 da F2). O projeto de testes emitiu NETSDK1138 pelo alvo net6.0. A suíte verificou 30/60 Hz, histerese, quatro orientações, recuperação de corredor, recuo gradual, save no meio de um passo e oito robôs sem compartilhar origem ou destino. O cenário de oito robôs atingiu o teto de 64 expansões em um tick. O ZIP contém seis arquivos; o quadro frontal parado é idêntico ao sprite 0.2.2. Perfil isolado conferido e config.json preservado.

Tempos do domínio em Release, com 3.600 ticks simulados por cenário, grade 64 × 32 e alvo móvel. A coluna de barreira usa um muro que separa o alvo dos robôs. A medição interativa de FPS, colisões com o mapa real e custo da consulta SMAPI continua pendente.

| Robôs | Livre p95 / máximo (ms) | Com barreira p95 / máximo (ms) |
| --- | --- | --- |
| 0 | 0,0001 / 0,0043 | 0,0001 / 0,0736 |
| 1 | 0,0002 / 0,0756 | 0,0059 / 0,0230 |
| 5 | 0,0012 / 0,0390 | 0,0205 / 3,9364 |

## Matriz histórica anterior às evidências adicionais da F1 — versão 0.2.2

**Evidência manual recebida:** o responsável viu os robôs serem criados e renderizados dentro do jogo. O relato confirma esses dois comportamentos. Método de criação, atributos, interação e persistência precisam de evidência própria.

Use o comando de inicialização no [roteiro manual da F1](#roteiro-manual-da-f1). O perfil isola os mods e usa os saves habituais. Escolha duas fazendas de teste. Para cada linha abaixo, anote versão, farm, idioma, resultado e ID ou trecho do log pertinente.

| Critério | Situação manual | Procedimento e resultado esperado |
| --- | --- | --- |
| F1-01 e F1-03, criação e renderização | Confirmadas visualmente | Registrar como evidência parcial destes critérios. |
| F1-01, identificação e entradas | Pendente | Na fazenda A, crie Lata pelo console e outro MK1 por F8. Confira um GUID distinto por comando, nomes e tiles. |
| F1-02, posicionamento | Pendente | Teste título, interior, água, obstáculos, tiles ocupados e oito vizinhos bloqueados. Compare a quantidade antes e depois. Com uma vaga, somente ela pode receber o robô. |
| F1-03 e F1-06, interação e idiomas | Pendente | Clique direito ao lado, longe e em tile vazio. Confira modelo, GUID, nome, posição e 100% no diálogo adjacente em português e inglês. Volte da casa e confira a posição. |
| F1-04, remoção | Pendente | Tente ID inválido, ausente e válido. Apenas o GUID existente escolhido deve desaparecer. |
| F1-05, persistência e isolamento | Pendente | Salve A dormindo. Abra B na mesma sessão; o ID de A deve estar ausente. Crie e salve um robô em B. Reabra A, confira os campos, remova o robô e salve. Confira a remoção em A e a presença do robô de B em B. |
| Fila e atalho da 0.2.2 | Pendente | Reproduza foco → menu → livre, cancelamento e expiração em 60 s, conforme o roteiro ao final. Confira uma única criação no caso válido e nenhuma após cancelar ou expirar. Teste a troca de DebugSpawnKey e reinicie o perfil. |
| F1-06, proteções | Pendente em jogo | Em cópia descartável, verificar que dados de esquema desconhecido permanecem intactos ao salvar. Em sessão cooperativa de teste, confirmar recusa de spawn e remoção. Registrar erro ou diagnóstico esperado. |

O mod 0.2.2 foi recompilado em Release nesta revisão com zero erros e avisos. As 28 verificações automatizadas existentes passaram; o executável de testes emitiu NETSDK1138 pelo alvo .NET 6. As cinco entradas do ZIP foram verificadas e comparadas com o perfil isolado, preservando config.json. O resultado automatizado é evidência separada do aceite no jogo.

## Validação planejada da F2

Automatizar mapas pequenos com cerca em U, corredor fechado/reaberto, alvo móvel e dois robôs disputando um tile. Com relógio simulado, verificar histerese (1/3 tiles), parada sem oscilação, avanço independente do FPS, revalidação antes do passo, teto coletivo de expansões e espera progressiva. Um jogador parado em alcance durante 300 ticks não deve provocar nova busca. Remover um robô ou descarregar o save deve limpar rotas e reservas.

No jogo, seguir o contrato F2-01 a F2-06. Caminhar e correr em quatro direções, bloquear uma passagem em uso e reabri-la. Conferir animação, ausência de sobreposição e retomada. Comparar trajetos de 60 segundos com zero, um e cinco robôs nas mesmas condições; registrar expansões por tick, tempo p95 e máximo do processamento do mod, FPS e travamentos percebidos. Registrar valores medidos e ajustar os orçamentos propostos antes do aceite. Resultados do domínio no início deste documento. Validação dentro do jogo pendente.

## Histórico da validação da F0

1. Confirmar versões da instalação, SDK e pacote. Ler manifesto, catálogos JSON e XML do projeto. Conferir ID, EntryDll, versão mínima do SMAPI, nomes de idiomas e paridade de chaves.
2. Restaurar o projeto e executar build Release. Registrar separadamente qualquer falha de acesso ao NuGet, referência ausente ou erro de compilação.
3. Abrir o ZIP gerado. Conferir DLL do mod, manifesto e ambos os catálogos dentro da pasta do mod. Rejeitar DLLs de terceiros, arquivos de jogo e caminhos absolutos.
4. Extrair em uma pasta temporária de mods. Iniciar StardewModdingAPI.exe com --mods-path apontando para essa pasta. Chegar ao menu e verificar no log o nome e a versão do mod, a mensagem de inicialização no idioma ativo e ausência de erros atribuídos ao mod. Sair sem abrir uma fazenda. Registrar idioma e resultado.
5. Revisar a entrada para confirmar ausência de eventos, gravação, renderização e alterações no mundo. Testes de domínio começam quando houver regras de domínio.

## Primeira execução da F0 (histórico)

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

## Aceite manual posterior da F0 em 03/12/2026

O responsável confirmou restore, build Release, ZIP com DLL, manifesto e traduções, Git inicializado no commit 7fc30c7 e carregamento em Stardew Valley 1.6.15 com SMAPI 4.5.2. O log registrou `[Stardew Robotics] Stardew Robotics initialized.` sem erro atribuído ao mod. As pendências da primeira execução foram encerradas.

## Plano da F1

Testar criação, identidade, remoção e validação do esquema fora do jogo. Inspecionar ZIP e paridade das traduções. Em Mods-Robotics-Test, testar os comandos no título, dentro de casa e na fazenda, vizinhança cheia, dois robôs, interação nos dois idiomas, remoção por ID e alternância A/B/A após salvar.

## Execução da F1 — 03/12/2026

O build Release de StardewRobotics 0.2.0 terminou com 0 avisos e 0 erros usando o restore já disponível. Na sessão restrita foi necessário informar também `-p:_SteamLibraryPath=$env:STEAM_LIBRARY`, pois a descoberta automática da Steam tentou ler uma chave do Registro sem permissão.

Os nove testes de domínio passaram. Cobrem direção e atributos iniciais, ocupação, oito vizinhos bloqueados, serialização com Newtonsoft.Json do SMAPI, isolamento entre instâncias, remoção por GUID, esquema inválido, coordenada ausente, duplicidade e nome. O executável de testes recebeu NETSDK1138 pelo alvo .NET 6. Comando na raiz:

```powershell
dotnet run --project tests/DomainChecks -c Release "-p:GamePath=$env:STARDEW_GAME_PATH"
```

O ZIP passou no teste de integridade e na comparação byte a byte da DLL, manifesto, dois catálogos e sprite com as entradas esperadas. Foram conferidas as 14 chaves e seus marcadores nos dois idiomas, versão 0.2.0 e transparência do PNG 16 × 24. O conteúdo extraído em `.local/Mods-Robotics-Test` foi comparado com o ZIP. SHA-256 do pacote: `07da342d34e322881785e28c640813b179aafaba8b9fe23f5583f63afac4b022`.

## Roteiro manual da F1

1. Feche qualquer instância anterior do jogo. O perfil isolado de **mods** usa os saves habituais do jogo. Escolha duas fazendas de teste, A e B, para poder dormir e salvar. Na raiz do projeto, abra o SMAPI com a pasta preparada:

   ```powershell
   $mods = (Resolve-Path '.local\Mods-Robotics-Test').Path
   Push-Location $env:STARDEW_GAME_PATH
   try { & '.\StardewModdingAPI.exe' --mods-path "$mods" } finally { Pop-Location }
   ```

   Para preparar o perfil em outro checkout, execute antes `Expand-Archive -LiteralPath '.\src\StardewRobotics\bin\Release\net6.0\StardewRobotics 0.2.2.zip' -DestinationPath '.local\Mods-Robotics-Test' -Force` após o build Release.

2. No console confira Stardew Robotics 0.2.2 e a pasta de mods indicada. No título, tente `robot_spawn`; deve orientar a abrir a fazenda. Carregue A em singleplayer. Tente de dentro da casa e confira a recusa.
3. Saia para um terreno livre da fazenda. No console execute `robot_spawn Lata`, depois `robot_spawn`. Copie os dois GUIDs do log. Verifique nomes, tiles distintos e a preferência pelo tile à frente quando livre. Caminhe para deslocar a câmera, entre na casa e volte. Os robôs devem permanecer nos tiles originais, visíveis somente no exterior da fazenda.
4. Fique ao lado de Lata e clique com o botão direito no tile dos pés. Confira nome, modelo FarmBot MK1, bateria 100%, tile e ID. Tente novamente a mais de um tile de distância e depois clique em um tile vazio. Nenhum diálogo do mod deve abrir nesses dois casos.
5. Numa área de teste, deixe os oito tiles ao redor do jogador ocupados (por exemplo, com pisos arados ou objetos). Digite `robot_spawn`. Espere a mensagem de falta de espaço. Com apenas um vizinho livre, repita e confira a posição no log. Remova esse robô adicional usando seu ID.
6. Tente `robot_remove` sem argumento e com `abc`. Os dois primeiros robôs devem continuar presentes. Remova o segundo com `robot_remove <GUID>`, substituindo o marcador pelo ID copiado, sem os sinais angulares. Repita o comando e confira a mensagem de ID ausente.
7. Durma em A, espere a confirmação de salvamento e volte ao título. Carregue B no mesmo processo. Confira a ausência de Lata e tente remover o GUID de A. Crie `robot_spawn Beto` em B e salve dormindo. Volte a A e confirme apenas Lata com o GUID, tile e bateria anteriores. Remova Lata, salve e recarregue A. Depois volte a B e confirme que Beto permanece.
8. Repita a inspeção de Beto em português e inglês, selecionando o idioma no título antes de abrir a fazenda. Confira mensagens do console e rótulos do diálogo. Ao final, verifique em `%APPDATA%\StardewValley\ErrorLogs\SMAPI-latest.txt` se houve erro atribuído ao mod.

**Status:** testes interativos da F1 aguardam execução pelo jogador. Registrar idioma, save, resultado e eventual trecho do log antes do aceite.

## F1 — correção do spawn 0.2.1

Plano de regressão: simular perda e retorno de foco, pausa, menu, diálogo, evento, sessão indisponível, multiplayer e mapa incorreto. Exercitar os testes existentes de ocupação. Repetir robot_spawn Lata no console de uma fazenda real e verificar se cada pedido gera um único ID.

### Evidências e reteste da versão 0.2.1

O log da 0.2.0 confirmou singleplayer às 17:07:09, uma tentativa antes do warp e duas recusas após “Warping to Farm” (17:07:28). A versão anterior emitia uma mensagem conjunta. O log histórico não contém os valores que permitiriam atribuir essas recusas a uma condição específica. Na DLL instalada do SMAPI 4.5.2, IsPlayerFree consulta mundo, localização, menu, diálogo e evento/festival. Foco e pausa são avaliados separadamente na correção.

Build Release do mod concluído com zero avisos e erros. Passaram 16 verificações de domínio, incluindo sete de regressão da política de spawn. O projeto de testes emitiu o aviso NETSDK1138 pelo alvo .NET 6. O ZIP passou na inspeção de integridade e a instalação em .local/Mods-Robotics-Test foi comparada byte a byte com as cinco entradas esperadas. SHA-256: bcbedb939ef387f59f0434c82610dced74745010bcfc5e462bc1fb3b444a8bbb.

1. Iniciar o perfil isolado conforme o roteiro acima e conferir a versão 0.2.1 no console. Abrir um save singleplayer e sair no exterior da fazenda, com ao menos um tile vizinho livre.
2. Digitar robot_spawn Lata uma vez no console, voltar ao jogo e conferir uma única criação e seu ID. O log INFO robot_spawn [console] identifica o primeiro bloqueio ou none. Se houver espera, [tick] informa o resultado ao retomar. As linhas DEBUG no SMAPI-latest.txt trazem o valor de cada condição, inclusive o nome do mapa e a classe do menu.
3. Repetir dentro da casa (farm), com inventário aberto na fazenda (menu após refocar) e com os oito vizinhos ocupados (mensagem de falta de espaço). Conferir ausência de novas entidades nesses casos. Uma solicitação pendente deve ser descartada ao trocar de mapa, encerrar o dia ou sair do save.
4. Repetir o teste de persistência e isolamento A/B do roteiro F1. A reprodução interativa e o aceite continuam pendentes.

## F1 — fila de criação 0.2.2

Evidência manual da 0.2.1: no exterior Farm em singleplayer, mundo e sessão prontos. O pedido passou de focus a menu ao refocar. GameMenu estava ativo, IsPlayerFree era falso e diálogo, evento e pausa eram falsos. O pedido foi descartado. Testar a sequência foco → menu → livre, repetição de ticks, vencimento no limite, cancelamento explícito, isolamento e revalidação de ocupação.

### Resultado automatizado e reteste no jogo

Build Release 0.2.2 com zero avisos e erros. As 28 verificações passaram, incluindo a sequência completa foco → menu → livre, consumo único, recusa de duplicatas, limite de 60 segundos, cancelamento e ocupação no momento da execução. O executável de testes emitiu NETSDK1138 pelo alvo .NET 6. Integridade e cinco arquivos do ZIP conferidos, traduções com as mesmas chaves e conteúdo instalado idêntico ao pacote.

1. Reinicie usando o perfil .local/Mods-Robotics-Test e confirme 0.2.2. Na fazenda, com um tile livre, abra o inventário e execute robot_spawn Lata no console. Volte ao jogo, aguarde alguns segundos com o inventário aberto e feche-o antes de 60 segundos. Deve surgir apenas Lata, com um único ID.
2. Repita com o inventário aberto e execute robot_spawn_cancel antes de fechá-lo. Ao fechar, a quantidade de robôs deve continuar igual. Repita deixando o inventário aberto por ao menos 60 segundos. Confira uma mensagem de expiração e ausência de criação. Se os ticks estiverem suspensos, a expiração é observada ao retomar.
3. Na fazenda e com a janela ativa, pressione F8 uma vez. Confira um único FarmBot MK1 e seu ID. Para testar outra tecla, altere DebugSpawnKey no config.json do mod e reinicie.
4. Repita os testes de mapa, tiles ocupados e isolamento A/B do roteiro da F1. O aceite manual da 0.2.2 continua pendente.

## Evidências manuais adicionais da F1

Confirmados pelo responsável: múltiplos robôs criados e visíveis, GUIDs distintos, tiles diferentes, clique direito, informações em português, bateria inicial de 100% e persistência no mesmo save após salvar, fechar completamente e reabrir o jogo. A matriz anterior é o registro da revisão precedente. Continuam pendentes os cenários sem evidência específica, incluindo inglês, remoção, isolamento A/B, limites de colocação e alcance, fila/timeout, mudança de tecla, proteções de esquema e multiplayer.

## F3 — navegação entre mapas

F2 confirmada manualmente apenas para movimento e seguimento dentro da fazenda e permanência na origem ao sair. Demais casos manuais da F2 e pendências anteriores continuam abertos. Planejar testes de mapa bloqueado, chegada parcial, nova tentativa, mudança de andar, migração e remoção confirmada.

## F4 e F5 — transporte e gerenciamento

F4/F5 autorizadas em conjunto, versão 0.5.0. O aceite manual da F3 permanece pendente. Casos planejados: transferências completas e parciais, limite de 36, metadados incompatíveis, remoção pelos dois comandos, fechamento/warp, modo aguardar e saves A/B.

## Revisão 0.5.1

O jogador confirmou 16/19 critérios da 0.5.0, incluindo mapas comuns, 36 slots, transferências, ferramentas, qualidade, cargas independentes, modos, bloqueio de remoção com carga e persistência após dormir. Continuam pendentes os cenários nas minas (ainda bloqueadas) e a persistência da carga após encerrar completamente e reabrir o jogo. Para 0.5.1, verificar cancelar e confirmar, vazio, 24/25 caracteres, nome legado, GUID e isolamento no save. Conferir contador com pilhas parciais, títulos, números e rodapé em PT/EN, janela pequena e escala ampliada.

## Controle e colisão — 0.6.0

Outra jogadora confirmou funcionamento geral na instalação convencional e relatou falha no controle. Testar ação diante do robô, direcional/analógico, A/X/B, edição e modo. Testar pressão interrompida e contínua, corredor, sólido adjacente, múltiplos robôs e warp. Repetir com mouse e teclado.

## Entrega 0.6.0

Build Release do mod com 0 avisos e 0 erros. Executadas 83 verificações, incluindo direção da interação, vizinhos dos slots em três tamanhos de mochila, nome e GUID, liberação por contato contínuo, interrupção, troca de mapa e independência entre robôs. O SDK emitiu NETSDK1138 ao compilar o executor de testes para net6.0. Os seis arquivos do ZIP foram comparados com o build e com o perfil isolado. SHA-256 do config.json antes e depois: 5b4ada473b001aa274d343544d2aaeeebb7e8c474aeaf39d8b0ec7512bac72e7.

Roteiro manual pendente:

1. Iniciar o SMAPI com o perfil isolado indicado neste documento. Na fazenda, aproximar-se, olhar para o robô e apertar A. Conferir que o painel abre uma vez e que B fecha.
2. Com menus por encaixe ativos, percorrer as duas grades pelo direcional e analógico, incluindo a passagem da carga para a mochila. Depositar uma pilha com A e retirar uma unidade com X. Conferir foco, quantidades e slots bloqueados. Repetir com menus por encaixe desativados.
3. Selecionar Editar, digitar no teclado virtual, finalizar e confirmar. Reabrir, cancelar outro nome e conferir o anterior. Alternar Seguindo/Aguardando e atravessar um mapa.
4. Deixar dois robôs aguardando em corredor. Caminhar contra a base, soltar e tentar de novo. Manter pressionado por aproximadamente meio segundo, atravessar e retornar. Repetir junto a parede, árvore e porta, verificando que cada sólido continua bloqueando.
5. Repetir a colisão com WASD e a abertura com clique direito. Transferir pilha/unidade com os dois botões, editar nome, fechar com Escape e conferir carga e GUID após salvar e reabrir. Minas e persistência da carga após reiniciar completamente o jogo continuam pendentes de evidência.

## Missão de venda — 0.7.0

Planejar testes de rotas cíclicas, orçamento, retomada após serialização, depósito repetido, itens protegidos, falhas, cancelamento e isolamento. Validar no jogo caixa movida, mudança de mapa/dia, tela de remessas e controle.

## Entrega 0.7.0

Executadas 96 verificações automatizadas. Entre elas: ciclo e destino desconectado, caminhada fora da tela com desvio e orçamento, exclusão de missões do warp do jogador, falha de inserção, cancelamento, retomada nas três fases, proteção de itens especiais, identidade e qualidade da pilha e tentativa repetida após depósito. Build Release do mod: zero avisos, zero erros. ZIP com seis arquivos conferidos contra o build e a instalação; traduções com as mesmas chaves. SHA-256 do config.json preservado: 5b4ada473b001aa274d343544d2aaeeebb7e8c474aeaf39d8b0ec7512bac72e7.

Validação manual pendente:

1. No perfil isolado, carregar dois robôs com pilhas diferentes, uma ferramenta e um produto de qualidade. Abrir com controle e conferir o total em Enviar para venda. No teclado, usar F6 no painel, Enter para confirmar e Esc para desistir.
2. Confirmar na fazenda; observar a caminhada até a caixa, o depósito, o retorno e o modo Seguindo. Conferir que a ferramenta permanece, que o dinheiro não muda no momento da descarga e que a tela noturna contém exatamente as unidades enviadas. Repetir com a caixa movida.
3. Partir do ponto de ônibus, trocar de mapa durante a ida e novamente durante a volta. Repetir com dois robôs; conferir GUIDs, posições, cargas e retorno ao jogador atual. Validar também a entrada e saída da casa da fazenda.
4. Interceptar um robô antes do depósito e cancelar. Repetir após o depósito, bloquear um acesso, tentar remover durante a missão e testar região dinâmica quando liberada. Verificar notificações e carga.
5. Dormir durante a ida ou o retorno, fechar completamente o jogo, reabrir o save e conferir que a missão retoma sem repetir a remessa. Abrir outro save e conferir isolamento. Os testes manuais pendentes de versões anteriores permanecem em aberto.

## Painel e venda seletiva — 0.8.0

Confirmado pelo jogador na 0.7.0: deslocamento autônomo, depósito e retorno durante o movimento do jogador, com interação por controle. A navegação do painel foi relatada como difícil. Planejamento 0.8.0: verificar acessibilidade e restauração do foco, seleção parcial, substituição/alteração de pilha, cancelamento, save antigo, proteção de remoção, idiomas e escala.

## Entrega 0.8.0

Build Release do mod com zero avisos e zero erros. Passaram 121 verificações. A suíte percorreu os componentes das abas e diálogos pelas quatro direções, verificou a correspondência das 12 colunas entre inventários e exercitou substituição por item idêntico, mudança de quantidade/metadados, troca de slots, cancelamento, restauração via XML nativo e retomada após falha parcial. O ZIP passou em CRC; seis arquivos comparados contra build e instalação. config.json com SHA-256 idêntico antes/depois: 5b4ada473b001aa274d343544d2aaeeebb7e8c474aeaf39d8b0ec7512bac72e7. Os seguintes roteiros ainda aguardam execução no jogo.

**Controle**

1. Abrir com A. Percorrer com direcional e analógico, cruzar as grades na mesma coluna e transferir uma pilha com A e uma unidade com X. Conferir foco, quantidade e qualidade. Repetir com Snappy Menus ligado e desligado.
2. Usar RB na aba Venda. Com duas pilhas vendáveis e uma ferramenta, selecionar tudo, limpar e marcar só uma. Conferir estimativa, tentar marcar a ferramenta e cancelar a confirmação com B. Conferir que o foco voltou a Enviar para venda. Confirmar o envio, verificar remessa e itens restantes, e em outra missão testar cancelamento.
3. Em Configurações, alternar modo, renomear pelo teclado virtual, confirmar e cancelar. Tentar desmontar com carga ou missão; com um robô de teste vazio, cancelar primeiro, conferir o foco e depois confirmar. LB/RB deve retornar à posição lembrada em cada aba.

**Mouse e teclado**

1. Abrir com clique direito, transferir com cliques esquerdo/direito, alternar abas com Tab e navegar com setas/Enter. Testar Espaço para uma unidade e Esc para voltar. Conferir as duas traduções e os limites do painel em janela pequena e escala de UI ampliada.
2. Selecionar uma de duas pilhas semelhantes. Conferir unidades e estimativa, cancelar, reabrir e confirmar. Verificar que somente a pilha marcada chega à remessa. Dormir durante outra viagem, fechar o jogo e reabrir o save. Conferir as quantidades, o retorno e o pagamento noturno.
3. Testar nome, modo e desmonte na aba Configurações; comparar GUID pelo console após renomear. Em um save 0.7.0 com missão em andamento, conferir que o conjunto elegível original continua sendo enviado. Permanecem abertas as pendências manuais anteriores sem evidência específica.

## Chapéu cosmético — 0.8.1

Testar equipar, substituir, remover, mochila cheia, não chapéu, metadados, saves antigos e desmonte com equipamento. Validar no jogo orientação e escala, movimento, warp e venda usando controle.

## Entrega 0.8.1

Build Release com zero avisos e zero erros. Passaram 128 verificações automatizadas. A suíte carregou Data/hats do jogo instalado, testou troca com mochila cheia, recusa de ferramenta, bloqueio de desmonte, isolamento de save/GUID e ida e volta do item pelo XML nativo com metadados. Seis arquivos instalados conferidos com o ZIP. O config.json manteve o SHA-256 5b4ada473b001aa274d343544d2aaeeebb7e8c474aeaf39d8b0ec7512bac72e7. A DLL anterior estava bloqueada para gravação; a troca do diretório preservou a cópia anterior fora do perfil de mods.

Pendente no jogo: reiniciar o SMAPI, abrir Configurações com RB, escolher um chapéu na mochila com A, trocar com outro, retirar pelo slot e repetir com clique e Enter. Caminhar nas quatro direções, mudar de mapa, enviar o robô para venda e salvar/reabrir. Conferir escala, antena, oclusão, equipamento e carga após o retorno.

## Entrega individual de presentes — 0.9.0

Planejar regressão de limites, aniversário, tentativa duplicada, troca de pilha, cancelamento, duas missões para o mesmo NPC, persistência e grafo de foco. Continuam pendentes a aparência dos chapéus e os testes manuais da 0.8.1.

## Entrega 0.9.0

Build Release do mod com zero avisos e zero erros; 147 verificações aprovadas. Usados dados nativos de gostos e um presente de qualidade, contadores de Friendship, inventários e serialização. A suíte verificou cota semanal, aniversário, cônjuge, chá, cota diária, consumo de uma unidade, reserva alterada, retorno sem consumo, reexecução, exceção durante a aceitação, mudança de mapa/posição e acessibilidade do grafo de foco. O teste de recibo usa callback controlado; o ganho exato de pontos, a animação e a experiência de controle físico em jogo continuam pendentes. ZIP conferido por CRC e comparação dos seis arquivos com o build e a instalação. SHA-256 do config.json mantido: 5b4ada473b001aa274d343544d2aaeeebb7e8c474aeaf39d8b0ec7512bac72e7.

Roteiro manual pendente:

1. Reiniciar SMAPI no perfil isolado. Abrir o robô com A, navegar por LB/RB até Presentes e usar os seletores ao lado do retrato. Marcar uma pilha de duas ou mais unidades. Conferir retrato, nome e quantidade. Cancelar com B e conferir foco; abrir novamente e confirmar com A. Repetir com mouse ou setas/Enter.
2. Seguir o robô até o destinatário, inclusive quando este mudar de posição. Conferir contato físico, redução exata de uma unidade, marcação do presente na aba social do proprietário e retorno enquanto o jogador muda de mapa.
3. Enviar dois robôs para o mesmo NPC com presentes comuns. Conferir que só a primeira entrega válida consome item. Verificar cota semanal, aniversário e chá em condições apropriadas.
4. Cancelar em trânsito, testar destino atrás de porta inacessível e salvar/reabrir durante outra missão. Conferir carga, retorno e ausência de crédito repetido. Reabrir uma missão antiga de venda e conferir chapéu, colisão e controle. Os testes de chapéus da 0.8.1 continuam pendentes.

## Public alpha packaging

The full local suite passed 147 checks. The portable subset passed 93 using SDK 8 and its offline JSON assembly. NuGet restore via the public feed was unavailable locally. All six release entries matched the isolated install byte for byte. Hosted Actions and manual playtesting remain pending.


## Correção 0.9.1 — navegação em interiores

Plano 0.9.1: regressões existentes + parser de portas, limites exatos de horário/amizade, chave/festivais/exceções, filtros de BFS/alternativas/destino móvel. Aceite manual pendente: casa aberta/fechada, quarto com/sem amizade, destinatário movendo, espera até abrir, falha preservando presente e retorno após proprietário mudar mapa. Não confundir aprovação automatizada com teste no jogo.

Resultado observado 0.9.1: 161 checks aprovados (147 existentes + 14 novos). Build Release: zero erros e zero avisos; o runner de testes em .NET 6 emitiu aviso de suporte encerrado. ZIP com sete arquivos validado por leitura e comparado byte a byte com a instalação isolada; configuração preservada e instalação anterior mantida em backup. Nenhum teste dentro do jogo foi executado nesta correção; roteiro manual acima permanece pendente.


## Personalidade das animacoes

Criterios: quatro direcoes; passos em velocidades diferentes; esperar por varios ciclos; varios robos sem sincronia forcada; pausar/abrir menu congela animacao; chapeu alinhado; camera/zoom e colisao inalterados. Automacao verifica poses validas e determinismo; aparencia no jogo exige aceite manual.

Resultado observado: 170 verificacoes aprovadas (161 anteriores + nove de animacao). Release: zero avisos e zero erros. ZIP com sete arquivos validado e identico byte a byte ao perfil isolado; config preservada. Nenhum asset foi modificado. Testes visuais dentro do jogo, incluindo chapeus e quatro direcoes, permanecem pendentes.

## Revisao visual: sombra e transacoes
Planejado: ciclo de passos sem deslocamento vertical, duracao limitada e poses distintas de venda/presente. Manual: sombra sob os pes, oclusao, quatro direcoes, chapeus, transferencia unica, falha sem gesto, pausa e retorno.

Observado: 174 verificacoes passaram; Release com zero erros/avisos; sete arquivos instalados conferidos por SHA-256. Manual pendente: aparencia dos passos/sombra em quatro direcoes, chapeus, gesto com item em venda/presente, pausa, retorno e falhas sem celebracao. Nenhuma validacao visual em jogo executada.

## Correcao 0.9.1: entrega sem interferencia no jogador
Planejado: regressao dos seis estados do jogador, callback de animacao preservado, regras de pontos/cotas/cha e suite existente. Manual pendente: repetir Robin + retorno a fazenda + foice; confirmar finalizacao da ferramenta, movimento e retorno do robo, inclusive menu/dialogo e outros mapas.


Observado: 192 verificacoes aprovadas (174 anteriores + 18 novas). Exercitado GiftService real com dados nativos: ferramenta com proprietario em outro mapa, caminhada, outro mapa, menu/dialogo aberto, repouso e animacao; estados/callback intactos, amizade/historico/cotas atualizados e cha sem consumir cota. Runner sem dispositivo grafico: preservacao do movimento e direcoes/flags testada, nao execucao visual da foice. Release: zero erros/avisos; runner emite NETSDK1138 preexistente. ZIP sete arquivos, sem dependencias do jogo; hashes da instalacao isolada conferidos e config preservada. Manual no jogo segue pendente; nenhuma release publicada.


## 0.10.0 — Coleta automatica e combustivel
Planejado: padrao desligado; 5 carvoes exatos/multiplas pilhas; insuficiente e reabastecimento; toggle/dia/reload; robos independentes; metadata/qualidade/quantidade; capacidade cheia; coleta concorrente repetida; obstaculos/follow/missoes; navegacao UI. Validacao manual no jogo permanece pendente, incluindo toda a lista 0.9.1.

Observado 0.10.0: 217 verificacoes aprovadas (192 anteriores + 25 novas): combustivel exato, toggle/reload/dia/refill, cargo de missao protegido, robos independentes, saves antigos, metadata/qualidade/quantidade, inventario cheio/parcial, claims do jogador, repeticao sem duplicar, recursos por chunk, obstaculos, retorno ao dono, missao sobre coleta e foco por controle. Release: zero erros/avisos; runner mantem aviso NETSDK1138 preexistente. Manual pendente: itens reais em quatro direcoes, movimento do dono, obstaculos dinamicos, varios robos/jogador, dormir/recarregar, abastecer pelo menu, mouse/teclado/controle, zoom/traducoes e toda a validacao 0.9.1 acima. Nao houve teste dentro do jogo.

Pacote 0.10.0: ZIP com sete entradas lidas integralmente (DLL, manifest, dois sprites, EN/PT e licenca), sem dependencias proprietarias. Instalacao isolada atualizada com SHA-256 identico ao stage; config preservada; backup StardewRobotics-before-0.10.0-20261204-190215. Nao publicada.


## 0.11.0 — Logística de baús

Validar no jogo cadastro, renomeação, remoção, deslocamento de baú, disputa, interfaces e retorno em mapas distintos com mouse, teclado e controle. Pendências anteriores continuam abertas.

Resultado 0.11.0: 247 verificações automatizadas passaram. Release compilado com zero avisos e erros. ZIP verificado por CRC, lista de arquivos, versão, traduções e correspondência da DLL. Instalação isolada conferida byte a byte. Pendentes no jogo: navegação com controle, mouse e teclado, baú movido ou removido em trânsito, dois robôs no mesmo baú e retorno após salvar e recarregar. Permanecem os testes manuais das fases anteriores.

## 0.12.0 — Compras autônomas

Verificar preço, estoque, orçamento, capacidade, saldo, taxa, concorrência sequencial, cancelamento e recarga. Manter pendências anteriores.

Release 0.12.0: 262 verificacoes locais e 160 portateis aprovadas (conjuntos sobrepostos). Compilacao do mod sem avisos ou erros. ZIP conferido por CRC, lista de arquivos, DLL, manifesto e paridade EN/PT. Backup integral e instalacao isolada comparados byte a byte. Pendentes no jogo: conferir cada balcao, dias e horarios, viagem e espera, controles, recibo, dois robos e recarga antes/depois da compra. Permanecem todas as pendencias anteriores.

Validar manualmente o primeiro despertar dentro da casa e a chegada à fazenda com o MK1.

0.12.0 com MK1 inicial: 265 verificações locais e 163 portáteis aprovadas. Cobertura de terreno bloqueado, criação em save vazio e recarga sem duplicação. Validação dentro do jogo pendente.

## 0.12.1 — Android experimental

Pendente em aparelho: carregar save, toque, controle, teclado virtual, abas, todas as missões, chapéus, combustível, navegação e persistência; testar várias resoluções e botão de desenvolvimento.

Regressões DomainChecks e PortableChecks executadas. Release Desktop e Android e Debug Android compilados. ZIPs verificados por CRC e manifesto. Referência do jogo aproximada e validação física pendente conforme ANDROID.md.

## 0.12.2 — Entrada e baús
Validar foco e teclado em cadastro e renomeação, nome automático, aparência atual do baú, seleção da barra após fechar painel e regressões Desktop. Usar entrada e desenho nativos sem alterar estados do jogador. Compras, depósito e retirada confirmados pelo usuário em Android na versão anterior. Demais testes manuais continuam pendentes.
0.12.2: 267 verificações de domínio/integração e 165 portáteis passaram. Builds Release e integridade dos dois ZIPs verificados. Pendente em aparelho: com TraceMobileInput=true no config.json do Android, alternar dois slots longe e perto do robô antes de abrir o painel; cadastrar baú, confirmar, renomear robô, cancelar, fechar e repetir os toques. Comparar com mod desativado e com Android Consolizer e Virtual Keyboard isolados e juntos. Registrar slot, menu, foco e robot intercept no log SMAPI. Comparar baús padrão, coloridos e recoloridos em depósito e retirada. Repetir no Desktop com mouse, teclado e controle. Desligar diagnóstico após o teste.

0.13.0 — Verificar ocupação, migração, cancelamento, recursos, resgate único, save/reload e entrada/saída em ambos os dispositivos.

DomainChecks e PortableChecks passaram. Cobertura de reparo sem saldo, cobrança única, prazo, resgate sem espaço, resgate único após reload e fabricação com/sem recursos. Compilações Release Desktop (zero avisos) e Android (272 avisos) concluídas. Ambos os ZIPs passaram pela verificação CRC e comparação com as saídas. Pendente em jogo: posição e acesso em cada layout e após melhorias da casa, interação com Robin, entrada/saída e seguimento, bancada com mouse/controle/toque e carregamento do mapa em Android real. Pendências anteriores continuam abertas.

### 0.13.0 — Posicionamento da oficina

Validar prioridade atrás da casa, alternativa, bloqueio total, acesso pela frente e repetição do comando.

Executados DomainChecks e PortableChecks, com sucesso. Builds Release Desktop e Android concluídos. ZIPs verificados e instalação isolada Desktop conferida byte a byte, configuração preservada. Inspeção somente leitura de um save local: Farmhouse (59,12), 9×5, porta relativa (5,2), saída (64,15). O mapa e as colisões em execução determinam a posição final. Pendente em jogo: primeira entrada na fazenda, telhado, rota do robô, restauração, retry sem duplicação e Android.

### 0.13.0 — descoberta e restauração
Validar descoberta persistente pela fachada, opção no balcão da Robin mesmo sem recursos, pagamento único, entrada nativa no dia seguinte e resgate único após recarga. Preservar posição, saves e sistemas existentes.

DomainChecks e PortableChecks passaram. Os testes verificam descoberta após recarga, recusa sem recursos, pagamento e resgate únicos, prazo, fachada, texturas e saída do interior. Build Release Desktop sem avisos; Android compilado com avisos de plataforma. ZIP Desktop e configuração instalada conferidos byte a byte. Pendente em jogo: balcão da Robin, desconto real de 500g/50 madeiras/25 pedras, virada do dia, entrada e saída, ativação e recarga no Windows e Android.


### Navegação adaptativa

Cobrir bordas da câmera, velocidade remota, obstáculo dinâmico e chegada adjacente. Validar visualmente ida e retorno no Desktop e Android.


286 verificações de domínio e 181 portáteis passaram. Release Desktop sem avisos; Android com 289 avisos de plataforma e zero erros. Ambos os ZIPs verificados byte a byte. Pendentes em jogo: observar reentrada na câmera, mudanças rápidas de mapa do proprietário e conclusão de cada missão nas duas plataformas.


### 0.13.0 — pontes e minas

Aceite manual pendente em Windows e Android: ponte externa, praia antes/depois do reparo, água lateral, missões na mina, mudança de andar e espera no saguão.

DomainChecks e PortableChecks passaram. Builds Release Desktop e Android concluídos. ZIPs verificados por CRC e comparação dos arquivos. Perfil isolado atualizado com backup e configuração preservada. Nos mapas nativos, Mountain, Beach e Forest contêm tiles de água com camada Buildings transitável. Travessia e missões em jogo continuam pendentes.


### Rotas de missão durante transições do jogador

- Pendente em jogo: atravessar junto, repetir em ambas as ordens e durante o retorno. Conferir presentes, venda, compras, depósito e retirada no Desktop e Android.

**Observado:** DomainChecks e PortableChecks passaram, incluindo as seis combinações de ida/retorno e ordem de travessia. O teste de domínio verifica a retenção do estado por mapa, duas transições consecutivas e o desvio de um tile bloqueado. A execução nativa do warp e as esperas de acesso ainda requerem reprodução manual.

Release Desktop sem avisos. Release Android com 289 avisos de plataforma (CA1416) e zero erros. Os dois ZIPs passaram pela verificação de CRC e conteúdo. O perfil isolado Desktop foi atualizado com backup e preservou a configuração existente.


### Colisão por robô

Cobrir padrão em saves antigos, configuração independente após recarga, passagem imediata, reinício do contato, insistência quando ativada e foco do botão. Validar os quatro métodos de entrada em jogo.

Observado: 299 verificações automatizadas aprovadas. Desktop Release sem erros ou avisos. Android Release sem erros, com 289 avisos CA1416. ZIPs conferidos byte a byte; instalação isolada e backup verificados. Pendente em jogo: alternar com mouse, teclado, controle e toque Android; testar passagem, insistência e recarregar o save com dois robôs em estados diferentes.

## Beta do Centro Comunitário
Validar quantidades e qualidade, reservas concorrentes, recarga, recompensa manual, acesso físico e progressão nativa em Desktop e Android.

Automatizado: quantidade integral, limite de alternativas, última contribuição manual e recarga de linha processada. Desktop Release e Android Release compilados; Android apresentou 289 avisos CA1416. ZIPs e perfil isolado conferidos byte a byte. Pendente em jogo: qualidade, conjuntos remisturados, concorrência com o jogador e outros robôs, acesso, recarga, recompensas, abertura de salas, eventos e métodos de entrada nos dois sistemas.

## Interface da beta

Pendente em jogo: conferir sprites, qualidade, seleção, painel em tela estreita e foco por mouse, teclado, controle e toque.

Verificado: suites DomainChecks e PortableChecks, builds Release e integridade dos dois ZIPs. Android com avisos CA1416. Validacao visual em jogo pendente em ambas as plataformas.


### Native-event recovery

Regression cases: immediate post-warp event, same-map event, skip, final map changed, fleet placement, mission exclusion and state preservation.


- Observed: DomainChecks 319 passes and PortableChecks 210 passes. Both Release packages built and passed ZIP integrity and manifest checks. Desktop isolated installation matches the validated build and retained its config.
- Pending in-game on Desktop and Android: start an automatic event immediately after a warp, then repeat with same-map start, skip, and different end map. Include multiple followers with cargo, equipped hats and custom settings, and a mission in progress. Verify resumed travel, retained state and no repeated transaction. Use EnableDebugTools for event pause/resume logs.


### Quality update
- Compare routing through Farm, Town and the Community Center before and after the native door unlock. Verify in game across the unlock cutscene.
- Verify mission cards, recall, item preview, input and layout on Desktop and Android.

- Observado: 327 verificações DomainChecks e 218 PortableChecks passaram, incluindo rota Farm → Town → CommunityCenter, regra de acesso, controle nas seleções visuais e acesso ao cancelamento. Builds Release Desktop e Android sem erros. ZIPs verificados e perfil Desktop isolado atualizado com backup e configuração preservada. Pendente: doação e retorno em jogo, cutscenes e foco/layout em resoluções reais, incluindo toque no Android.


### Reformulação dos painéis do robô

Cobrir limites, visibilidade e foco da janela de rolagem. Validar no jogo controles, toque, resoluções e ausência de mutação durante seleção.


Reformulação da interface 0.13.0: 330 verificações DomainChecks e 221 PortableChecks passaram, incluindo limites da rolagem e revelação do foco. Builds Release Desktop e Android aprovados. ZIPs extraídos e validados por manifesto e hash. DLL Desktop instalada no perfil isolado e verificada por hash. Pendentes: resolução e navegação dos painéis no jogo com mouse, teclado, controle e touchscreen Android, incluindo seleção, rolagem, cancelamento e confirmação com missões reais.

### Planejamento de logística
Verificar ausência de baús, cadastro e remoção, retirada e depósito, voltar da revisão e mudança de estoque antes de confirmar. Validar toque e controle no jogo.

Redesenho de baús: DomainChecks e PortableChecks aprovados, Release Desktop e Android compilados e estrutura dos ZIPs verificada. Android compilou com avisos de referências/plataforma. Testes em jogo pendentes para foco, toque, layout e execução de depósito e retirada.

Presentes (manual): conferir ícones, pilhas, qualidade, espaços vazios e seleção em resoluções Desktop e Android.

Grade de presentes: Release Desktop e Android compilados, com avisos de referência/plataforma no Android. Conferência visual em jogo pendente.

- Pendente manual: comparar as duas grades e enviar presente ao Elliott enquanto o jogador desce às minas, incluindo espera na porta e mudança de mapa do NPC.

- Observado: DomainChecks e builds Release Desktop e Android concluídos. Pendente em jogo: enviar o robô ao Elliott, entrar na Caverna da Caveira e observar entrega e retorno à entrada quando o andar for inacessível. Repetir com a porta do destinatário temporariamente fechada.
