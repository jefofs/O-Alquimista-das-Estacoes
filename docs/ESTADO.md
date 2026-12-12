# Estado Atual — O Alquimista das Estações

## Onde Estamos
- **Branch atual:** `feat/trilha-sonora-ilhas` (Trilhas sonoras em loop configuradas nas Ilhas 2 a 5).
- **Trilhas Sonoras das Ilhas (`MusicManager` + `AudioSource` 2D, `Loop = true`, `PlayOnAwake = true`, `Volume = 0.548`):**
  - `Ilha_01_Primavera`: `trilha-sonora-OADE.ogg`.
  - `Ilha_02_Verao`: `trilha-sonora-ilha2.mp3`.
  - `Ilha_03_Outono`: `trilha-sonora-ilha3.mp3`.
  - `Ilha_04_Inverno`: `trilha-sonora-ilha4.mp3`.
  - `Ilha_05_Vulcanica`: `trilha-sonora-ilha5.mp3`.
- **Pontes Naturais H/V e Quebradas (`PonteQuebrada.cs`, `ConstrutorIlhas.cs`):**
  - Pontes inteiras usam tiles orientados (`Tile_PonteMadeira_H/V` nas Ilhas 2–4; `Tile_PontePedra_H/V` na Ilha 5) embutidos 1 tile nas margens de terra.
  - `PonteQuebrada` suporta `OrientacaoPonte` (`Horizontal`/`Vertical`), exibindo apenas pontas quebradas nas margens com água visível no vão central até o reparo (`[E]`).
  - `CorrigirColisaoAguaCenaAtual()` exclui apenas o vão da `PonteQuebrada` (com `Physics2D.SyncTransforms()`), mantendo água/lava 100% bloqueada ao redor (`shapeCount > 0`).
- **Ilhas Sazonais, `TemaEstacao` e Anti-Sobreposição:**
  - `Ilha_01_Primavera` ("Ilha 1/5 • Primavera"): layout tutorial preservado, slot 6 oculto na HUD, decorações sobrepostas limpas, animadores e sombras alinhados.
  - `Ilha_02_Verao` ("Ilha 2/5 • Atol Solar"): `Flor Solar`, ponte quebrada H (`3` Madeiras, `2` Pedras), `Inimigo_EscorpiaoSolar`.
  - `Ilha_03_Outono` ("Ilha 3/5 • Ruínas do Crepúsculo"): `Raiz Ancestral`, 1 ponte H + 1 ponte V, `Rocha_Outono`, `Inimigo_EsqueletoArqueiro`.
  - `Ilha_04_Inverno` ("Ilha 4/5 • Arquipélago Glacial"): `Lótus Glacial`, pontes H/V + ponte quebrada V Sul (`4` Madeiras, `3` Pedras), `ZonaGelo`, `Inimigo_EspectroGelo`.
  - `Ilha_05_Vulcanica` ("Ilha 5/5 • Caldeira Primordial"): `Enxofre`, pontes de pedra H/V, 5 `Geiser_Lava`, Fendas com `Inimigo_EsqueletoFogo`, Arena Boss com `Inimigo_GolemMagma_Chefe`.
  - Grade/lista estrita aplicada: `>= 2.0` entre sólidos, `>= 2.5` do acampamento/pontes, `>= 1.2` da água, `>= 1.3` entre decorações, sombras alinhadas (`MissingShadows=0`) e `Global Light 2D` branca (`1.0`).
  - `SpawnerIngredientes.cs`: atualizado com sprites/escalas por bioma, folga `_raioEspacoLivre = 1.9` e realinhamento de sombra.

## Validação Realizada
- `MusicManager` e `AudioSource` verificados via Unity MCP nas cenas `Ilha_02_Verao`, `Ilha_03_Outono`, `Ilha_04_Inverno` e `Ilha_05_Vulcanica` (`clip`, `loop: true`, `playOnAwake: true`, `spatialBlend: 0`, `volume: 0.548`), e testado em Play Mode em `Ilha_05_Vulcanica` (`isPlaying: true`).
- `script recompile` e `console status`: `0` erros de scripts/cenas.

## Próximos Passos
- Aguardar confirmação do usuário para `git push -u origin feat/trilha-sonora-ilhas` e abertura do PR para `main`.
