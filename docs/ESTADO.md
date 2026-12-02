# Estado Atual — O Alquimista das Estações

## Onde Estamos
- **Branch atual:** `feat/cinco-ilhas-estacoes` (Parte 1 concluída e commitada; aguardando Parte 2 para vincular sprites/inimigos/armadilhas nas cenas).
- **Colisão Água/Lava Corrigida (Ilhas 1 a 5):** `Tile_ColisaoSolida.png` + `Tile_ColisaoAgua.asset` (`ColliderType.Grid`), `Tilemap_ColisaoAgua` reconstruído em `ConstrutorIlhas.CorrigirColisaoTodasIlhas()` (`CompositeCollider2D.GenerateGeometry()`, `shapeCount > 0` em todas as 5 cenas).
- **Sprites Sazonais, Mecânicas e Raiz Refeita:**
  - `No_Raiz.png` (24x24) e `Drop_Raiz.png` (16x16) redesenhados como montinho de terra com raízes enterradas e 3 brotos + gengibre dourado; `Recurso_Raiz.prefab`, `Ingrediente_Raiz.prefab` e `Canvas_Gameplay.prefab` atualizados.
  - Gerados em `Assets/Sprites/PixelArt/`: recursos sazonais de Verão, Outono, Inverno e Vulcão (`Arvore_*`, `Arbusto_*`, `Rocha_*`, `Cristal_*`, `Decor_*`) e extras da Parte 2 (`Tile_PonteQuebrada`, `Tile_GeloEscorregadio`, `Geiser_*`).
- **4 Novos Inimigos Sazonais + Projéteis:**
  - Scripts: `ProjetilInimigo.cs`, `InimigoElemental.cs` (`ComportamentoInimigo`: `CorpoACorpo`, `InvestidaDash`, `ArqueiroProjetil`, `EspectroGelo`, `ChefeMagma`), `PlayerMovement.AplicarLentidao`, `PlayerVida.EstaInvencivel`, `FendaElemental._prefabInimigo`.
  - Prefabs em `Assets/Prefabs/`: `Projetil_Osso`, `Projetil_BolaFogo`, `Inimigo_EscorpiaoSolar`, `Inimigo_EsqueletoArqueiro`, `Inimigo_EspectroGelo`, `Inimigo_GolemMagma_Chefe`.

## Validação Realizada
- Recompilação limpa (`0` erros, `0` warnings).
- `CompositeCollider2D.shapeCount > 0` validado em Edit e Play Mode (`Ilha_01_Primavera` `shapeCount=40`, `Ilha_02_Verao` `shapeCount=8`, `BoxCast` bloqueado na borda e ponte livre).
- Inspeção visual da nova Raiz, sprites sazonais e 4 inimigos.

## Próximos Passos (Parte 2)
- Aplicar os sprites/prefabs sazonais e mecânicas extras (`Geiser`, `Tile_GeloEscorregadio`, `Tile_PonteQuebrada`) nas Ilhas 2 a 5 e abrir PR para `main`.
