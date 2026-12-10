# Arquitetura

## F4/F5 em 0.5.0

Cada save usa FarmerTeam.globalInventories com a chave CaioPariz.StardewRobotics/<GUID>. O jogo grava o array de Item na estrutura de SaveGame. O esquema 3 do registro SMAPI conserva o modo Waiting e migra os esquemas 1 e 2 com padrão seguir. Capacidade do MK1 definida no modelo. No modo aguardar o tile continua ocupado para outros robôs e a entidade fica fora das chegadas entre mapas. Se o mapa local regenerado tornar seu tile inválido, a recuperação é restrita ao retorno à mesma localização.

RobotMenu usa duas grades InventoryMenu. Um clique transfere diretamente entre listas nativas e conserva o excedente na origem. Uma pilha só se combina se o jogo permitir e seus dados XML persistíveis, com contagem normalizada, coincidirem. A divisão que abre novo slot restaura uma cópia desses dados antes de mutar a origem. Exceção durante a inserção reverte as pilhas; falhas são apresentadas e registradas. A janela não retém itens no cursor e fecha ao trocar de mapa ou sair do save. As duas remoções passam pelo mesmo teste de ocupação.

## Implementação 0.4.0

O registro do save é a fonte única de identidade. Um conjunto transitório de GUIDs controla chegadas. Após cada warp local, descartar rotas e reunir a frota na instância atual. A busca em largura compartilha candidatos entre os robôs, limitada a seis tiles Manhattan da posição do jogador. Sem vaga, manter os campos de origem e repetir a cada 60 ticks jogáveis ou no próximo warp. Só os já posicionados no mapa ativo participam da navegação, desenho e interação. Andares usam o nome da instância com sufixo de nível. Nenhuma referência a mapas anteriores é necessária para o retorno.

## Implementação 0.3.0

FarmFollowers coordena um WalkState transitório por GUID. FarmRoute expande até 16 entradas por robô por tick, dentro do orçamento coletivo de 64, em rodízio. Buscas novas respeitam o intervalo de 250 ms e 2.048 expansões por busca. Falhas consecutivas aumentam o intervalo até 2 s. Durante cada passo ficam reservados origem e destino. Um novo bloqueio no destino inicia recuo interpolado à origem e posterior replanejamento. Um segundo anel de espera acomoda robôs excedentes quando os quatro lados do jogador estão ocupados.

O adaptador consulta IsTileBlockedBy, limites, água e saídas, com cache de caminhabilidade válido por uma atualização. A velocidade usa getMovementSpeed do jogador convertida em tiles/s e limitada a 2–12. O atlas 48 × 96 tem três poses por direção e preserva a frente original. Renderização e clique usam a posição fracionária; a gravação usa o último tile concluído do esquema 1.

## Companheiro robótico — desenho da F2

O FarmBot continua uma entidade do domínio. O adaptador lê posição, mapa e colisões do jogo e recebe os eventos SMAPI. O robô mantém posição e animação próprias; não instanciar Farmer para representá-lo. Conservar a arte frontal existente e acrescentar quadros direcionais compatíveis com seu ponto de apoio. Manter F8, os comandos e a interação por tile.

| Quando | Decisão prevista |
| --- | --- |
| Atualização do jogo | Calcular distância mínima/máxima com histerese. Escolher como alvo um tile livre na faixa de parada; excluir o tile do jogador e os já ocupados por outros robôs. Suspender em menu, pausa, evento ou mapa diferente. |
| Precisa de rota | A* incremental em grade de quatro vizinhos, com custo unitário e heurística Manhattan. Consultar caminhabilidade real do mapa, distinta das regras de colocação da F1. Reutilizar o trecho válido enquanto o destino continuar útil. |
| Vários pedidos | Distribuir buscas entre robôs em rodízio. Proposta de orçamento inicial: até 64 expansões **no total** por tick, 2.048 por busca e intervalo mínimo de 250 ms de jogo por robô entre buscas. Medir antes de fixar valores. |
| Execução do passo | Reservar o próximo tile entre robôs, validar colisões dinâmicas e mover em pixels com delta de tempo limitado ao fim do segmento. Derivar orientação e animação do deslocamento. O desenho lê o estado calculado. |
| Bloqueio ou busca esgotada | Ao perder a passagem ou ficar 1 segundo de jogo sem avançar, abandonar o segmento inseguro no último tile válido, liberar a reserva e escolher outro destino acessível. Se todos falharem, repetir com espera progressiva até 2 segundos. Evitar teleporte e repetição de logs. |
| Salvar ou encerrar | Persistir o último tile concluído pelo GUID no esquema compatível com F1. Rota, reserva, pose e posição fracionária são transitórias. Limpar ao remover robô, trocar de mapa ou sair do save. |

### Integrações posteriores

F3 acrescenta identidade do mapa ao estado persistente e migra saves F1/F2 assumindo Farm. F4 acrescenta os 36 espaços por GUID, conserva dados de itens e valida capacidade antes de debitar a origem. F5 liga os controles nativos às transferências e persiste o modo seguir/aguardar de cada robô. O atalho de debug continua uma preferência local do mod. Cada fase detalhará formatos e migrações antes de alterar o save.

## Histórico da arquitetura inicial

Na F0 existe um único assembly, StardewRobotics. SMAPI instancia ModEntry, fornece IModHelper e recebe uma mensagem via Monitor. Os catálogos i18n acompanham o manifesto. O build lê as referências do diretório do jogo e produz o pacote no projeto.

## Limites previstos no plano original

| Responsabilidade | Contrato previsto |
| --- | --- |
| Domínio C# | Identidade, modelos, tarefas, estados e regras de energia. Usará coordenadas de tiles e IDs próprios, sem Game1 ou tipos gráficos. |
| Integração | Eventos SMAPI, consulta de colisão e mapas, interação, tradução e renderização MonoGame. Resolver objetos do jogo somente no contexto do mapa atual. |
| Coordenação | Uma autoridade aplicará mutações. O agendador limitará buscas e trabalho por atualização, com fila e frequência configuráveis. |
| Dados | Persistir via API por save, com chave do mod e versão de esquema. Validar antes de substituir dados. Preservar dados de versão desconhecida e registrar erro. Descartar referências em memória ao voltar ao título. |

## Ciclo operacional previsto

Idle aguarda ativação. SearchingTask seleciona e, quando houver concorrência, reserva o alvo. Moving segue rota válida. Working revalida o alvo e aplica o efeito. Retorno à estação usa ReturningToStation e a recarga usa Charging. Blocked permite nova tentativa com intervalo limitado após obstáculo ou rota inviável. Disabled suspende o processamento até reativação. A política de retorno depende do modelo.

Revalidar colisão diante de obstáculo dinâmico e limitar o custo de replanejamento. Registrar transições excepcionais com ID do robô e mapa, evitando log por frame. Em transferências futuras, validar capacidade e origem antes de confirmar a remoção. Em multiplayer futuro, concentrar decisões no anfitrião.

## F1 — representação e ciclo de vida

O domínio mantém uma coleção por sessão com GUID, nome, modelo, bateria e coordenadas inteiras. O único mapa suportado é Farm, implícito no esquema 1. O adaptador SMAPI escolhe tiles usando consultas do mapa e uma busca local de oito candidatos, carrega uma textura compartilhada e desenha as entidades durante a renderização do mundo. A interação usa o tile apontado e a distância ao jogador.

SaveLoaded substitui a coleção inteira. Saving grava mudanças pela API de dados do save. ReturnedToTitle descarta a sessão. Dados com esquema ou campos inválidos desabilitam gravação até nova carga. A entidade é visual, independente dos objetos serializados pelo jogo. Os comandos não inserem objetos no mapa vanilla.

## F1 — correção do spawn 0.2.1

Separar a decisão de execução em uma política C# testável. O adaptador captura o contexto real do SMAPI, registra cada valor no recebimento e na conclusão e mantém no máximo um nome pendente na sessão. O tick examina somente pedidos pendentes. Identificar a fazenda externa pelo tipo Farm e pelo identificador canônico Farm, usando a instância atual para validar os tiles.

## F1 — fila de criação 0.2.2

A fila em memória recebe o tempo monotônico do adaptador. Cada avaliação verifica primeiro o vencimento. Um impedimento temporário conserva o nome e o prazo originais; uma conclusão retira o pedido antes de consultar tiles e criar o robô. Trocar de mapa, dia ou sessão limpa a fila. As notificações ocorrem na admissão e conclusão, sem repetição durante a espera.

## F3 — navegação entre mapas

Player.Warped sinaliza a transição após o warp local. Descartar rotas e reservas; efetivar chegada no próximo tick jogável, consultando o mapa vivo. Identificar por NameOrUniqueName e nível no MineShaft. Migrar esquema 1 (Farm implícito) para 2 com localização explícita por GUID. Nunca abrir o mapa anterior para resgatar um registro. Ao recarregar, reunir a frota no mapa do jogador, inclusive registros de mapas temporários extintos.

## F4 e F5 — transporte e gerenciamento

Usar Inventory do FarmerTeam com chave do mod e GUID no save nativo. O jogo serializa seus tipos Item; não criar um segundo formato de itens nem substituir um inventário em caso de erro. Reutilizar duas grades InventoryMenu. Cada clique conclui a transferência diretamente entre as grades, sem custódia temporária pelo cursor. O modo de espera pertence à entidade. Excluir aguardando da fila de chegada e reservar seu tile no movimento dos demais.

## Revisão 0.5.1

FarmBot valida a edição individual. RobotMenu mantém o rascunho fora da entidade até confirmar e sinaliza alteração para o ciclo de save existente. O esquema e as chaves de inventário continuam os da 0.5.0. A geometria do painel usa coordenadas da viewport de UI e mantém desenho e áreas de clique alinhados.

## Controle e colisão — 0.6.0

Entrada contextual pelo tile à frente; componentes navegáveis e teclado virtual nativos. Postfix na consulta de colisão de movimento adiciona bloqueio apenas ao fazendeiro local, com contato transitório por GUID. Nenhuma mudança no esquema de save.

## Missão de venda — 0.7.0

Verificação na montagem 1.6.15: Farm.shipItem também manipula a mochila do jogador. Usar Farm.getShippingBin(player) e inserir os objetos originais. GameLocation.Map chama updateMap; consultar somente mapas residentes já materializados. Player.Warped segue atendendo os acompanhantes comuns. Missão por GUID dentro do registro do robô; transições por etapa e coordenadas persistidas, caminho efêmero reconstruído. A* incremental e reservas por mapa compartilham o limite de 64 expansões por tick.

## Entrega 0.7.0

MissionTravel constrói um grafo dirigido de warps de jogador, ações Warp simples e portas de construções com interior residente. Usa uma busca em largura com conjunto visitado entre mapas. Cada trecho usa FarmRoute e FarmFollowers, com no máximo 64 expansões somadas por tick e alternância entre mapas. Só há mudança de mapa ao alcançar a saída e encontrar chegada livre. A construção ShippingBin fornece a posição atual; a descarga exige um tile vizinho transitável. Regiões temporárias, portas condicionais, interiores não residentes e transportes especiais não são simulados. No retorno, um destino indisponível mantém o robô no último mapa seguro até haver rota.

A missão fica no mesmo registro do robô e do save; a ausência do campo mantém o comportamento da 0.6.0. O checkpoint conserva fase, destino, GUID, progresso e depósito. A transferência bloqueia edição da carga durante a missão, adiciona a pilha original ao inventário nativo de remessas e limpa o slot de origem na mesma chamada. Se outra pilha falhar, as concluídas já saíram da carga. Cancelamento respeita transferências concluídas. Um bloqueio persistente na ida aciona retorno; bloqueios no retorno são reavaliados.

## Painel e venda seletiva — 0.8.0

Controles clicáveis nativos usam o mesmo identificador para desenho, hit-test e foco. Linhas da grade mantêm a coluna; cada aba lembra seu foco. Layout relativo à viewport de UI. Seleção editável só no menu. Na partida, registrar por slot a identidade de reserva e a assinatura nativa da pilha; revalidar antes de descarregar. Missões antigas sem lista conservam o envio integral da 0.7.0. Trajeto e pagamento usam o fluxo existente.

## Chapéu cosmético — 0.8.1

Um inventário nativo FarmerTeam separado por GUID guarda um chapéu por robô. A renderização lê o equipamento sem criar inventários, corta somente as linhas da antena no corpo e desenha o chapéu completo em camada independente. Navegação reutiliza as linhas da mochila na aba Configurações.

## Entrega individual de presentes — 0.9.0

Inspeção do Stardew Valley 1.6.15: NPC.receiveGift aplica qualidade, aniversário, gostos, onGiftGiven, estatísticas e contadores; os limites são verificados pelo chamador nativo. Separar a verificação da entrega e chamar receiveGift com o proprietário, atualização de limite e sem diálogo remoto. Usar envelope de missão compatível com vendas, assinatura da pilha, navegação existente e checkpoints para impedir repetição.

## Entrega 0.9.0

A entrega mantém a reserva enquanto o destinatário ou sua porta estão temporariamente indisponíveis. A chegada reavalia a posição do NPC antes de qualquer transação.

O campo opcional Gift no registro de missão identifica a entrega e conserva dono, aldeão, slot, contagem de verificações e recibo. Vendas antigas sem Gift mantêm a interpretação original. O robô protege a pilha por assinatura e token, entrega uma cópia de uma unidade com qualidade e consome uma da origem após confirmação nativa. Para presentes ordinários o recibo é o contador diário; para Stardrop Tea é o histórico daquele item para o destinatário. O chá utiliza a exceção nativa dos contadores. A chamada social e o consumo são síncronos na thread do jogo. Se código externo lançar exceção durante a chamada, a missão retém a unidade e impede uma segunda tentativa; alterações parciais de terceiros não são reversíveis pelo mod.

A busca usa a localização atual do NPC a cada dez ticks de simulação, com revalidação do mapa e distância cardinal de um tile. A ida tem teto de 1080 consultas e o ciclo inteiro, 2160. Ao exceder o limite de ida o robô retorna; se o próprio retorno continuar impossível até o teto total, ele aguarda no último mapa seguro. Festivais/mapas temporários, minas e portas condicionais continuam sujeitos às limitações da malha de navegação. A lista usa aldeões já conhecidos, socializáveis e aptos a receber presentes. Convites, pedidos românticos, objetos de missão e situações que poderiam acionar ciúmes dependem da interação pessoal. Uma entrega nativa pode animar brevemente o proprietário. A prévia omite gostos.


## Correção 0.9.1 — navegação em interiores

0.9.1: MissionTravel registra portas condicionais e avalia acesso em cada busca e travessia, sem executar ações que movam o jogador. Política pura de horários/amizade no domínio, contexto nativo no adaptador. Busca BFS filtra arestas inacessíveis e trechos localmente bloqueados. Portas internas usam abertura nativa apenas após autorização; nenhum subtipo de save novo. Cópia de trabalho derivada da exportação limpa 0.9.0, independente da oficina 0.10.0.


## Personalidade das animacoes

RobotAnimation no dominio calcula pose pura (quadro, deslocamento do corpo/cabeca) por distancia percorrida e relogio visual, com fase por GUID. O adaptador desenha corpo e cabeca separados na divisao existente do sprite; chapeus seguem o mesmo deslocamento. Coordenadas fisicas e profundidade continuam ancoradas nos pes. Nenhum asset novo nem campo persistido.

## Revisao visual: sombra e transacoes
Pose de transacao pura no dominio; estado visual transitorio no adaptador do mod. Usar textura de sombra e desenho de Item nativos, sem novos assets ou dependencias. Planejamento aguarda somente a duracao limitada do gesto; retorno existente continua depois.

## Correcao 0.9.1: entrega sem interferencia no jogador
Causa identificada no jogo 1.6: NPC.receiveGift anima o Farmer incondicionalmente, mesmo com showResponse=false; animateOnce substitui a animacao/callback corrente, incluindo finalizacao de ferramenta. GiftService aplicara somente os efeitos sociais usando onGiftGiven e changeFriendship nativos; nao restaurara flags nem snapshots do jogador. Calculo puro dos pontos no dominio; sem alteracao de save.


## 0.10.0 — Coleta automatica e combustivel
Campos opcionais retrocompativeis no FarmBot; politica diaria pura no dominio. Adaptador de debris no mod, transferencia transacional RobotCargo, metas temporarias no FarmFollowers. Claims locais por chunk, revalidacao na thread principal antes de retirar item. Excluir debris especiais/quest e itens atraidos pelo jogador. Cobranca adiada durante missoes para proteger carga reservada.


## 0.11.0 — Logística de baús

RobotSave mantém destinos. RobotMission usa MissionTravel; a transferência síncrona no host single-player revalida destino, conteúdo, capacidade e ocupação do baú antes de mover itens.

## 0.12.0 — Compras autônomas

Pedido e recibo persistem na missão. O adaptador consulta catálogo nativo e limita operações a mercadorias simples com preço monetário e sem ações especiais.

O carregamento agenda a criação inicial pelo posicionamento existente na fazenda. Sem espaço, tenta novamente.

## 0.12.1 — Android experimental

Compilação condicional Android usa a DLL do fork NRTnarathip. Domínio, inventário e missões são compartilhados.

## 0.12.2 — Entrada e baús
Validar foco e teclado em cadastro e renomeação, nome automático, aparência atual do baú, seleção da barra após fechar painel e regressões Desktop. Usar entrada e desenho nativos sem alterar estados do jogador. Compras, depósito e retirada confirmados pelo usuário em Android na versão anterior. Demais testes manuais continuam pendentes.

0.13.0 — Edifício nativo e mapa xTile servido pelo SMAPI. Progresso e dia da restauração acompanham RobotSave. Consultar o mapa real antes de colocar o edifício.

### 0.13.0 — Posicionamento da oficina

Usar a geometria da Farmhouse e separar colisão de movimento do critério nativo de construção.

### 0.13.0 — descoberta e restauração
Validar descoberta persistente pela fachada, opção no balcão da Robin mesmo sem recursos, pagamento único, entrada nativa no dia seguinte e resgate único após recarga. Preservar posição, saves e sistemas existentes.


### Navegação adaptativa

O adaptador fornece a câmera em coordenadas de mundo ao movimento por tile. O planejador reutiliza a primeira passagem enquanto origem, destino, acesso e topologia continuarem válidos.


### 0.13.0 — pontes e minas

MissionTravel indexa instâncias residentes por identidade de andar e valida as conexões na chegada. CanWalk consulta propriedades de colisão do mapa ativo.


### Mission routes across owner warps

The same per-map walker handles autonomous movement with or without the owner present. Owner arrival clears only following state. Passage completion invalidates the consumed leg.


### Colisão por robô

FarmBot persiste a opção. RobotMenu usa o mesmo fluxo de ativação para mouse, teclado, controle e toque. PushContact consulta a opção durante o movimento do jogador. A navegação e a colisão com o cenário mantêm seus fluxos atuais.

## Doações do Centro Comunitário
O plano persistido segue o pipeline de missões e a reserva de carga. A integração com os conjuntos e seus campos de rede fica no projeto do mod.

## Interface da beta

A apresentação usa Item.drawInMenu e layouts responsivos do painel existente. A mudança fica na camada de interface, com dados e transações das missões servindo como antes.


### Post-event reconciliation

A transient event latch survives map changes and input locks. After the event, reuse MapArrival and refresh mission planning against the final player location. Saved robot and mission state remain authoritative.


### Quality update
MissionTravel recognizes the native Community Center action and rechecks world unlock progression at traversal. The panel reuses its focus model and runtime textures.


### Reformulação dos painéis do robô

O painel virtualiza linhas inteiras dentro da área de conteúdo. IDs estáveis por linha separam o foco da posição visual e a renderização usa o SpriteBatch do jogo.

### Planejamento de logística
RobotMenu mantém destino, carga e revisão como etapas locais. ChestOrder e a execução da missão continuam responsáveis pelo deslocamento e pelas transferências físicas.

O ajuste visual da grade de presentes fica em RobotMenu. A seleção continua usando o índice real do inventário.

- Retorno de missão para andares da Caverna da Caveira usa o mapa da entrada como destino seguro. Esperas temporárias de presentes preservam a reserva e não consomem o limite de tentativas.
