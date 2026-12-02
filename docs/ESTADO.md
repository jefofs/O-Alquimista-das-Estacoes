# Estado do Projeto — O Alquimista das Estações

## Objetivo atual
Elevar a Ilha 1 (`Assets/Scenes/Ilha_01_Primavera.unity`) com sprites pixel art completos (ferramentas, drops, fendas e decorações), ilha expandida (~34x24 tiles) com ponte e zonas exploráveis, Fendas Elementais, spawns naturais com broto e loop alquímico completo (Painel da Bancada + Caldeirão em 3 Etapas + Fervura Final).

## Feito
- **Gerador de Sprites Pixel Art (`Assets/Editor/GeradorSpritesPixelArt.cs`):**
  - **26/26 texturas** pixel art validadas em `Assets/Sprites/PixelArt/` (`FilterMode.Point`, `PPU = 16`, sem compressão): Alquimista, Arbustos, Slime, Sombra, Tiles (Grama, Flor, Caminho, Borda, Água, Ponte), Ferramentas (`Picareta`, `Espada`, `Efeito_Corte`), Drops (`Madeira`, `Pedra`, `Fruta`, `Cristal`, `Essencia`), `Fenda_Elemental` e Decorações (`FlorAmarela`, `FlorAzul`, `Cogumelo`, `Pedrinha`, `Toco`).
  - Sprites definitivos da equipe (`Arvore`, `Bancada`, `Caldeirao`, `Cristais`, `Rocha`) preservados e proporcionais.
- **Ferramentas na Mão, Poções e Drops Magnéticos (`PlayerAcoes.cs`, `PlayerMovement.cs`, `InventarioAlquimista.cs`, `IngredienteColetavel.cs`):**
  - Novo recurso `Essencia`, `TemEspada`, `PocoesVida` e `PocoesVelocidade`.
  - Troca manual (`1`/`2`) + troca automática inteligente no golpe (`RecursoMineravel` -> Picareta; `InimigoElemental`/`FendaElemental` -> Espada), animação de swing (`0.16s`) + `Efeito_Corte.png`, dano 1/2/3 e knockback ampliado na Espada.
  - Tecla `F` prioriza `Poção de Vida (+2 HP)` ou `Fruta (+1 HP)`; tecla `Q` ativa `Elixir de Velocidade (+50% por 10s)` com partículas ciano nos pés.
  - Drops com sprites pixel art (`Ingrediente_*.prefab` + `Ingrediente_Essencia.prefab`), salto parabólico inicial (`0.35s`) e atração magnética suave (`2.2` unidades).
- **Ilha 1 Expandida (~34x24), Ponte, Decorações e Zonas (`Ilha_01_Primavera.unity`):**
  - Ilha principal + **Ponte de Madeira** para a Península Leste (`382` células de terra + `12` de ponte, `Tilemap_ColisaoAgua` ajustado à silhueta exata).
  - Zonas: **Centro** (Acampamento com Bancada e Caldeirão), **Oeste** (Bosque: 5 Árvores, 4 Arbustos, tocos/cogumelos), **Norte** (Pedreira: 5 Rochas), **Leste** (Península dos Cristais: 4 Veios + 1 Fenda) e **Sul** (Vale Corrompido: 2 Veios + 1 Fenda + pedras escuras).
- **Fendas Elementais e Spawns Naturais (`FendaElemental.cs`, `SpawnerIngredientes.cs`):**
  - `Fenda_Elemental.prefab` (vida 8, partículas roxas, exige Espada Alquímica, invoca Slimes com surgimento em escala e dropa 2 Essências ao ser selada; Slimes dropam 1 Essência e exibem barra de vida discreta).
  - `SpawnerIngredientes.cs` organizado por zona geográfica (Bosque/Pedreira/Cristais), distância mínima do Player e animação de broto/crescimento (`0.05 -> 1.15 -> 1.0`).
- **Loop Alquímico Real (`BancadaCraft.cs`, `Caldeirao.cs`, `HUDReceita.cs`, `Canvas_Gameplay.prefab`):**
  - `PainelBancada` interativo (`E` para abrir, `ESC` ou afastamento para fechar) com 4 receitas: `Picareta`, `Espada Alquímica`, `Poção de Vida` e `Elixir de Velocidade`.
  - `Caldeirao.cs` em 3 Etapas (`Base Herbal`, `Catalisador Mineral`, `Essência da Estação`) com troca de cor das bolhas + **Fervura Final de 15s** acelerando Fendas restantes antes da Vitória.
- Compilação, `FilterMode.Point`, capturas da `Game View` / `Scene View` e Console verificados (`0` erros, `0` warnings).

## Próximo passo
- Revisar e fazer merge do PR da branch `feat/visual-ilha-forager` na `main`, e iniciar a criação das Ilhas 2 a 5 (Verão, Outono, Inverno e Ilha Final).

## Decisões tomadas
- **UX de UI/Input:** `ESC` fecha `PainelBancada` antes de abrir `PainelPausa`, e cliques sobre UI não disparam ataque no `PlayerAcoes`.
- **Workflow Git/GitHub:** Branch `feat/visual-ilha-forager` com commit local pronto antes de push/PR.
