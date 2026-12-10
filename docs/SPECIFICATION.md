# Especificação

## Objetivo vigente

O jogador leva um companheiro robótico à fazenda e aos demais mapas, guarda itens nele e os recupera durante o percurso. O FarmBot conserva sua identidade visual, GUID e comandos de debug. O primeiro lançamento jogável destina-se ao singleplayer, em português brasileiro e inglês.

Ao concluir a F6, cada robô oferece 36 espaços e transferências nos dois sentidos, inclusive pilhas parciais. Inventário cheio deve devolver o excedente à origem. Preservar quantidade, qualidade e atributos ao mover itens e ao reabrir o save. O menu segue os controles e a aparência do inventário do jogo. Em seguir, o companheiro acompanha o jogador inclusive nas transições de mapa; em aguardar, permanece onde foi deixado. Identidade, configuração de comportamento, localização e inventário pertencem ao save ativo.

Bateria continua como dado legado da F1. Consumo energético, drivers, melhorias de hardware, combate, agricultura automática, fabricação, construções personalizadas, SCADA e multiplayer são possibilidades futuras. A implementação atual abrange somente as fases do roadmap vigente.

## F2 — contrato de acompanhamento na fazenda

| ID | Comportamento observável na mesma fazenda | Verificação planejada |
| --- | --- | --- |
| F2-01 | Ao ultrapassar a distância máxima, iniciar acompanhamento automático. Ao atingir a mínima, parar; entre ambas, manter a decisão anterior. | Caminhar, parar e inverter a direção junto ao limite. Nenhuma oscilação com o jogador parado. |
| F2-02 | Deslocar o sprite continuamente entre centros de tiles com velocidade limitada pelo tempo de jogo. Animar norte, sul, leste e oeste enquanto anda e manter pose estável ao parar. | Percorrer um quadrado com câmera em movimento; observar pés, direção e cadência. |
| F2-03 | Escolher destino caminhável próximo ao jogador, contornar cerca e água, revalidar a próxima passagem diante de animal ou objeto móvel. | Bloquear a passagem durante o trajeto; observar desvio ou parada antes da colisão. |
| F2-04 | Se o destino ficar inacessível ou faltar progresso, interromper avanço, limitar tentativas e retomar quando surgir uma abertura. | Fechar e reabrir um corredor; o robô deve permanecer em tile válido e recuperar o seguimento. |
| F2-05 | Limitar buscas por atualização para toda a frota. Renderizar e interpolar sem disparar novas buscas por frame. | Medir expansões, frequência e tempo de atualização em rota livre e sem saída com 1 e 5 robôs. |
| F2-06 | Revalidar o mapa antes de mover. Ao jogador sair da fazenda, suspender e descartar rotas. Ao voltar, retomar do último tile válido. | Sair e voltar, salvar/recarregar e verificar GUID, tile, interação e comandos da F1. Transições do companheiro pertencem à F3. |

Parâmetros iniciais propostos para o protótipo: distância Manhattan mínima de 1 tile e máxima de 3 tiles. A máxima dispara a perseguição; um obstáculo pode manter uma separação maior. Ajustar os valores após medir o comportamento no jogo.

## F0 • contrato de carregamento

| ID | Critério de aceitação | Verificação |
| --- | --- | --- |
| F0-01 | Ambiente, versões, fontes e dependências reproduzíveis registrados | Conferir README, TESTING e projeto |
| F0-02 | Projeto C# net6.0 compila usando referências da instalação e gera pacote independente | Restore, build Release e inspeção do ZIP |
| F0-03 | SMAPI reconhece o ID e a DLL e registra uma mensagem de inicialização por carga | Inicializar até o menu com pasta de mods isolada e conferir log |
| F0-04 | Mensagem disponível em inglês e português brasileiro | Comparar chaves e valores, observar a mensagem no idioma usado no teste |
| F0-05 | A entrada não registra processamento de jogo nem acessa saves | Inspecionar ModEntry e o conteúdo do pacote |

## Histórico — escopo de automação do plano inicial

Cada robô terá ID estável, nome editável, modelo, localização e tile, estado, bateria, inventário, área permitida, tarefas, velocidade e referência à estação. MK1 terá alcance e autonomia limitados. MK2 ampliará autonomia e inventário e permitirá retorno automático para recarga. MK3 ganhará velocidade, capacidade logística e múltiplas funções. Valores serão definidos em configuração na fase responsável.

Tarefas agrícolas incluem regar, plantar e colher. A coleta de recursos e o cuidado de animais exigirão regras próprias para alvos válidos. A logística moverá itens entre baús e abastecerá e esvaziará máquinas. Antes do trabalho concorrente, reservar cada alvo e liberar a reserva ao concluir, cancelar, bloquear ou descarregar o mapa.

Movimento e trabalho consumirão energia. Estações serão a primeira fonte de recarga. A interface individual permitirá escolher tarefas e área, consultar bateria e abrir inventário. Uma central reunirá as informações da frota na F8.

## Entrada da F1

Requer F0-01 a F0-05 verificados, pedido do responsável e especificação da F1 com método de posicionamento, tile válido/inválido, mapa, interação e descarregamento. Planejar testes de renderização, interação e isolamento entre sessões antes de implementar o primeiro robô.

## F1 — FarmBot MK1

F0 aceita manualmente em 03/12/2026 (7fc30c7). F1 autorizada para singleplayer.

| ID | Critério observável |
| --- | --- |
| F1-01 | robot_spawn [nome] na fazenda externa cria um MK1 com GUID, nome padrão FarmBot MK1 ou nome informado, tile fixo e bateria de 100%. |
| F1-02 | Procurar o tile de frente e depois os demais vizinhos imediatos. Rejeitar limites, água, colisões, plantações, entidades e tiles de outros robôs. Fora da fazenda ou sem vaga, explicar e preservar a lista. |
| F1-03 | Desenhar sprite original ancorado ao tile da fazenda. Clique direito no robô adjacente abre diálogo localizado com nome, modelo, ID, posição e bateria. |
| F1-04 | robot_remove <GUID> remove somente o alvo do save ativo. ID inválido ou ausente produz orientação, sem mutação. |
| F1-05 | Após dormir e recarregar, manter identidade, posição, nome, modelo e bateria. Alternar saves A/B na mesma sessão deve manter populações independentes, inclusive remoções. |
| F1-06 | Distribuir sprite, catálogos inglês/pt-BR, DLL e manifesto. Bloquear operações fora de singleplayer e preservar dados ilegíveis ou com esquema desconhecido. |

F2 depende de aprovação explícita. A persistência básica passa da F5 para a F1. O plano daquela revisão concentrava inventário e interface na F5. O roadmap vigente divide essas entregas entre F4 e F5.

## F1 — correção do spawn 0.2.1

Aceite 0.2.1: o comando registra cada condição avaliada. Se a janela estiver inativa ou o jogo pausado na fazenda, reter um pedido até o primeiro tick apto. Mundo indisponível, multiplayer, save indisponível, mapa incorreto e evento impedem a criação. Menu ou diálogo ativo com a janela em foco também impedem. Reavaliar todos os guardas e os oito tiles antes de criar exatamente um robô. Cancelar na troca de mapa, dia ou sessão.

## F1 — fila de criação 0.2.2

O pedido pode aguardar foco, pausa, menu, diálogo, evento ou jogador indisponível na mesma fazenda e sessão. Expira após 60 segundos reais. robot_spawn_cancel cancela o pedido. A tecla DebugSpawnKey (F8 por padrão) e o console usam as mesmas verificações. Um pedido ocupa uma única vaga e pode criar no máximo um robô.

## Autorização da F2

O responsável autorizou explicitamente executar F2-01 a F2-06 apesar das pendências manuais da F1. A versão alvo é 0.3.0. O escopo de movimento termina no exterior da fazenda.

## F3 — navegação entre mapas

F3 autorizada. Após warp local, reunir os mesmos GUIDs no mapa atual, em tiles livres próximos à chegada. Suportar interiores, exteriores e andares de mina. Se faltar espaço, preservar os registros na origem e tentar novamente. O clique e a navegação usam somente o mapa ativo. robot_list consulta todo o save; robot_remove_nearest exige prévia, distância Manhattan até 3 e confirmação do GUID.

## F4 e F5 — transporte e gerenciamento

Cada GUID oferece 36 slots por save. O menu apresenta nome, modelo, bateria, mochila, carga e modo em inglês e português. Clique esquerdo transfere a pilha, direito transfere uma unidade. Só cabe a quantidade aceita pelo destino. Preservar itens indivisíveis por referência e propriedades de pilhas ao dividir. Carga ocupada impede ambas as remoções. Seguir é o padrão para saves anteriores; aguardar conserva mapa e tile até reativação.

## Revisão 0.5.1

O botão Editar ao lado do nome abre um rascunho. Confirmar aplica de 1 a 24 caracteres após aparar espaços, com o alfabeto de nomes já suportado. Cancelar, Escape e fechamento externo descartam o rascunho. A identidade, o modo e a carga continuam vinculados ao GUID. Nomes antigos continuam legíveis. O painel distingue nome, modelo, bateria, carga (slots ocupados/capacidade) e mochila. Títulos, números e instruções devem caber nas áreas reservadas em PT e EN após redimensionamento ou mudança de escala.

## Controle e colisão — 0.6.0

Ação diante do robô abre o painel; direcional e analógico navegam carga, mochila, edição e modo. A transfere pilha, X transfere unidade, B fecha. Teclado virtual para edição. Pressão contínua por meio segundo libera apenas o robô tocado.

## Missão de venda — 0.7.0

Enviar para venda mostra a quantidade de unidades elegíveis e exige confirmação. O robô suspende o seguimento, percorre mapas estáveis residentes por conexões conhecidas, descarrega junto à construção ShippingBin e retorna ao jogador atual. Cancelar inicia retorno, preservando a carga restante. Rotas indisponíveis devem indicar bloqueio. O pagamento ocorre no fechamento nativo do dia.

## Painel e venda seletiva — 0.8.0

Três abas com cabeçalho comum. Inventário transfere pilhas/unidades; Venda seleciona somente pilhas elegíveis, mostra unidades e estimativa nativa, exige confirmação e vincula o despacho às pilhas autorizadas. Configurações permite nome, modo e desmonte confirmado e protegido. LB/RB, direcional/analógico, A/X/B e teclado devem acessar as operações e devolver foco à origem ao fechar diálogos.

## Chapéu cosmético — 0.8.1

Configurações permite equipar um Hat real da mochila, trocar devolvendo o anterior ao slot de origem e retirar para espaço livre. Mochila cheia impede retirada. O chapéu acompanha o robô em quatro direções na escala do fazendeiro; a antena fica oculta. Equipamento bloqueia desmonte e permanece fora da carga e das remessas.

## Entrega individual de presentes — 0.9.0

Quarta aba: escolher aldeão conhecido pelo nome/retrato, escolher uma pilha da carga, confirmar uma unidade ou cancelar. Entregar apenas em tile adjacente no mesmo mapa residente. Revalidar dono, amizade, disponibilidade, item e limites no instante da entrega. Retornar com a unidade intacta quando o acesso expirar. O jogador recebe os efeitos da entrega ordinária; itens com uso social especial ficam fora do escopo.

## Public alpha

Public alpha distribution requires a clean historical export, MIT terms for original code, bilingual installation guidance, a verified six-file ZIP and PR-only main.


## Correção 0.9.1 — navegação em interiores

Escopo 0.9.1: corrigir exclusivamente viagens autônomas de presentes. Reconhecer Warp e LockedDoorWarp, carregar destinos conhecidos pelas portas, aplicar regras nativas 1.6.15 do proprietário (horários, amizade, festivais, chave da cidade e exceções nativas), revalidar antes de cruzar, procurar alternativas e recalcular destino móvel. Aguardar bloqueios temporários, preservar presente em cancelamento e continuar retorno até reencontrar proprietário, sem teleporte fora de transições. Portas especiais desconhecidas permanecem bloqueadas. Critérios: entrada permitida; fechamento/amigo insuficiente negados; alternativa livre escolhida; alvo móvel replanejado; inventário íntegro; retorno e logs sem spam.


## Personalidade das animacoes

Escopo autorizado: mais personalidade na caminhada e em repouso, mantendo sprite e paleta atuais. Passos com poses de apoio, leve oscilacao vertical e movimentos ocasionais da cabeca; chapeu acompanha a cabeca. Animacao visual independente por robo, pausada junto da simulacao. Sem alterar colisao, velocidade, missoes, inventario ou saves.

## Revisao visual: sombra e transacoes
Sombra nativa fixa nos pes; caminhada sem saltos do corpo. Venda e presente ganham gesto curto e item visivel somente depois do sucesso. Pausa cosmetica de 1,2 s antes do retorno, sem repetir transacoes, alterar saves ou controles. Validar quatro direcoes, chapeus, pausa e falha sem animacao de sucesso.

## Correcao 0.9.1: entrega sem interferencia no jogador
Escopo: corrigir apenas a entrega autonoma 0.9.1. A transacao social deve manter gosto, qualidade, aniversario, conjuge, historico, cotas, estatisticas e eventos nativos, sem chamar a apresentacao presencial. Aceite: movimento, ferramenta, animacao/callback, mapa, interface e dialogo do proprietario permanecem intactos em seis cenarios; consumo unico e retorno existentes preservados.


## 0.10.0 — Coleta automatica e combustivel
Coleta opcional por robo (padrao desligado), raio Manhattan 4, deslocamento fisico no mapa do dono; seguir tem prioridade acima de 3 tiles. Suspender durante missao/espera. Combustivel: 5 carvoes do proprio inventario por dia, pagamento atomico e data persistida, sem recobranca em toggle/reload; renovar no novo dia, retomar apos abastecer. Preservar itens e arbitragem nativa do jogador. EN/PT e controle/mouse/teclado. Sem novas dependencias/publicacao. Preservar pendencias manuais 0.9.1.


## 0.11.0 — Logística de baús

Central com inventário, missões e configurações. Cadastro por proprietário, mapa, tile e identidade do baú. Depósito e retirada sem combustível, seleção por quantidade e transferência somente na chegada adjacente. Sobras ficam na origem.

## 0.12.0 — Compras autônomas

O jogador confirma produtos, quantidades e teto incluindo taxa única de 100g. Só há débito junto ao balcão, por itens entregues.

Catalogo desta fase: sementes e uma selecao de mercadorias comuns com preco em ouro e estoque ilimitado. Ofertas finitas ficam fora porque sua baixa compartilhada nao foi validada fora da interface nativa. Receitas, servicos, trocas e efeitos especiais ficam fora. A disponibilidade por vendedor e balcao requer validacao manual nas seis lojas.

Ao carregar um save solo sem robôs, um MK1 aparece em terreno livre da fazenda. Saves com robôs mantêm sua população.

## 0.12.1 — Android experimental

Android experimental: abrir o painel tocando no robô adjacente, acessar missões, alternar unidade/pilha. Spawn de teste opcional. Desktop mantém SMAPI 4.5.2.

## 0.12.2 — Entrada e baús
Validar foco e teclado em cadastro e renomeação, nome automático, aparência atual do baú, seleção da barra após fechar painel e regressões Desktop. Usar entrada e desenho nativos sem alterar estados do jogador. Compras, depósito e retirada confirmados pelo usuário em Android na versão anterior. Demais testes manuais continuam pendentes.

0.13.0 — Galpão encontrado na fazenda, restauração com Robin (500g, 50 madeiras, 25 pedras, um dia), resgate único e fabricação local (20 madeiras, 10 pedras, 2 barras de cobre, 5 carvões). Ações canceladas ou sem espaço preservam recursos. Sem criação automática.

### 0.13.0 — Posicionamento da oficina

Exterior 2×2, porta acessível, fundo da casa preferencial e alternativa próxima. Preservar terreno e interior.

### 0.13.0 — descoberta e restauração
Validar descoberta persistente pela fachada, opção no balcão da Robin mesmo sem recursos, pagamento único, entrada nativa no dia seguinte e resgate único após recarga. Preservar posição, saves e sistemas existentes.


### Navegação adaptativa

Missões e retorno usam velocidade base na câmera e em sua margem de aproximação, 2× fora dela e 3× em outro mapa. Cada passo continua limitado ao próximo tile reservado.


### 0.13.0 — pontes e minas

Pontes usam o piso e as barreiras atuais. Missões na mina regular usam apenas escadas de saída e entradas de andares residentes acessíveis. Sem geração de andares.


### Mission routes across owner warps

Active missions retain their route when the owner changes maps. Each robot passage validates the remaining route. A stalled walking route is retried separately from access waits.


### Colisão por robô

Nas configurações individuais, Colisão com o jogador vem ativada em robôs novos e saves antigos. O botão alterna imediatamente a passagem física e persiste no próximo salvamento do jogo. Ligada, mantém a liberação após insistência.

## Beta do Centro Comunitário
Doações de itens por missão física, com reserva, critérios nativos de ingredientes e retorno. O jogador retira recompensas e conclui a última entrega de cada sala para disparar a sequência nativa.

## Interface da beta

O painel destaca itens com sprites nativos em compras, logística e doações. Centro Comunitário mostra sala, progresso do conjunto, qualidade e estado da seleção; os comandos e reservas existentes continuam disponíveis.


### Native events and robot travel

Pause robot movement, collection and mission execution during native events. On the first playable tick, reconcile followers against the final player map, whether the event ended normally or was skipped. Preserve robot identity, cargo and saved mission phase.


### Quality update
Autonomous donations must route through the native Town door after its unlock, including trips originating on the Farm. The robot panel should expose mission status and visually distinguish commands using native graphics.


### Reformulação dos painéis do robô

Listas e grades com seleção direta, ações fixas, rolagem por roda, arraste e foco. Configurar uma missão continua sem transferir recursos.

### Planejamento de logística
Escolher um baú, montar a carga com quantidades por item e revisar antes do envio. Voltar preserva a carga até trocar o destino. Baús inválidos e quantidades indisponíveis impedem a confirmação.

Presentes: mesma grade de 12 × 3 e mesma renderização do inventário normal. A lista de destinatários fica abaixo. Um destinatário temporariamente indisponível não cancela a entrega nem consome o presente.

- Presentes usam a grade padrão do inventário. A ida ao destinatário é independente da localização do dono. Na Caverna da Caveira, o robô aguarda na entrada ao retornar, sem gerar andares.
