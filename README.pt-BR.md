# Stardew Robotics

*Build. Customize. Automate.*

![FarmBot MK1](src/StardewRobotics/assets/farmbot-mk1.png)

[English](README.md) · [Downloads e notas de versão](https://github.com/JinMoriDann/StardewRobotics/releases)

Os companheiros FarmBot MK1 acompanham você por Stardew Valley, carregam seus próprios itens e executam tarefas enquanto você cuida da fazenda.

## Beta do Centro Comunitário

Baixe o [ZIP Desktop](beta/StardewRobotics-Desktop.zip) ou o [ZIP Android experimental](beta/StardewRobotics-Android.zip). Após aprender a ler o idioma dos Junimos, abra **Missões → Centro Comunitário** no painel do robô. O anfitrião pode doar itens do inventário do robô com uma pilha por requisito. Retire as recompensas e faça pessoalmente a última doação de cada sala. A validação em jogo está pendente.

## Instalar a versão 0.13.0 alpha

| Plataforma | Pacote | Requisitos |
| --- | --- | --- |
| Desktop | `StardewRobotics-Desktop.zip` | Stardew Valley 1.6.15 e [SMAPI](https://smapi.io/) 4.5.2 ou superior |
| Android (experimental) | `StardewRobotics-Android.zip` | Stardew Valley 1.6.15 e API 4.3.2 ou superior do [SMAPI Android da NRTnarathip](https://github.com/NRTnarathip/SMAPI-Android-1.6/releases) |

Faça backup do save e instale um pacote por dispositivo. Extraia o ZIP na pasta `Mods` do SMAPI e confira se existe `Mods/StardewRobotics/manifest.json`. Abra pelo SMAPI e carregue um save de um jogador. Ao atualizar, guarde uma cópia do `config.json`. No Android, confira a versão do SMAPI no log. Android Consolizer e Virtual Keyboard têm numeração própria.

## Restaurar o barracão de montagem

1. Procure o galpão abandonado perto da casa da fazenda e interaja com ele para descobri-lo.
2. Vá à carpintaria da Robin e selecione o conserto da oficina. Leve **500g, 50 madeiras e 25 pedras**.
3. Volte no dia seguinte e entre no galpão restaurado. Interaja com o FarmBot MK1 desativado para ativá-lo de graça.
4. Use a bancada para montar outros robôs. Cada um custa **20 madeiras, 10 pedras, 2 barras de cobre e 5 carvões**.

![Galpão abandonado](src/StardewRobotics/assets/workshop-abandoned.png) ![Oficina restaurada](src/StardewRobotics/assets/workshop.png)

## Usar o robô

Clique com o botão direito em um robô próximo, fique de frente para ele e pressione **A** no controle ou toque nele no Android. O painel tem três abas.

- **Inventário** tem 36 espaços por robô. Transfira pilhas inteiras ou unidades. No Android, selecione Pilha ou Unidade primeiro.
- **Missões** permite despachar produtos para venda, entregar presentes, depositar ou retirar itens de baús cadastrados e comprar em lojas compatíveis.
- **Configurações** permite renomear o robô, alternar entre Seguir e Aguardar, equipar chapéus e habilitar a coleta automática. A coleta consome **5 carvões por robô por dia** e é suspensa durante missões.

## Validação

Esta é uma versão alpha. As travessias simultâneas, a navegação em pontes e minas e os controles no Android ainda têm testes manuais pendentes. Consulte o [registro de testes](docs/TESTING.md), as [notas do Android](docs/ANDROID.md), o [histórico de alterações](docs/CHANGELOG.md) e a [licença](LICENSE).
