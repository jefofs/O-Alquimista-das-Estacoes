# Estado Atual — O Alquimista das Estações

## Onde Estamos
- **Branch atual:** `fix/player-attack-hurt-sound` (áudio de ataque e dano do mago integrado via scripts C#).
- **Áudio do Player (`PlayerAudio.cs`, `PlayerAcoes.cs`, `PlayerVida.cs`):**
  - `PlayerAudio`: adicionado suporte a `hurtSound` (`PlayHurtSound()`), helper `ObterOuAdicionar`, criação automática de `AudioSource` 2D se ausente e fallback em `#if UNITY_EDITOR` para `attack-sound.mp3` e `sound-hurt-wizard.mp3`.
  - `PlayerAcoes.ExecutarGolpe()`: chama `PlayAttackSound()` ao desferir golpes.
  - `PlayerVida.TomarDano()`: chama `PlayHurtSound()` ao receber dano válido.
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
- Revisão estática dos scripts `PlayerAudio.cs`, `PlayerAcoes.cs` e `PlayerVida.cs` (compilação/Play Mode na Unity e edição de `Player.prefab` via MCP pendentes porque `unity-mcp` retornou `exit status 1` nesta sessão).
- Auditoria anterior nas 5 cenas: Build Settings `[0..6]` ativo, `0` sobreposições nas Ilhas 2–5 e inspeção em Scene View / Play Mode concluída na etapa das 5 ilhas.

## Próximos Passos
- Conectar `PlayerAudio` e `AudioSource` (com `attack-sound.mp3` e `sound-hurt-wizard.mp3`) em `Assets/Prefabs/Player.prefab` para builds finais e validar em Play Mode na Unity.
- Aguardar confirmação do usuário para `git push -u origin fix/player-attack-hurt-sound` e abertura do PR para `main`.
