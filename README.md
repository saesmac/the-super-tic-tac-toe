# Super Jogo da Velha – Unity C#
## Estrutura de arquivos

```
SuperJogoDaVelha/
└── Scripts/
    ├── GameData.cs           ← Enums globais (PlayerMark, GameMode, etc.)
    ├── SmallBoard.cs         ← Lógica pura de um mini-tabuleiro 3×3
    ├── GameLogic.cs          ← Núcleo das regras do Super Jogo da Velha
    ├── AIPlayer.cs           ← IA com Minimax + Alpha-Beta (Fácil/Médio/Difícil)
    ├── GameManager.cs        ← MonoBehaviour orquestrador (singleton)
    ├── BoardView.cs          ← Visão dos 9 mini-boards + highlight de ativo
    ├── SmallBoardView.cs     ← Visão de um mini-board + overlay de vitória
    ├── CellView.cs           ← Botão clicável de célula individual
    └── SceneBoardBuilder.cs  ← Monta TODA a cena em runtime (zero prefabs)
```

---

## Setup no Unity (menos de 5 minutos)

### Pré-requisitos
- Unity **2021.3 LTS** ou superior
- Pacote **TextMeshPro** instalado (Window → Package Manager → TextMeshPro)

### Passo a passo

1. **Crie um projeto Unity 2D** (ou 3D, tanto faz – o jogo usa Canvas UI).

2. **Importe os scripts**
   - Copie todos os `.cs` para `Assets/Scripts/SuperJogoDaVelha/`

3. **Crie uma cena limpa**
   - Apague objetos padrão desnecessários da hierarquia (mantenha a `Main Camera`)

4. **Adicione o Builder**
   - Crie um GameObject vazio: `GameObject → Create Empty`, renomeie para `SceneBuilder`
   - Arraste `SceneBoardBuilder.cs` para ele
   - **Só isso.** Todo o Canvas, tabuleiro, botões e GameManager são criados automaticamente em runtime.

5. **Clique em Play ▶**
   - O menu aparece → escolha modo e dificuldade → clique Iniciar.

---

## Áudio (opcional)

No `GameManager` (criado em runtime pelo Builder), atribua no Inspector:

| Campo       | Arquivo sugerido       |
|-------------|------------------------|
| `sfxX`      | som ao jogar X         |
| `sfxO`      | som ao jogar O         |
| `sfxWin`    | fanfarra de vitória    |
| `sfxLose`   | som de derrota         |
| `sfxDraw`   | som de empate          |

Formatos aceitos: `.wav`, `.mp3`, `.ogg`

---

## Regras implementadas

| Regra                                              | Status |
|----------------------------------------------------|--------|
| Tabuleiro 9×9 (9 mini-boards 3×3)                 | ✅     |
| Jogada direcionada pelo índice da célula anterior  | ✅     |
| Exceção: board cheio/vencido → joga em qualquer    | ✅     |
| Vitória: 3 mini-boards em linha no meta-tabuleiro  | ✅     |
| Empate global                                      | ✅     |
| Mini-board empatado = neutro (não conta para ninguém) | ✅  |
| Destaque visual do board ativo                     | ✅     |
| Overlay X/O grande sobre mini-board vencido        | ✅     |
| Modo 2 jogadores                                   | ✅     |
| Modo vs Computador                                 | ✅     |
| Dificuldade Fácil (aleatório)                      | ✅     |
| Dificuldade Médio (50% Minimax depth-2)            | ✅     |
| Dificuldade Difícil (Minimax + Alpha-Beta depth-5) | ✅     |
| Placar por sessão                                  | ✅     |
| Nomes customizados                                 | ✅     |

---

## Arquitetura resumida

```
SceneBoardBuilder          ← cria todos os GameObjects de UI em Awake()
        │
        ├─► GameManager    ← singleton; recebe cliques, orquestra tudo
        │       ├─► GameLogic      ← estado puro (sem MonoBehaviour)
        │       ├─► AIPlayer       ← Minimax clonando GameLogic
        │       └─► BoardView      ← atualiza UI após cada jogada
        │               └─► SmallBoardView[9]
        │                       └─► CellView[9]  ← Button + TMP
        └─► Canvas (ScreenSpaceOverlay)
                ├─► MenuPanel
                ├─► GamePanel
                └─► OverPanel
```

---

## Extensões sugeridas

- **Animações**: adicionar `DOTween` e animar a escala das células ao jogar
- **Salvar placar**: `PlayerPrefs.SetInt("scoreX", scoreX)`
- **Online multiplayer**: integrar com `Unity Netcode for GameObjects`
- **Temas visuais**: expor a paleta do `SceneBoardBuilder` no Inspector
