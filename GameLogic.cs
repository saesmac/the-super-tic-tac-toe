// ============================================================
//  GameLogic.cs  –  Núcleo lógico do Super Jogo da Velha
// ============================================================
using System.Collections.Generic;
using UnityEngine;

namespace SuperTicTacToe
{
    /// <summary>
    /// Estado completo do jogo sem qualquer dependência de Unity UI.
    /// O GameManager chama aqui para todas as decisões de regras.
    /// </summary>
    public class GameLogic
    {
        // 9 mini-tabuleiros  (índice = linha*3 + coluna no meta-board)
        public SmallBoard[] boards = new SmallBoard[9];

        // Meta-board: quem venceu cada mini-tabuleiro
        public PlayerMark[] metaCells = new PlayerMark[9];

        public PlayerMark currentPlayer = PlayerMark.X;
        public BoardState  globalState  = BoardState.InProgress;

        // -1 = qualquer tabuleiro disponível; 0-8 = tabuleiro obrigatório
        public int forcedBoardIndex = -1;

        private static readonly int[][] WIN_PATTERNS = new int[][]
        {
            new[]{ 0,1,2 }, new[]{ 3,4,5 }, new[]{ 6,7,8 },
            new[]{ 0,3,6 }, new[]{ 1,4,7 }, new[]{ 2,5,8 },
            new[]{ 0,4,8 }, new[]{ 2,4,6 }
        };

        public GameLogic()
        {
            for (int i = 0; i < 9; i++)
            {
                boards[i]    = new SmallBoard();
                metaCells[i] = PlayerMark.None;
            }
        }

        public void Reset()
        {
            for (int i = 0; i < 9; i++)
            {
                boards[i].Reset();
                metaCells[i] = PlayerMark.None;
            }
            currentPlayer  = PlayerMark.X;
            globalState    = BoardState.InProgress;
            forcedBoardIndex = -1;
        }

        // ── Retorna true se a jogada foi aceita ──────────────────────────
        public bool TryPlay(int boardIndex, int cellIndex)
        {
            if (globalState != BoardState.InProgress) return false;

            // Verifica se o tabuleiro destino é válido
            if (forcedBoardIndex != -1 && boardIndex != forcedBoardIndex) return false;
            if (!boards[boardIndex].IsAvailable()) return false;

            bool ok = boards[boardIndex].TryPlay(cellIndex, currentPlayer);
            if (!ok) return false;

            // Atualiza meta-cell se o mini-board foi vencido/empatado
            PlayerMark winner = boards[boardIndex].Winner();
            if (winner != PlayerMark.None)
                metaCells[boardIndex] = winner;
            else if (!boards[boardIndex].IsAvailable())
                metaCells[boardIndex] = PlayerMark.None; // empate – célula neutra

            UpdateGlobalState();
            if (globalState != BoardState.InProgress)
            {
                forcedBoardIndex = -1;
                return true;
            }

            // Próximo tabuleiro obrigatório = posição da célula jogada
            int next = cellIndex;
            forcedBoardIndex = boards[next].IsAvailable() ? next : -1;

            // Troca jogador
            currentPlayer = (currentPlayer == PlayerMark.X) ? PlayerMark.O : PlayerMark.X;
            return true;
        }

        // ── Lista de jogadas válidas (boardIndex, cellIndex) ─────────────
        public List<(int board, int cell)> GetValidMoves()
        {
            var moves = new List<(int, int)>();
            for (int b = 0; b < 9; b++)
            {
                if (forcedBoardIndex != -1 && b != forcedBoardIndex) continue;
                if (!boards[b].IsAvailable()) continue;
                for (int c = 0; c < 9; c++)
                    if (boards[b].cells[c] == PlayerMark.None)
                        moves.Add((b, c));
            }
            return moves;
        }

        // ── Verifica se algum jogador venceu no meta-tabuleiro ───────────
        private void UpdateGlobalState()
        {
            foreach (var pattern in WIN_PATTERNS)
            {
                PlayerMark a = metaCells[pattern[0]];
                if (a == PlayerMark.None) continue;
                if (a == metaCells[pattern[1]] && a == metaCells[pattern[2]])
                {
                    globalState = (a == PlayerMark.X) ? BoardState.WonByX : BoardState.WonByO;
                    return;
                }
            }

            // Empate global: todos os mini-boards encerrados sem vencedor em linha
            bool allDone = true;
            for (int i = 0; i < 9; i++)
                if (boards[i].IsAvailable()) { allDone = false; break; }

            if (allDone) globalState = BoardState.Draw;
        }

        // ── Heurística simples para IA ──────────────────────────────────
        public int EvaluateBoard(PlayerMark aiMark)
        {
            PlayerMark human = (aiMark == PlayerMark.X) ? PlayerMark.O : PlayerMark.X;
            if (globalState == (aiMark == PlayerMark.X ? BoardState.WonByX : BoardState.WonByO)) return  10000;
            if (globalState == (human  == PlayerMark.X ? BoardState.WonByX : BoardState.WonByO)) return -10000;
            if (globalState == BoardState.Draw) return 0;

            int score = 0;
            // Contar meta-cells conquistadas
            foreach (var p in WIN_PATTERNS)
            {
                int ai = 0, hu = 0;
                foreach (int idx in p)
                {
                    if (metaCells[idx] == aiMark)    ai++;
                    else if (metaCells[idx] == human) hu++;
                }
                if (hu == 0) score += ai * ai * 10;
                if (ai == 0) score -= hu * hu * 10;
            }
            return score;
        }
    }
}
