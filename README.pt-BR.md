# Stardew Robotics

*Your farm. Your robots. Your future.*

![Alpha](https://img.shields.io/badge/status-alpha-orange) ![Version](https://img.shields.io/badge/version-0.9.0-blue) ![Code license](https://img.shields.io/badge/code-MIT-green)

![FarmBot MK1](src/StardewRobotics/assets/farmbot-mk1.png)

[English](README.md) · [**Baixar o mod instalável**](https://github.com/JinMoriDann/StardewRobotics/releases/download/v0.9.0/StardewRobotics-0.9.0.zip) · [Releases](https://github.com/JinMoriDann/StardewRobotics/releases)

O FarmBot MK1 acompanha você, carrega itens e faz viagens por conta própria. Esta versão alpha para singleplayer é o primeiro passo rumo a uma oficina de robótica na fazenda.

## Instalação

Use Stardew Valley para PC 1.6.15 com SMAPI 4.5.2 como referência. Baixe o [SMAPI](https://smapi.io/), extraia, execute o instalador para seu sistema e selecione instalar. Extraia StardewRobotics-0.9.0.zip na pasta Mods. Confira Mods/StardewRobotics/manifest.json e inicie pelo SMAPI. Os arquivos “Source code” são para desenvolvimento.

## Como jogar


Na versão 0.9.0, abra o robô com clique direito ou fique de frente para ele e pressione **A**. Use **LB/RB**, **Tab** ou clique nos títulos para alternar entre as quatro abas.

- **Inventário** mostra os 36 espaços do robô e a mochila. **A**, Enter ou clique esquerdo transfere uma pilha. **X**, Espaço ou clique direito transfere uma unidade.
- **Venda** permite marcar pilhas individualmente ou selecionar tudo. Confira as unidades e a estimativa, escolha **Enviar para venda** e confirme. O robô vai até a caixa e volta ao jogador. A remessa é paga no fechamento do dia. A mesma aba permite cancelar durante a missão.
- **Configurações** permite renomear, alternar o acompanhamento e desmontar um robô vazio e livre de missão. Na mochila dessa aba, selecione um chapéu para equipar ou trocar. Selecione o slot equipado para devolver o chapéu à mochila. Retire o chapéu antes de confirmar o desmonte.

- **Presentes** permite escolher um aldeão conhecido pelo retrato e uma pilha da carga. Confirme o envio de uma unidade. O robô procura o aldeão, entrega quando está ao lado dele e retorna. Durante o percurso, a aba permite cancelar.

O direcional, o analógico e as setas movem o foco. **B** ou **Esc** retorna. Para atravessar o robô, mantenha a direção pressionada por cerca de meio segundo.

A tecla de debug F8 cria um FarmBot com nome padrão. Para trocar a tecla, edite `DebugSpawnKey` em `StardewRobotics/config.json` no perfil de mods e reinicie o jogo. `robot_spawn_cancel` cancela um pedido em espera.

Use `robot_spawn Lata` no console SMAPI enquanto estiver no exterior da fazenda. Clique com o botão direito no tile aos pés do robô, a até um tile de distância. Para removê-lo, use `robot_remove` seguido do ID completo mostrado no console. As mudanças são gravadas ao salvar o dia.


Use também robot_list para consultar nomes, mapas e GUIDs. O robô desvia de obstáculos, atravessa mapas acessíveis e mantém inventário, modo, nome e equipamento por save. Interface em português brasileiro e inglês.

## Validação e próximos passos

O relatório 0.9.0 registra 147 verificações automatizadas. Foram observados no jogo acompanhamento, viagens entre mapas comuns, transferências, persistência após dormir e missão de venda com retorno ao jogador em movimento. A abertura pelo controle foi confirmada. Chapéus, navegação completa por controle, entrega social e ganho exato de amizade ainda exigem validação. Minas dinâmicas e rotas inacessíveis limitam missões. Veja o [histórico de testes](docs/TESTING.md).

[Roadmap](docs/PUBLIC-ROADMAP.md) · [Bugs e sugestões](https://github.com/JinMoriDann/StardewRobotics/issues/new/choose) · [Contribuir](CONTRIBUTING.md)

Criado por Caio Pariz. Stardew Valley pertence aos seus titulares. A integração utiliza SMAPI e ModBuildConfig. A imagem acima é o sprite do mod.
