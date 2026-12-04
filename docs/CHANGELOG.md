# Histórico de alterações

## 0.5.0 — transporte e gerenciamento

Inventário nativo independente de 36 slots, menu de carga e mochila, transferências parciais, bloqueio de remoção com carga e modos seguir/aguardar persistidos. Saves anteriores migram ao carregar. A entrega inclui roteiro manual conjunto com os testes pendentes da F3.

## 0.4.0 — acompanhamento entre mapas

Transições do jogador reúnem os robôs em tiles conectados e livres no mapa ativo, incluindo andares das minas. Esquema 2 acrescenta localização por GUID e aceita migração do esquema 1. Novos comandos robot_list e robot_remove_nearest. A F2 teve confirmação manual de seguimento na fazenda e permanência na origem ao sair.

## 0.3.0 — acompanhamento na fazenda

FarmBots seguem o jogador no mesmo mapa, com histerese 1/3, animação em quatro direções, desvio de obstáculos e recuperação. O movimento reserva tiles e distribui A* incremental entre os robôs. Compatibilidade com o esquema 1 preservada. F2 entregue para validação manual após autorização explícita do responsável com pendências da F1.

## Revisão de escopo — 03/12/2026

A primeira entrega passa a ser um companheiro com acompanhamento e inventário móvel de 36 espaços. O roadmap vigente vai da F0 à F6; o plano anterior está arquivado no mesmo documento. Registradas a evidência visual parcial da F1 e a especificação da F2. Esta revisão documental mantém a versão distribuída em 0.2.2.

## 0.2.2 — fila do FarmBot

O pedido sobrevive à transição do console para o GameMenu e aguarda até 60 segundos por condições válidas. Adicionados robot_spawn_cancel e atalho configurável DebugSpawnKey (F8). Build Release e regressões passaram. Perfil de testes atualizado.

## 0.2.1 — correção da F1

O comando robot_spawn identifica separadamente as condições do jogador, sessão, janela e mapa. Uma solicitação pendente por vez pode aguardar foco ou retomada. O retorno ao jogo revalida a fazenda e a ocupação antes de criar o MK1. Atualizado o perfil isolado após o build e os testes de regressão.

## 0.2.0 — F1, 03/12/2026

FarmBot MK1 estacionário com sprite original 16 × 24, identidade única, nome, modelo, bateria inicial e tile. Comandos robot_spawn e robot_remove, diálogo localizado e dados versionados por save. O pacote passou no build e na inspeção do perfil isolado. Aceite em jogo pendente.

## 0.1.0 • F0 • 03/12/2026 • desenvolvimento local

- Definidos escopo, arquitetura, critérios de aceitação e roteiro F0–F9.
- Criado projeto net6.0 com ModBuildConfig 4.4.0, manifesto SMAPI e mensagem inicial em inglês e português brasileiro.
- Configurado build Release com empacotamento e deploy automático desativado. Compilação isolada da entrada validada com a API instalada.
- O primeiro build via NuGet, a inspeção do pacote, o teste no jogo e o histórico Git ficaram pendentes na primeira execução e foram validados posteriormente pelo responsável. Evidências em [TESTING.md](TESTING.md).

## Aceite da F0

Em 03/12/2026 o responsável confirmou o pacote Release, Git e o carregamento sem erros no jogo. Evidências em TESTING.md.

## Entrega 0.6.0

O botão de ação abre a mochila do robô à frente. O painel ganhou foco visível, transferência por controle, edição individual com teclado virtual e comandos de confirmação e cancelamento. A colisão usa os 44 × 24 pixels da base e cede após 500 ms de pressão. A identidade e as chaves de carga existentes continuam no esquema 3.

## Entrega 0.7.0

Primeira missão autônoma, SellInventoryMission. O painel confirma unidades elegíveis, mostra a etapa e permite cancelar. A remessa usa os objetos nativos, mantendo o pagamento no fechamento do dia. Caminhada e retorno usam as posições de cada robô. Mapas temporários e portas condicionais ficam fora das rotas suportadas.

## Entrega 0.8.0

Gerenciamento em três abas com navegação por LB/RB, direcional, analógico e teclado. Venda por seleção de pilhas com estimativa, reserva por missão e proteção contra substituição. Confirmações de envio, cancelamento e desmonte. Compatibilidade com missões integrais já iniciadas na 0.7.0.

## Entrega 0.8.1

Configurações recebe um slot de chapéu e acesso à mochila para equipar e trocar. A remoção exige lugar na mochila. O desmonte pelo painel e pelo console verifica o equipamento. Hat.draw usa escala final de quatro pixels por texel e orientação do robô.

## Entrega 0.9.0

Quarta aba com retrato nativo, seleção manual de destinatário e item, confirmação, cancelamento e retorno. O robô reserva uma unidade, acompanha o deslocamento do NPC e revalida o contato imediatamente antes de entregar. Missões antigas de venda continuam no envelope de save existente.

## Public alpha

Public alpha packaging adds bilingual project pages, community templates, an open roadmap and a portable test entry point. Gameplay remains at 0.9.0.
