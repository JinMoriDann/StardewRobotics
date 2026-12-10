# Tarefas

## Situação 0.5.0

- [x] Implementar F4 e F5, executar regressões e instalar o ZIP preservando config.json.
- [ ] Executar o roteiro 0.5.0 e registrar evidências do usuário para F3/F4/F5. F6 aguarda autorização.

## 0.4.0

- [x] Implementar F3, migração e comandos de debug. Validar suíte, ZIP e instalação.
- [ ] Validar em jogo as transições, andares, destino lotado, comandos e desempenho conforme TESTING.md.
- [ ] Concluir demais testes manuais da F1 e F2 registrados no histórico.

## Situação da 0.3.0

- [x] Registrar evidências adicionais da F1 e a autorização da F2 com pendências.
- [x] Implementar movimento, rotas, sprites, interação e compatibilidade de saves.
- [x] Executar suíte e medições de domínio, compilar Release e conferir distribuição isolada.
- [ ] Validar F2 no jogo e concluir os casos manuais ainda pendentes da F1.

As listas abaixo registram as etapas de planejamento e das revisões anteriores.

## Histórico da decisão de início

- [x] Registrar a confirmação visual de criação e renderização. Especificar a F2 no mesmo mapa e seus testes.
- [ ] Completar a matriz de aceite manual da F1 em TESTING.md e obter aceite explícito do responsável.

## F2 — sequência planejada após o aceite

1. Criar cenários determinísticos em grade para distância, caminho, colisão dinâmica, ausência de rota e orçamento compartilhado.
2. Implementar decisão de seguir, busca incremental e execução do passo. Cobrir retomada, disputa por tile e descarte das rotas.
3. Ligar o movimento à fazenda via SMAPI, preservar os dados do esquema 1 e desenhar as quatro direções a partir do sprite original.
4. Executar regressões F1, medir cenários F2-01 a F2-06, gerar Release e ZIP e instalar no perfil isolado. Registrar resultados e entregar para aceite específico da F2.

## F0 aprovada

- [x] Restore, build Release, inspeção do ZIP, inicialização SMAPI e commit 7fc30c7 validados manualmente.

## F1

- [x] Especificar domínio, persistência e critérios F1-01 a F1-06.
- [x] Implementar entidade, comandos, sprite, diálogo e ciclo de save.
- [x] Testar regras de domínio, compilar Release e validar ZIP.
- [x] Extrair o ZIP em Mods-Robotics-Test e comparar os arquivos instalados.
- [ ] Executar roteiro manual em dois saves e registrar o aceite da F1.

## F1 — correção do spawn 0.2.1

- [x] Diagnosticar o bloqueio e corrigir o fluxo do console.
- [x] Testar revalidação, compilar 0.2.1 e atualizar o perfil isolado.
- [x] Repetido em singleplayer. Falha observada na transição foco → menu e registrada no teste 0.2.2.

## F1 — fila de criação 0.2.2

- [x] Corrigir a fila, adicionar cancelamento e tecla configurável.
- [x] Executar regressões e conferir o pacote instalado.
- [ ] Retestar console e teclado no jogo.

F2 autorizada pelo responsável com pendências manuais da F1 registradas. Implementar o contrato e executar os cenários automatizados previstos em TESTING.md.

## F3 — navegação entre mapas

Implementar migração e posicionamento limitado; integrar warp, comandos e interação; testar transições rápidas, lotação, confirmação e save legado; compilar e instalar 0.4.0.

## F4 e F5 — transporte e gerenciamento

Implementar armazenamento e transferências, interface, modo e proteção de remoção. Verificar regressões F3, inventário cheio, divisão, identidade, isolamento, persistência e fechamento; gerar pacote e instalar no perfil isolado.

## Revisão 0.5.1

Preparar edição com confirmação/cancelamento, rever distribuição dos controles, traduzir, testar limites e identidade, compilar, empacotar e conferir o perfil isolado.

## Controle e colisão — 0.6.0

Integrar entrada, edição e colisão. Testar limites, contato independente, navegação, pacote e configuração.

## Entrega 0.6.0

Concluídos implementação, traduções, regressões, build Release e instalação isolada 0.6.0. Pendentes controles físicos, colisão percebida no jogo, cenários das minas e reabertura completa com carga.

## Missão de venda — 0.7.0

Implementar estado persistente, elegibilidade, depósito, grafo de mapas, marcha e retorno dinâmico; integrar confirmação, cancelamento e notificações; conferir pacote isolado.

## Entrega 0.7.0

Implementação, suíte de regressão, build Release, conferência do pacote e instalação isolada concluídos. Validação dentro do jogo pendente.

## Painel e venda seletiva — 0.8.0

Implementar abas, navegação, estimativa, confirmação, seleção persistida e desmonte. Cobrir grafo de foco, isolamento de pilhas e compatibilidade. Compilar e verificar pacote e instalação isolada.

## Entrega 0.8.0

Implementação, build Release, 121 verificações automatizadas, conferência de traduções, ZIP e perfil isolado executados. Aceite de usabilidade, dimensões reais e controle físico da 0.8.0 pendente.

## Chapéu cosmético — 0.8.1

Integrar equipamento, renderização, navegação e proteção de remoção. Conferir troca com mochila cheia, persistência nativa, isolamento, pacote e configuração.

## Entrega 0.8.1

Equipamento, desenho, navegação, traduções, testes, pacote e instalação isolada concluídos. Aceite visual e controle físico pendentes.

## Entrega individual de presentes — 0.9.0

Integrar destinatários, reserva e confirmação, replanejamento do percurso, estado social e retorno. Verificar build, testes e distribuição isolada.

## Entrega 0.9.0

Implementação, traduções, testes, build Release, ZIP e instalação isolada concluídos. Validação da 0.9.0 dentro do jogo e pendências manuais da 0.8.1 permanecem abertas.

## Public alpha

Public alpha preparation: audit both Git snapshots, run portable checks, verify ZIP, publish and read back protection and release metadata.


## Correção 0.9.1 — navegação em interiores

0.9.1: [x] portas e restrições; [x] alternativas/replanejamento/espera/retorno; [x] diagnósticos; [x] regressões e Release; [x] instalação isolada. Publicação proibida antes do aceite manual.

Aceite manual da 0.9.1: pendente; nenhuma release publicada.


## Personalidade das animacoes

Plano: implementar poses e desenho; testar limites, cadencia, repouso e fases; executar regressao/Release; atualizar somente perfil isolado com backup. Aceite visual no jogo pendente.

Concluido: poses por distancia, corpo/cabeca separados com sobreposicao no pescoco, chapeus alinhados, relogio pausado junto da simulacao, nove checks novos, regressao completa, Release e pacote separado. Perfil isolado atualizado com backup e config preservada. Aceite visual manual pendente.

## Revisao visual: sombra e transacoes
Em andamento: estabilizar caminhada, sombra e gestos de venda/presente; adicionar regressao, Release e atualizar instalacao isolada.

Concluido: sombra nativa, passos sem saltos/cabeca estavel e gestos distintos de venda/presente apos sucesso. Release compilada; 174 verificacoes passaram; ZIP e instalacao isolada atualizados com backup. Validacao visual manual pendente.

## Correcao 0.9.1: entrega sem interferencia no jogador
Planejado: substituir receiveGift por transacao social isolada; testar ferramentas, caminhada, outro mapa, menu, repouso e animacao; verificar regras sociais e carga; compilar Release e instalar somente perfil isolado. Manter 0.9.1 e nao publicar.


Concluido: transacao social sem receiveGift, sem forcar CanMove/UsingTool ou restaurar snapshots; 192 checks, Release e ZIP validados; somente Mods-Robotics-Test atualizado com backup. Branch principal preservada. Pendente: validacao manual Robin/foice e atividades simultaneas; nao publicar antes.


## 0.10.0 — Coleta automatica e combustivel
Planejado: campos/politica de combustivel; adaptador debris e arbitragem; navegacao local e prioridade; UI EN/PT; regressao combustivel/coleta/persistencia/capacidade/concorrencia; Release/ZIP/instalacao isolada. Nao publicar.

Concluido 0.10.0: toggle individual, adaptador de itens soltos, caminhada fisica, arbitragem por chunk, combustivel diario persistido, interface EN/PT e regressao. 217 verificacoes aprovadas; Release sem avisos/erros. Validacao manual pendente; sem publicacao.


## 0.11.0 — Logística de baús

Implementar cadastro, central e transporte; verificar concorrência, retorno, pacote e instalação isolada.

Implementados cadastro por proprietário, central em três abas e missões de depósito e retirada. Pacote validado e instalado no perfil isolado com backup.

## 0.12.0 — Compras autônomas

Integrar catálogo, navegação, transação parcial, interface bilíngue e entrega isolada.

Implementados pedido, orcamento, recibo persistente e compra parcial no balcao. Pacote e instalacao isolada verificados. Validacao manual pendente.

Validar criação inicial, terreno ocupado e recarga de save existente.

Criação inicial implementada. Compilação Release concluída e verificações automatizadas aprovadas.

## 0.12.1 — Android experimental

Verificar compilação com referências Android, pacotes separados e regressões do domínio.

Pacotes separados compilados. Validação em dispositivo Android permanece aberta.

## 0.12.2 — Entrada e baús
Validar foco e teclado em cadastro e renomeação, nome automático, aparência atual do baú, seleção da barra após fechar painel e regressões Desktop. Usar entrada e desenho nativos sem alterar estados do jogador. Compras, depósito e retirada confirmados pelo usuário em Android na versão anterior. Demais testes manuais continuam pendentes.
0.12.2 implementada localmente; regressões, pacotes e instalação isolada verificados. Validação visual e de entrada em jogo pendente.

0.13.0 — Implementar descoberta, contratação, entrega, bancada e proteção do debug.

Implementados galpão, restauração, interior, resgate, fabricação, persistência e configuração de debug. Pacotes Release gerados e instalação isolada atualizada com backup.

### 0.13.0 — Posicionamento da oficina

Verificar seleção, diagnóstico de rejeições, repetição segura e instalação isolada.

Implementados posicionamento 2×2, busca próxima e comandos de diagnóstico sob EnableDebugTools. Validação manual pendente.

### 0.13.0 — descoberta e restauração
Validar descoberta persistente pela fachada, opção no balcão da Robin mesmo sem recursos, pagamento único, entrada nativa no dia seguinte e resgate único após recarga. Preservar posição, saves e sistemas existentes.

Implementados descoberta pela fachada, serviço no balcão da Robin, diagnóstico de desenvolvimento e revisão visual. Perfil Desktop isolado atualizado com backup.


### Navegação adaptativa

Implementar velocidade por visibilidade, reuso de passagem e retorno móvel. Validar pacotes e perfil isolado.


Concluídos ajustes de velocidade, reuso de passagem e estabilização do mapa de retorno por 30 ticks antes de atravessar. Perfil isolado atualizado com backup e configuração conferida.


### 0.13.0 — pontes e minas

Verificar ponte aberta e bloqueada, acesso ao elevador e retorno interrompido.

Verificações automatizadas, pacotes Desktop/Android e instalação isolada concluídos. Aceite em dispositivo pendente.


### Mission routes across owner warps

- Validate owner-first, robot-first, same-tick and consecutive crossings during outbound and return. Validate stalled route recovery and legitimate access waits.

- [x] Preservar estados de deslocamento por mapa durante a transição do jogador. Rodar regressões de domínio e portáteis.
- [ ] Confirmar o cenário de travessia em jogo.


### Colisão por robô

Adicionar a opção na aba Configurações, traduzir EN/PT-BR, verificar persistência e regressões e preparar os dois pacotes com backup da instalação isolada.

Implementação e traduções concluídas. Pacotes Release validados e perfil isolado atualizado com backup. Aceite em jogo pendente.

## Beta do Centro Comunitário
- [ ] Integrar seleção, reserva, navegação e entrega via dados nativos.

- [x] Missão, persistência, tradução, testes automatizados e pacotes Release.
- [ ] Validar a missão e a progressão nativa em jogo nas duas plataformas.

## Interface da beta

- [ ] Verificar legibilidade e navegação do painel renovado em Desktop e Android.

Implementado: apresentacao do painel e icones nativos. Builds e suites automatizadas executados; revisao visual em jogo pendente.


### Native-event recovery

- Reconcile follower arrivals after normal and skipped endings.
- Verify mission exclusion from follower placement and preservation of robot state.


- Implemented event pause, final-map reconciliation, and optional debug logs. Desktop isolated profile updated with a backup. Manual checks remain open on both platforms.


### Quality update
- [ ] Verify the native Community Center door, mission panel and platform builds.

- Concluído: reconhecer WarpCommunityCenter, reorganizar o cabeçalho e as missões, adicionar seleção visual paginada e gerar os pacotes 0.13.0. Pendente: validação do trajeto completo no jogo e revisão visual Desktop/Android.


### Reformulação dos painéis do robô

Reestruturar os painéis de compras, Centro Comunitário, logística, presentes e equipamento. Validar pacotes e instalação isolada.


Reformulação da interface 0.13.0: listas e grades com seleção direta implementadas. Builds Release, ZIPs validados e instalação Desktop no perfil Mods-Robotics-UI-Test concluídos. Validação visual e interação no jogo pendentes.

### Planejamento de logística
- [ ] Verificar destino vazio, seleção, revisão, estoque alterado e navegação por toque e controle.

Logística de baús: interface concluída. Builds e regressões executados. Validação visual em jogo pendente.

Presentes: corrigir apresentação da grade sem mudar a seleção.

Grade de presentes implementada e compilada nas duas plataformas.

- Reusar a grade nativa do painel e distinguir espera de falha na entrega.

- [x] Alinhar a grade de presentes ao inventário normal e corrigir o destino de retorno para a Caverna da Caveira.
