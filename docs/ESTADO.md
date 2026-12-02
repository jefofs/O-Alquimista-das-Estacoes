# Estado do Projeto — O Alquimista das Estações

## Objetivo atual
Transformar o visual da Ilha 1 (`Assets/Scenes/Ilha_01_Primavera.unity`) para o estilo orgânico *Forager* com Tilemaps 2D, sprites pixel art nítidos, proporções ajustadas dos prefabs definitivos, ordenação por profundidade Y, sombras, animações procedurais e partículas.

## Feito
- **Gerador de Sprites Pixel Art (`Assets/Editor/GeradorSpritesPixelArt.cs`):**
  - Geradas e validadas (`FilterMode.Point`, `PPU = 16`, sem compressão) 11 texturas em `Assets/Sprites/PixelArt/`: `Alquimista_Idle`, `Arbusto_ComFrutas`, `Arbusto_Vazio`, `Slime_Elemental`, `Sombra_Oval`, `Tile_Grama`, `Tile_GramaFlor`, `Tile_Caminho`, `Tile_BordaTerra`, `Tile_Agua` e `Particula_Brilho`.
- **Prefabs Corrigidos e Proporcionais (`Assets/Prefabs/`):**
  - `Caldeirao.prefab` recebeu `Caldeirao.png` (`Scale 0.50`) + `ParticleSystem` contínuo (`BolhasCaldeirao`) e burst dourado na entrega/conclusão.
  - `BancadaCraft.prefab` ajustada (`Scale 0.48`, collider na base) e sprites definitivos (`Arvore`, `Rocha`, `Cristais`) preservados em `Color.white` sem placeholders sobrepostos.
  - `Player.prefab`, `Arbusto_Frutas.prefab` (alternância de sprite com/sem frutas) e `Inimigo_SlimeElemental.prefab` atualizados com os novos sprites pixel art.
- **Ilha Orgânica com Tilemaps 2D (`GridIlha`):**
  - Substituídos `ChaoIlha` e `LimitesIlha` por `Tilemap_Agua` (`-20`), `Tilemap_Borda` (`-12`, penhascos estilo Forager), `Tilemap_Chao` (`-10`, ilha orgânica com grama, flores e caminho central) e `Tilemap_ColisaoAgua` (`TilemapCollider2D` + `CompositeCollider2D` na silhueta exata da ilha).
- **Profundidade 2D, Sombras e Game Feel:**
  - `OrdenacaoProfundidade.cs` (`5000 + Round(-y * 100)`), filho `Sombra` (`Sorting Order = -5`) em todos os prefabs, `AnimacaoProcedural2D.cs` (*squash & stretch* em Player/Slime e vento em Árvores/Arbustos) e `EfeitosVisuais2D.cs` (partículas coloridas + textos flutuantes `+1 Madeira`, `+1 Cristal`, dano).
- **Level Design Legível e Spawner Atualizado:**
  - Ilha 1 organizada em **Centro Seguro** (Player, Caldeirão e Bancada no caminho), **Bosque Oeste/Norte** (3 Árvores, 3 Arbustos), **Pedreira Leste** (3 Rochas) e **Península Sul** (3 Veios de Cristal protegidos por 2 Slimes).
  - `SpawnerIngredientes.cs` atualizado para validar spawn sobre `Tilemap_Chao` fora do centro seguro.
- Compilação, `FilterMode.Point`, captura visual da `Game View` e Console verificados via MCP (`0` erros, `0` warnings).

## Próximo passo
- Criar as cenas das Ilhas 2 a 5 (`Verão`, `Outono`, `Inverno` e `Ilha Final`) aproveitando a estrutura de Tilemaps, prefabs e `GameManager`.

## Decisões tomadas
- **Visual & Profundidade:** Sprites pixel art em `PPU = 16` (`FilterMode.Point`), `OrdenacaoProfundidade` com base `5000` para garantir objetos sempre acima de `Tilemap_Chao (-10)` e `Sombra (-5)`.
- **Workflow Git/GitHub:** Branch `feat/visual-ilha-forager` com PR para `main`.
