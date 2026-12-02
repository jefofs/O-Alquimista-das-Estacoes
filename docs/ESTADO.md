# Estado Atual — O Alquimista das Estações

## Onde Estamos
- **Branch atual:** `feat/cinco-ilhas-estacoes` (aguardando autorização para push e PR para `main`).
- **Build Settings (`EditorBuildSettings`):** 7 cenas habilitadas na ordem: `Menu`, `Ilha_01_Primavera`, `Ilha_02_Verao`, `Ilha_03_Outono`, `Ilha_04_Inverno`, `Ilha_05_Vulcanica`, `VitoriaFinal`.
- **Novo Recurso Raiz:** `No_Raiz.png` (24x24), `Drop_Raiz.png` (16x16), `Ingrediente_Raiz.prefab` e `Recurso_Raiz.prefab` (`RecursoMineravel` + `SpawnerIngredientes`).
- **HUD e Equipamentos:** `Canvas_Gameplay.prefab` e `HUDReceita.cs` atualizados com painel de 6 recursos (incluindo Raiz) e `GameManager`/`InventarioAlquimista` com ferramentas iniciais configuráveis por ilha.
- **Cinco Ilhas Sazonais:**
  - `Ilha_01_Primavera.unity` — Primavera (tutorial/progressão base -> `Ilha_02_Verao`).
  - `Ilha_02_Verao.unity` — Verão (ponte leste, inicia com Picareta -> `Ilha_03_Outono`).
  - `Ilha_03_Outono.unity` — Outono (ponte sul + braço leste, inicia com Picareta -> `Ilha_04_Inverno`).
  - `Ilha_04_Inverno.unity` — Inverno (cidadela leste + ilhota sul, Picareta + Espada -> `Ilha_05_Vulcanica`).
  - `Ilha_05_Vulcanica.unity` — Cratera Vulcânica (basalto `#666070`, lava laranja, `Tile_PontePedra`, Chefe Vulcânico 1.8x -> `VitoriaFinal`).

## Ferramentas de Editor
- `Assets/Editor/GeradorSpritesPixelArt.cs` — geração `FilterMode.Point` sem compressão para sprites, `No_Raiz`/`Drop_Raiz`, `Tile_PontePedra` e paletas das 4 estações.
- `Assets/Editor/ConstrutorIlhas.cs` (`Alquimista/Construir Ilhas 2 a 5`) — constrói tilemaps, prefabs, receitas do `Caldeirao`, inimigos e Build Settings.

## Validação Realizada
- Recompilação limpa na Unity (`0` erros, `0` warnings).
- Inspeção visual (`SceneView` e `GameView` com HUD) nas Ilhas 1 a 5 + Play Mode validado na `Ilha_02_Verao` e `Ilha_05_Vulcanica`.

## Próximos Passos
- Enviar `feat/cinco-ilhas-estacoes` via PR para `main` (após confirmação).
- Playtest completo ponta a ponta (`Menu` -> Ilha 1 a 5 -> `VitoriaFinal`).
