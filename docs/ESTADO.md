# Estado do Projeto — O Alquimista das Estações

## Objetivo atual
Finalizar o polimento visual, de sprites/animações, jogabilidade da Hotbar de 5 slots e redesign completo da interface pixel art na Ilha 1 (`Assets/Scenes/Ilha_01_Primavera.unity`) antes da replicação para as Ilhas 2 a 5.

## Feito
- **Iluminação 2D e Cores Corrigidas:**
  - `Global Light 2D` validada em `#FFFFFF` (intensidade `1.0`) e tints escuros removidos de `DecoracoesIlha` e `RecursosIlha` (`Color.white`), preservando todos os sprites definitivos da equipe (`Arvore`, `Bancada`, `Caldeirao`, `Cristais`, `Rocha`).
- **Sprites Reformulados e Fenda Animada (`GeradorSpritesPixelArt.cs`):**
  - **Alquimista 32×32 (`PPU = 24`):** `Alquimista_Idle`, `Alquimista_Walk1`, `Alquimista_Walk2` com olhos 2×3 perfeitamente simétricos + brilho branco, chapéu pontudo com faixa dourada e alternância de frames no `PlayerMovement.cs`.
  - **Ferramentas 24×24 (`PPU = 24`):** `Ferramenta_Picareta` e `Ferramenta_Espada` redesenhadas em diagonal limpa com contorno escuro, encaixadas na mão do Player.
  - **Fenda Elemental Animada (6 frames 32×32, `PPU = 24`):** `Fenda_Elemental_0..5` tocando em loop contínuo no `FendaElemental.cs` (9 FPS, acelerando para 1.65× antes do spawn de Slime ou durante a Fervura Final).
  - **12 Sprites de UI Pixel Art em `Assets/Sprites/UI/`** (`FilterMode.Point`, 9-slice): `UI_PainelMadeira`, `UI_SlotNormal`, `UI_SlotSelecionado`, `UI_BotaoNormal`, `UI_BotaoHover`, `UI_CoracaoCheio`, `UI_CoracaoVazio`, `UI_IconePocaoVida`, `UI_IconeElixirVel`, `UI_IconeCadeado`, `UI_BarraFundo`, `UI_BarraPreenchimento` (`46/46` texturas PixelArt+UI validadas em `FilterMode.Point`).
- **Hotbar de 5 Slots + Exploração (`HotbarAlquimista.cs`, `PlayerAcoes.cs`, `ArbustoFrutas.cs`):**
  - 5 slots selecionáveis via `1`–`5`, Scroll do Mouse ou clique (`Picareta`, `Espada`, `Fruta`, `Poção de Vida`, `Elixir de Velocidade`), segurando o item equipado na mão e exigindo equipar a ferramenta correta para Cristais/Fendas (mantendo atalhos rápidos `F` e `Q`).
  - `_tempoRegeneracao` em `ArbustoFrutas.cs` ajustado para `42f` segundos e **6 Arbustos de Frutas** distribuídos entre Bosque Oeste (2), Pedreira Norte (1), Península Leste (2) e Vale Sul (1).
- **Redesign Completo da HUD e Painéis Modais (`HUDReceita.cs`, `Canvas_Gameplay.prefab`):**
  - Topo esquerdo: 5 Corações pixel art com pulso + painel compacto de recursos com ícones e números.
  - Topo direito: Cartão de Missão Alquímica (`Ilha 1/5 • Primavera`, etapa atual, ícones + contadores e barra de progresso pixel art).
  - Base central: Hotbar de 5 slots + rótulo do item + faixa de avisos; base direita: controles compactos sem sobreposição.
  - `PainelBancada` (com ícones nos custos), `PainelPausa`, `PainelVitoria` e `PainelDerrota` estilizados com `UI_PainelMadeira` e `UI_BotaoNormal`/`Hover`.
- Validado em Play Mode via `Game View` e Console (`0` erros, `0` warnings).

## Próximo passo
- Enviar branch `feat/visual-ilha-forager`, abrir/integrar PR na `main` e criar as Ilhas 2 a 5 (`Verão`, `Outono`, `Inverno`, `Ilha Final`).

## Decisões tomadas
- **UI Pixel Art Coesa:** Padrão 9-slice (`UI_PainelMadeira`, `UI_Slot*`, `UI_Botao*`) em `Canvas_Gameplay.prefab` reutilizável nas 5 ilhas.
- **Equipar faz diferença:** Ferramenta/consumível ativo na Hotbar define o comportamento de Clique/Espaço, com dicas claras na HUD.
