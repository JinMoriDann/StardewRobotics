# Especificação

## F0 • contrato de carregamento

| ID | Critério de aceitação | Verificação |
| --- | --- | --- |
| F0-01 | Ambiente, versões, fontes e dependências reproduzíveis registrados | Conferir README, TESTING e projeto |
| F0-02 | Projeto C# net6.0 compila usando referências da instalação e gera pacote independente | Restore, build Release e inspeção do ZIP |
| F0-03 | SMAPI reconhece o ID e a DLL e registra uma mensagem de inicialização por carga | Inicializar até o menu com pasta de mods isolada e conferir log |
| F0-04 | Mensagem disponível em inglês e português brasileiro | Comparar chaves e valores, observar a mensagem no idioma usado no teste |
| F0-05 | A entrada não registra processamento de jogo nem acessa saves | Inspecionar ModEntry e o conteúdo do pacote |

## Escopo funcional futuro

Cada robô terá ID estável, nome editável, modelo, localização e tile, estado, bateria, inventário, área permitida, tarefas, velocidade e referência à estação. MK1 terá alcance e autonomia limitados. MK2 ampliará autonomia e inventário e permitirá retorno automático para recarga. MK3 ganhará velocidade, capacidade logística e múltiplas funções. Valores serão definidos em configuração na fase responsável.

Tarefas agrícolas incluem regar, plantar e colher. A coleta de recursos e o cuidado de animais exigirão regras próprias para alvos válidos. A logística moverá itens entre baús e abastecerá e esvaziará máquinas. Antes do trabalho concorrente, reservar cada alvo e liberar a reserva ao concluir, cancelar, bloquear ou descarregar o mapa.

Movimento e trabalho consumirão energia. Estações serão a primeira fonte de recarga. A interface individual permitirá escolher tarefas e área, consultar bateria e abrir inventário. Uma central reunirá as informações da frota na F8.

## Entrada da F1

Requer F0-01 a F0-05 verificados, pedido do responsável e especificação da F1 com método de posicionamento, tile válido/inválido, mapa, interação e descarregamento. Planejar testes de renderização, interação e isolamento entre sessões antes de implementar o primeiro robô.
