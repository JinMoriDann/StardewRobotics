# Histórico de alterações

## 0.13.0 — Oficina Abandonada

O galpão na fazenda pode ser descoberto e restaurado por Robin. A oficina contém um MK1 desativado e uma bancada para fabricar companheiros adicionais. A criação automática no carregamento foi removida.

O deslocamento autônomo mantém seu estado quando o jogador muda de mapa. Após uma travessia do robô, a próxima passagem usa seu mapa de chegada. Rotas sem progresso são reavaliadas e esperas por portas mantêm o tratamento de acesso temporário.

## 0.11.0 — Central de Missões e logística de baús

O painel reúne Inventário, Missões e Configurações. Cada proprietário pode nomear baús e enviar robôs para depositar ou retirar quantidades selecionadas. A transferência ocorre junto ao baú e respeita o estoque e o espaço disponíveis. O transporte é gratuito.


## 0.9.1 - acesso a interiores em missoes de presentes

Reconhece LockedDoorWarp e destinos ainda sem mapa carregado. Avalia acesso pelo proprietario (horarios, amizade, chaves e excecoes nativas), tenta passagens alternativas e recalcula o trajeto quando o destinatario muda de mapa. Portas internas usam abertura nativa autorizada. Impedimentos temporarios aguardam dentro do limite existente da missao; falhas preservam o presente e iniciam retorno. O retorno continua tentando sem abandonar o robo por tempo limite. Diagnosticos registram motivo e contexto de navegacao.

Validacao: 161 checks, Release sem erros/avisos e ZIP validado na instalacao isolada. Validacao manual no jogo pendente; sem publicacao de release.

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

Melhoria visual local da 0.9.1: caminhada alterna apoio e passos com balanco de um pixel; em repouso, o robo levanta e movimenta a cabeca ocasionalmente, com fase individual. Chapeus acompanham a cabeca. Animacao pausa com a simulacao e nao modifica movimento, colisao, inventario, missoes ou formato dos saves. 170 checks aprovados; validacao visual manual pendente. Sem publicacao.

### Revisao visual local 0.9.1
Sombra nativa fixa, caminhada com passos mais sustentados, corpo e cabeca estaveis. Venda e presente exibem o item transferido e um aceno curto, com trajetorias distintas; o retorno retoma apos 1,2 s. Efeitos transitorios, sem alteracao de saves. 174 verificacoes passaram, Release compilada e instalacao isolada atualizada. Aparencia em jogo pendente; sem publicacao.

### Correcao local 0.9.1: travamento na entrega autonoma
Causa: receiveGift(showResponse:false) ainda substituia a animacao do proprietario e seu callback de finalizacao da ferramenta. GiftService agora aplica somente a transacao social (historico, cotas/data, estatisticas, amizade e notificacoes de pedidos especiais), sem animacao/som/dialogo presencial nem alteracao de movimento, ferramenta ou interface. Consumo unico, protecao da carga e retorno existentes preservados. 192 verificacoes aprovadas; Release e instalacao isolada atualizados com backup/config preservada. Validacao manual no jogo pendente; sem publicacao.

## 0.10.0 — Coleta automatica e combustivel (validacao manual pendente)
- Coleta opcional por robo, desligada por padrao: raio de 4 tiles, caminhada fisica, preservacao de itens e capacidade; acompanhamento prioritario, pausa em missoes/espera.
- Custo de 5 carvoes do robo por dia; renovacao, recarga e dia pago persistidos sem cobranca repetida. Renovacao adiada em missao para preservar carga reservada.
- Configuracoes EN/PT: ativacao, carvao, consumo, autonomia e estado; controle, mouse e teclado.
- Mantidas correcoes 0.9.1 e respectivas pendencias manuais. 217 verificacoes aprovadas; Release sem erros/avisos. Sem publicacao.

0.12.0 experimental: missao de compras com lista, precos nativos, orcamento e taxa unica de 100g quando ha aquisicao. Catalogo conservador em Pierre, JojaMart, Clint, Robin, Marnie e Willy.

0.12.0: primeiro FarmBot automático ao carregar uma fazenda sem robôs.

0.12.1: pacote Android experimental com toque no robô e seleção unidade/pilha; requisitos Desktop preservados.
0.12.2 — Teclado do jogo por toque para nomes de robôs e baús, limpeza de foco do próprio painel, nome automático de baú, prévia do tipo e cor atuais e diagnóstico Android opcional da barra de ferramentas.

### 0.13.0 — Correção de posicionamento

A oficina usa base 2×2. A busca prioriza o fundo da casa real, verifica a rota a pé e executa a validação nativa com a fazenda ativa. Diagnóstico: robot_workshop_info e robot_workshop_retry.

0.13.0: interação nos dois tiles da fachada abandonada e serviço de restauração no balcão da Robin após descoberta. Validação dos recursos na confirmação e da saída do interior antes de concluir. Novos sprites externos e ferramentas na parede interna. Comandos de diagnóstico restritos ao perfil de desenvolvimento.


Missões e retorno adaptam a velocidade à câmera e reaproveitam passagens válidas. O retorno tolera pequenos deslocamentos do jogador e aguarda estabilização do mapa antes da travessia.

0.13.0 local: travessia de pontes sobre água e rotas de missão pela escada de saída e elevadores desbloqueados em andares ativos das minas.

### Colisão por robô

0.13.0: opção individual Colisão com o jogador, ativada por padrão e persistida no save. Desativar libera passagem imediatamente. Ao ativar, a liberação por insistência volta a valer.

## 0.13.0 — beta do Centro Comunitário

- Missão de doações sem custo para o anfitrião. Seleção, reservas, navegação física e recibo.
- Doações usam conjuntos do save. Última contribuição de cada sala e retirada das recompensas continuam manuais.

### Interface da beta

Centro Comunitario com barra de progresso. Central de Missoes, compras, presentes, logistica, inventario e configuracoes com exibicao de sprites nativos.


### 0.13.0 local fix

- Reconcile follower placement against the final player map after native events and skipped cutscenes. Pause autonomous travel and transaction execution during events and resume mission planning without resetting saved mission state.

- 0.13.0 local: acesso autônomo ao Centro Comunitário pela passagem nativa, cabeçalho com robô equipado e bateria, abas com ícones, missão ativa com cancelamento e seleções visuais de compras, baús e conjuntos.


### 0.13.0 — Reformulação dos painéis do robô
Listas e grades com rolagem e seleção direta para presentes, lojas, baús e Centro Comunitário. As telas usam ícones dos itens e retratos nativos. O seletor de chapéu exibe a mochila quando aberto.

### 0.13.0 — Interface de logística
- Envio e busca em três etapas, com sprites nativos, ajuste de quantidades e revalidação do inventário antes de iniciar.

- Presentes: ícones centralizados, quantidade destacada e espaços vazios sem escurecimento.

- 0.13.0: a tela de presentes usa a grade normal de 12 × 3. Entregas aguardam acesso temporário e o retorno considera a entrada da Caverna da Caveira.
