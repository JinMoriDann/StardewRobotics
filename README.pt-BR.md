<div align="center">

# Stardew Robotics

<img src="src/StardewRobotics/assets/farmbot-mk1.png" width="96" alt="FarmBot MK1 — sprite original do robô do mod">

**Build. Customize. Automate.**

![Versão](https://img.shields.io/badge/version-0.9.0-blue)
![Alpha experimental](https://img.shields.io/badge/status-experimental_alpha-orange)
[![Licença MIT](https://img.shields.io/badge/license-MIT-green)](LICENSE)

[![Baixar Stardew Robotics](https://img.shields.io/badge/Baixar-StardewRobotics.zip-2ea44f?style=for-the-badge&logo=github)](https://github.com/JinMoriDann/StardewRobotics/releases/download/v0.9.0/StardewRobotics.zip)

[English](README.md) · [Notas da versão](https://github.com/JinMoriDann/StardewRobotics/releases/tag/v0.9.0) · [Relatar problema](https://github.com/JinMoriDann/StardewRobotics/issues/new/choose)

</div>

Leve uma companhia robótica para a fazenda. Seu **FarmBot MK1** acompanha você, carrega uma segunda mochila, leva mercadorias selecionadas à caixa de remessas e entrega presentes aos aldeões.

**A 0.9.0 é uma alpha experimental para singleplayer.** Faça backup dos saves antes de experimentar. Automação agrícola, oficina de robótica e progressão de fabricação são planos futuros; por enquanto, o robô é criado com uma tecla de debug ou comando no console.

## Requisitos

| Requisito | Ambiente de referência |
| --- | --- |
| Stardew Valley | PC, versão 1.6.15 |
| SMAPI | 4.5.2 ou superior; [instalar SMAPI](https://smapi.io/) |
| Modo de jogo | Singleplayer; multiplayer sem validação |
| Outros mods | Nenhuma dependência adicional de mod |

As evidências locais usam Windows. Linux, macOS e outras versões do jogo/SMAPI continuam sem validação. Jogadores não precisam compilar nem baixar o código-fonte.

## Instale em quatro passos

1. Instale o [SMAPI](https://smapi.io/): extraia o download, execute o instalador do seu sistema e siga as instruções.
2. Baixe **StardewRobotics.zip** pelo botão verde acima ou em **Assets**, na página da versão. Os downloads separados **Source code** do GitHub são para desenvolvimento.
3. Extraia o ZIP na pasta **Mods** do jogo. O resultado deve ser `Mods/StardewRobotics/manifest.json`, ao lado de `StardewRobotics.dll`. Evite uma pasta extra dentro de outra.
4. Inicie pelo **SMAPI** e abra seu save com backup.

Para atualizar, feche o jogo e substitua os arquivos do mod. Guarde uma cópia dos saves e de qualquer `config.json` personalizado. Antes de desinstalar, retire os itens e chapéus dos robôs e faça backup do save.

## Conheça seu FarmBot

Na área externa da fazenda, pressione **F8** ou digite `robot_spawn Lata` no console SMAPI. Clique com o botão direito nos pés do robô ou fique de frente para ele e pressione **A** no controle. Troque as abas com **LB/RB**, **Tab** ou pelos títulos. Navegue com direcional, analógico ou setas; **B/Esc** volta.

| Aba | O que fazer |
| --- | --- |
| Inventário | Carregue 36 pilhas por robô. A, Enter ou clique esquerdo transfere uma pilha; X, Espaço ou clique direito transfere uma unidade. |
| Venda | Selecione pilhas, confira a estimativa e confirme. O robô deposita na caixa da fazenda e retorna. O pagamento ocorre durante a noite. |
| Configurações | Renomeie, alterne Seguir/Esperar e equipe um chapéu nativo. Desmonte apenas um robô vazio, sem equipamento e sem missão ativa. |
| Presentes | Escolha um aldeão conhecido e uma pilha da carga; confirme uma unidade. O robô procura o destinatário, entrega e retorna. É possível cancelar durante a viagem. |

Os robôs desviam de obstáculos, atravessam transições suportadas entre mapas e cedem passagem após contato contínuo breve. Nome, equipamento e carga ficam associados ao save. Inclui inglês e português brasileiro.

`robot_list` mostra IDs e locais; `robot_spawn_cancel` cancela uma criação em espera. `robot_remove` seguido do GUID completo seleciona um robô. Para trocar F8, altere `DebugSpawnKey` no `config.json` e reinicie o jogo.

## Testado e pendente

**Passaram 147 verificações locais completas e 93 portáteis.** Evidências anteriores no jogo cobrem acompanhamento, transições comuns, transferências, inventários separados, persistência após dormir e venda com retorno ao jogador em movimento. A abertura do painel pelo controle foi observada.

Continuam pendentes: navegação completa com controle físico, aparência dos chapéus, efeitos de amizade e limites dos presentes nativos, inventário após reiniciar completamente o jogo e minas dinâmicas/rotas inacessíveis. As verificações automatizadas não substituem esses testes. Veja as [evidências](docs/TESTING.md) e as [notas 0.9.0](docs/RELEASE-0.9.0.md).

## Explore o projeto

[Roadmap público](docs/PUBLIC-ROADMAP.md) · [Histórico](docs/CHANGELOG.md) · [Compilar e contribuir](CONTRIBUTING.md) · [Estrutura para Nexus](docs/NEXUS.md) · [Segurança](SECURITY.md) · [Convivência](CODE_OF_CONDUCT.md)

Criado por **Caio Pariz / JinMoriDann**. O cabeçalho usa o sprite real do mod. Ainda não foram publicadas capturas ou GIFs de gameplay; são bem-vindos [registros reais sem dados pessoais](docs/media/README.md).

O material original do projeto usa a [licença MIT](LICENSE). Stardew Valley pertence a ConcernedApe e aos respectivos titulares. SMAPI e ModBuildConfig são projetos independentes; suas dependências e os arquivos do jogo não são distribuídos neste download.
