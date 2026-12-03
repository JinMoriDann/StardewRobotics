# Arquitetura

Na F0 existe um único assembly, StardewRobotics. SMAPI instancia ModEntry, fornece IModHelper e recebe uma mensagem via Monitor. Os catálogos i18n acompanham o manifesto. O build lê as referências do diretório do jogo e produz o pacote no projeto.

## Limites para as próximas fases

| Responsabilidade | Contrato previsto |
| --- | --- |
| Domínio C# | Identidade, modelos, tarefas, estados e regras de energia. Usará coordenadas de tiles e IDs próprios, sem Game1 ou tipos gráficos. |
| Integração | Eventos SMAPI, consulta de colisão e mapas, interação, tradução e renderização MonoGame. Resolver objetos do jogo somente no contexto do mapa atual. |
| Coordenação | Uma autoridade aplicará mutações. O agendador limitará buscas e trabalho por atualização, com fila e frequência configuráveis. |
| Dados | Persistir via API por save, com chave do mod e versão de esquema. Validar antes de substituir dados. Preservar dados de versão desconhecida e registrar erro. Descartar referências em memória ao voltar ao título. |

## Ciclo operacional previsto

Idle aguarda ativação. SearchingTask seleciona e, quando houver concorrência, reserva o alvo. Moving segue rota válida. Working revalida o alvo e aplica o efeito. Retorno à estação usa ReturningToStation e a recarga usa Charging. Blocked permite nova tentativa com intervalo limitado após obstáculo ou rota inviável. Disabled suspende o processamento até reativação. A política de retorno depende do modelo.

Revalidar colisão diante de obstáculo dinâmico e limitar o custo de replanejamento. Registrar transições excepcionais com ID do robô e mapa, evitando log por frame. Em transferências futuras, validar capacidade e origem antes de confirmar a remoção. Em multiplayer futuro, concentrar decisões no anfitrião.
