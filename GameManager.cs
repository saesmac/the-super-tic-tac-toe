// ============================================================
//  GameManager.cs  –  Orquestrador central (MonoBehaviour singleton)
// ============================================================
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SuperTicTacToe
{
    /// <summary>
    /// Attach to an empty GameObject "GameManager" in the scene.
    /// Conecta lógica pura ↔ UI ↔ IA ↔ áudio.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        // ── Configuração da partida ──────────────────────────────────────
        [Header("Configuração")]
        public GameMode  gameMode   = GameMode.TwoPlayers;
        public Difficulty difficulty = Difficulty.Medium;

        // ── Referências de UI ────────────────────────────────────────────
        [Header("UI – Painel principal")]
        public BoardView boardView;          // script que gerencia os 9 mini-boards visuais

        [Header("UI – Status")]
        public TextMeshProUGUI statusText;
        public TextMeshProUGUI player1ScoreText;
        public TextMeshProUGUI player2ScoreText;
        public TextMeshProUGUI player1NameText;
        public TextMeshProUGUI player2NameText;

        [Header("UI – Painéis de menu")]
        public GameObject menuPanel;
        public GameObject gameOverPanel;
        public TextMeshProUGUI gameOverText;

        [Header("UI – Nomes")]
        public TMP_InputField player1NameInput;
        public TMP_InputField player2NameInput;

        // ── Áudio ────────────────────────────────────────────────────────
        [Header("Áudio")]
        public AudioSource audioSource;
        public AudioClip   sfxX;
        public AudioClip   sfxO;
        public AudioClip   sfxWin;
        public AudioClip   sfxLose;
        public AudioClip   sfxDraw;

        // ── Estado interno ───────────────────────────────────────────────
        private GameLogic logic;
        private AIPlayer  ai;

        private int scoreX = 0;
        private int scoreO = 0;
        private string nameX = "Jogador 1";
        private string nameO = "Jogador 2";

        private bool aiThinking = false;

        // ────────────────────────────────────────────────────────────────
        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void Start()
        {
            logic = new GameLogic();
            ShowMenu();
        }

        // ================================================================
        //  Menu / Config
        // ================================================================
        public void ShowMenu()
        {
            if (menuPanel) menuPanel.SetActive(true);
            if (gameOverPanel) gameOverPanel.SetActive(false);
        }

        public void StartGame()
        {
            // Ler nomes dos inputs, se existirem
            if (player1NameInput && player1NameInput.text.Trim() != "")
                nameX = player1NameInput.text.Trim();
            if (player2NameInput && player2NameInput.text.Trim() != "")
                nameO = (gameMode == GameMode.VsComputer) ? "Computador" : player2NameInput.text.Trim();
            else if (gameMode == GameMode.VsComputer)
                nameO = "Computador";

            // Atualiza labels
            if (player1NameText) player1NameText.text = nameX + " (X)";
            if (player2NameText) player2NameText.text = nameO + " (O)";

            // IA
            ai = (gameMode == GameMode.VsComputer)
               ? new AIPlayer(PlayerMark.O, difficulty)
               : null;

            logic.Reset();
            aiThinking = false;

            if (menuPanel)    menuPanel.SetActive(false);
            if (gameOverPanel) gameOverPanel.SetActive(false);

            boardView?.Refresh(logic);
            UpdateStatusText();
            UpdateScoreUI();
        }

        public void RestartGame()
        {
            logic.Reset();
            aiThinking = false;
            if (gameOverPanel) gameOverPanel.SetActive(false);
            boardView?.Refresh(logic);
            UpdateStatusText();
        }

        // ── Chamado pelos botões de modo ─────────────────────────────────
        public void SetModeTwoPlayers()   { gameMode = GameMode.TwoPlayers; }
        public void SetModeVsComputer()   { gameMode = GameMode.VsComputer; }
        public void SetDifficultyEasy()   { difficulty = Difficulty.Easy; }
        public void SetDifficultyMedium() { difficulty = Difficulty.Medium; }
        public void SetDifficultyHard()   { difficulty = Difficulty.Hard; }

        // ================================================================
        //  Jogada humana  (chamada pelo CellView ao clicar)
        // ================================================================
        public void OnCellClicked(int boardIndex, int cellIndex)
        {
            if (logic.globalState != BoardState.InProgress) return;
            if (aiThinking) return;
            // Em modo VS computador, só aceita clique do humano (X)
            if (gameMode == GameMode.VsComputer && logic.currentPlayer != PlayerMark.X) return;

            bool ok = logic.TryPlay(boardIndex, cellIndex);
            if (!ok) return;

            PlayMarkSound(logic.currentPlayer == PlayerMark.X ? PlayerMark.O : PlayerMark.X);
            boardView?.Refresh(logic);
            UpdateStatusText();

            if (logic.globalState != BoardState.InProgress)
            {
                HandleGameOver();
                return;
            }

            // Turno da IA
            if (gameMode == GameMode.VsComputer && logic.currentPlayer == PlayerMark.O)
                StartCoroutine(AITurn());
        }

        // ── Turno da IA com pequeno delay para dar sensação de "pensar" ──
        private IEnumerator AITurn()
        {
            aiThinking = true;
            UpdateStatusText(); // mostra "Computador pensando..."
            yield return new WaitForSeconds(0.5f);

            var (b, c) = ai.ChooseMove(logic);
            if (b >= 0)
            {
                logic.TryPlay(b, c);
                PlayMarkSound(PlayerMark.O);
                boardView?.Refresh(logic);
                UpdateStatusText();
            }

            aiThinking = false;

            if (logic.globalState != BoardState.InProgress)
                HandleGameOver();
        }

        // ================================================================
        //  Fim de partida
        // ================================================================
        private void HandleGameOver()
        {
            string msg;
            switch (logic.globalState)
            {
                case BoardState.WonByX:
                    msg = $"🏆 {nameX} venceu!";
                    scoreX++;
                    PlaySound(sfxWin);
                    break;
                case BoardState.WonByO:
                    msg = $"🏆 {nameO} venceu!";
                    scoreO++;
                    PlaySound(gameMode == GameMode.VsComputer ? sfxLose : sfxWin);
                    break;
                default:
                    msg = "Empate!";
                    PlaySound(sfxDraw);
                    break;
            }

            UpdateScoreUI();

            if (gameOverPanel)
            {
                gameOverPanel.SetActive(true);
                if (gameOverText) gameOverText.text = msg;
            }
            if (statusText) statusText.text = msg;
        }

        // ================================================================
        //  Helpers de UI
        // ================================================================
        private void UpdateStatusText()
        {
            if (!statusText) return;
            if (logic.globalState != BoardState.InProgress) return;

            if (aiThinking)
            {
                statusText.text = "Computador pensando...";
                return;
            }

            string playerName = (logic.currentPlayer == PlayerMark.X) ? nameX : nameO;
            string mark       = (logic.currentPlayer == PlayerMark.X) ? "X" : "O";
            statusText.text   = $"Vez de {playerName} ({mark})";
        }

        private void UpdateScoreUI()
        {
            if (player1ScoreText) player1ScoreText.text = scoreX.ToString();
            if (player2ScoreText) player2ScoreText.text = scoreO.ToString();
        }

        public void ResetScore()
        {
            scoreX = 0;
            scoreO = 0;
            UpdateScoreUI();
        }

        // ================================================================
        //  Áudio
        // ================================================================
        private void PlayMarkSound(PlayerMark mark)
        {
            if (mark == PlayerMark.X) PlaySound(sfxX);
            else                       PlaySound(sfxO);
        }

        private void PlaySound(AudioClip clip)
        {
            if (audioSource && clip) audioSource.PlayOneShot(clip);
        }
    }
}
