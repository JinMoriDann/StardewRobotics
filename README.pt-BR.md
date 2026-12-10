<div align="center">

<img src="src/StardewRobotics/assets/farmbot-mk1.png" alt="FarmBot MK1" width="96" />

# Stardew Robotics

### Build. Customize. Automate.

**Seu novo companheiro de fazenda chegou.**

[![Release](https://img.shields.io/badge/alpha-v0.13.0-E6A23C?style=flat-square)](https://github.com/JinMoriDann/StardewRobotics/releases/tag/v0.13.0)
[![SMAPI](https://img.shields.io/badge/SMAPI-4.5.2%2B-5B8C5A?style=flat-square)](https://smapi.io/)
[![Stardew Valley](https://img.shields.io/badge/Stardew%20Valley-1.6.15-8B5E3C?style=flat-square)](https://www.stardewvalley.net/)
[![License](https://img.shields.io/github/license/JinMoriDann/StardewRobotics?style=flat-square&color=5B8C5A)](LICENSE)
[![Issues](https://img.shields.io/github/issues/JinMoriDann/StardewRobotics?style=flat-square)](https://github.com/JinMoriDann/StardewRobotics/issues)
[![Downloads](https://img.shields.io/github/downloads/JinMoriDann/StardewRobotics/total?style=flat-square&color=4C91BF)](https://github.com/JinMoriDann/StardewRobotics/releases)

**[Baixar o mod](https://github.com/JinMoriDann/StardewRobotics/releases/tag/v0.13.0) · [Roadmap](docs/PUBLIC-ROADMAP.md) · [Reportar um problema](https://github.com/JinMoriDann/StardewRobotics/issues/new/choose) · [English](README.md)**

</div>

---

## 🌱 Uma pequena ajuda faz toda a diferença

Stardew Robotics adiciona companheiros robóticos ao Stardew Valley. Conheça o **FarmBot MK1**: um pequeno robô que acompanha você, carrega seus itens e executa tarefas enquanto você cuida da fazenda.

Comece restaurando uma oficina abandonada com a Robin e monte sua própria frota — um FarmBot de cada vez.

> [!IMPORTANT]
> **Alpha experimental:** a versão atual é destinada a saves de um jogador. O suporte a Android é experimental. Faça backup do save antes de instalar ou atualizar.

## 🤖 O que seu FarmBot pode fazer?

| Funcionalidade | Descrição |
| :--- | :--- |
| 🧭 Companheiro | Acompanha você pelos mapas suportados ou aguarda onde foi deixado. |
| 🎒 Inventário móvel | Carrega 36 pilhas por robô; transfira pilhas inteiras ou unidades. |
| 📦 Remessas | Envia produtos selecionados para a caixa de remessas. |
| 🎁 Presentes | Entrega um presente selecionado a um aldeão. |
| 🗃️ Logística de baús | Deposita ou retira itens de baús cadastrados. |
| 🛒 Compras | Compra produtos selecionados em lojas compatíveis dentro do orçamento. |
| 🌾 Coleta | Recolhe itens soltos próximos por 5 carvões por robô por dia; pausa durante missões. |
| 🎩 Personalização | Dê um nome a cada robô e equipe chapéus. |
| 🛠️ Oficina | Descubra, restaure e monte novos FarmBots. |

## ⬇️ Download e instalação

| Plataforma | Download | Requisitos |
| :--- | :--- | :--- |
| 🖥️ Desktop | [ZIP Desktop](https://github.com/JinMoriDann/StardewRobotics/releases/download/v0.13.0/StardewRobotics-Desktop.zip) | Stardew Valley 1.6.15 · [SMAPI](https://smapi.io/) 4.5.2+ |
| 📱 Android (experimental) | [ZIP Android](https://github.com/JinMoriDann/StardewRobotics/releases/download/v0.13.0/StardewRobotics-Android.zip) | Stardew Valley 1.6.15 · API 4.3.2+ do [SMAPI Android da NRTnarathip](https://github.com/NRTnarathip/SMAPI-Android-1.6/releases) |

1. Faça backup do save e instale o SMAPI adequado.
2. Baixe **um único** ZIP para seu dispositivo, não o arquivo de código-fonte do GitHub.
3. Extraia-o na pasta `Mods` do SMAPI.
4. Confira se existe `Mods/StardewRobotics/manifest.json`.
5. Abra pelo SMAPI e carregue um save de um jogador.

Ao atualizar, guarde uma cópia do `config.json`. No Android, confira a versão do SMAPI no log: Android Consolizer e Virtual Keyboard têm numeração própria. Veja as [instruções e limitações do Android](docs/ANDROID.md).

## 🏡 Sua oficina de robótica

<table>
<tr>
<td align="center" width="50%"><img src="src/StardewRobotics/assets/workshop-abandoned.png" alt="Sprite do galpão abandonado" width="150" /><br/><b>Antes · Galpão abandonado</b></td>
<td align="center" width="50%"><img src="src/StardewRobotics/assets/workshop.png" alt="Sprite da oficina restaurada" width="150" /><br/><b>Depois · Oficina de robótica</b></td>
</tr>
</table>

1. Explore perto da casa da fazenda e interaja com o galpão abandonado.
2. Vá à carpintaria da Robin e selecione o conserto da oficina.
3. Leve **500g, 50 madeiras e 25 pedras**.
4. Volte no dia seguinte, entre na oficina restaurada e ative gratuitamente o FarmBot MK1 desativado.
5. Monte novos robôs na bancada.

| Receita de montagem · FarmBot MK1 | Quantidade |
| :--- | ---: |
| Madeira | 20 |
| Pedra | 10 |
| Barra de cobre | 2 |
| Carvão | 5 |

## 🎮 Como usar seu robô

Clique com o botão direito em um robô próximo, fique de frente para ele e pressione **A** no controle ou toque nele no Android.

| Aba | O que faz |
| :--- | :--- |
| **Inventário** | Gerencie os 36 espaços do robô. No Android, selecione Pilha ou Unidade antes de transferir. |
| **Missões** | Envie produtos, entregue presentes, mova itens de baús e faça compras. |
| **Configurações** | Renomeie, alterne Seguir/Aguardar, equipe chapéus e ative a coleta automática. |

## 🗺️ Roadmap

| Etapa | Direção |
| :--- | :--- |
| 1 · Companheiro robótico | Estabilização de movimento, missões, controles e persistência. |
| 2 · Oficina de robótica | Oficina e montagem básicas implementadas; validação manual em andamento. |
| 3 · Robótica modular | Armazenamento, motores, processadores, baterias e melhorias. |
| 4 · Companheiros inteligentes | Coleta, mineração, defesa e novas missões autônomas. |
| 5 · Agricultura autônoma | Áreas de trabalho, gerenciamento de frota e logística automatizada. |
| Longo prazo · Expansão industrial | Fábricas, redes de energia, sensores, CLPs e SCADA. |

São direções planejadas, sem compromisso de datas. Acompanhe o [roadmap público](docs/PUBLIC-ROADMAP.md) e as [issues abertas](https://github.com/JinMoriDann/StardewRobotics/issues).

## 🧪 Estado do desenvolvimento

Travessias simultâneas, navegação em pontes e minas, cenários completos de salvamento e recarga e controles móveis ainda precisam de validação manual. Multiplayer não foi validado.

- [Histórico de alterações](docs/CHANGELOG.md) · [Testes e evidências](docs/TESTING.md) · [Arquitetura](docs/ARCHITECTURE.md)
- [Guia de contribuição](CONTRIBUTING.md) · [Política de segurança](SECURITY.md) · [Código de conduta](CODE_OF_CONDUCT.md)

Encontrou um bug ou tem uma ideia? [Abra uma issue](https://github.com/JinMoriDann/StardewRobotics/issues/new/choose) com as versões do jogo e do SMAPI, passos de reprodução e logs relevantes. Contribuições via pull request são bem-vindas.

## 📜 Licença

Distribuído sob a [licença MIT](LICENSE). Stardew Robotics é um mod independente feito por fãs, sem afiliação com Stardew Valley ou ConcernedApe.

---

<div align="center">

**Feito para fazendeiros. Movido pela curiosidade.** 🌱🤖

Se gostou do projeto, considere deixar uma ⭐ no GitHub.

</div>
