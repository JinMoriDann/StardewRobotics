# Roadmap

F4 e F5 implementadas em conjunto na versão 0.5.0. A validação manual de F3, F4 e F5 permanece pendente.

F3 implementada em 0.4.0 e disponível para validação manual. O acompanhamento dentro da fazenda e a permanência no mapa anterior da 0.3.0 foram confirmados pelo jogador.

## Primeira entrega jogável — plano vigente

| Fase | Entrega | Demonstração de aceite |
| --- | --- | --- |
| F0 | Infraestrutura | Aprovada no commit 7fc30c7. |
| F1 | Entidade robótica | Criação múltipla, GUIDs, tiles, inspeção em português, bateria e persistência no mesmo save confirmados. Pendências em TESTING.md. |
| F2 | Movimentação e acompanhamento | Autorizada com pendências da F1. Implementada em 0.3.0; seguimento, colisões e desempenho em jogo aguardam validação manual. |
| F3 | Transição entre mapas | Atravessar uma saída junto ao jogador, chegar em tile livre, manter o mesmo GUID e salvar o mapa correto. |
| F4 | Inventário e transferência | Mover itens nos dois sentidos entre mochila e 36 espaços por robô; após salvar e recarregar, conferir quantidades e atributos. |
| F5 | Interface e modos | Operar o inventário com as interações nativas; alternar seguir/aguardar, conservar o modo e respeitar a posição de espera ao trocar de mapa. |
| F6 | Testes integrados e primeira versão jogável | Completar o percurso seguir → mudar de mapa → transferir → aguardar → salvar → recarregar, em duas fazendas e nos dois idiomas. |

## Histórico — roadmap inicial F0–F9

A tabela abaixo registra o planejamento anterior à decisão pelo companheiro com inventário móvel.

| Fase | Entrega prevista | Demonstração para aceite |
| --- | --- | --- |
| F0 | Infraestrutura e documentação | Mod carrega e registra mensagem localizada |
| F1 | Entidade visual, posição e interação | Posicionar em tile válido e interagir com o robô |
| F2 | Movimento e pathfinding | Contornar obstáculo e tratar destino inacessível |
| F3 | Automação agrícola | Regar, semear e colher alvos elegíveis na área definida |
| F4 | Energia e estação | Debitar deslocamento e trabalho, retornar e recarregar conforme o modelo |
| F5 | Interface, inventário e persistência | Editar tarefas e área, consultar bateria e recuperar dados do save correto |
| F6 | Fabricação, melhorias e progressão | Construir e melhorar MK1–MK3 respeitando configuração e custos |
| F7 | Logística | Transportar entre baús, abastecer máquinas e recolher produtos sem duplicação |
| F8 | Central | Consultar e gerenciar a frota da fazenda |
| F9 | Balanceamento e publicação | Medir impacto, validar compatibilidade e auditar pacote público |

Detalhar coleta de recursos e cuidado de animais em especificações próprias antes de alocar sua implementação. Planejar a reserva de alvos antes de habilitar múltiplos trabalhadores concorrentes.

No plano original, a persistência básica foi antecipada para a F1.

## Public alpha

The [public development stages](PUBLIC-ROADMAP.md) extend the companion roadmap and carry no release dates.
