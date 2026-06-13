// ============================================================
//  AIPlayer.cs  –  Inteligência Artificial (Easy / Medium / Hard)
// ============================================================
using System.Collections.Generic;
using UnityEngine;

namespace SuperTicTacToe
{
    public class AIPlayer
    {
        private PlayerMark aiMark;
        private PlayerMark humanMark;
        private Difficulty  difficulty;

        public AIPlayer(PlayerMark mark, Difficulty diff)
        {
            aiMark    = mark;
            humanMark = (mark == PlayerMark.X) ? PlayerMark.O : PlayerMark.X;
            difficulty = diff;
        }

        // ── Ponto de entrada: devolve (boardIndex, cellIndex) ────────────
        public (int board, int cell) ChooseMove(GameLogic logic)
        {
            var moves = logic.GetValidMoves();
            if (moves.Count == 0) return (-1, -1);

            switch (difficulty)
            {
                case Difficulty.Easy:   return EasyMove(logic, moves);
                case Difficulty.Medium: return MediumMove(logic, moves);
                default:                return HardMove(logic, moves);
            }
        }

        // ── FÁCIL: jogada aleatória ──────────────────────────────────────
        private (int, int) EasyMove(GameLogic logic, List<(int,int)> moves)
        {
            return moves[Random.Range(0, moves.Count)];
        }

        // ── MÉDIO: 50% melhor, 50% aleatório ────────────────────────────
        private (int, int) MediumMove(GameLogic logic, List<(int,int)> moves)
        {
            if (Random.value < 0.5f) return EasyMove(logic, moves);
            return BestMoveShallow(logic, moves, depth: 2);
        }

        // ── DIFÍCIL: minimax com alpha-beta, profundidade 5 ─────────────
        private (int, int) HardMove(GameLogic logic, List<(int,int)> moves)
        {
            return BestMoveShallow(logic, moves, depth: 5);
        }

        private (int, int) BestMoveShallow(GameLogic logic, List<(int,int)> moves, int depth)
        {
            int best = int.MinValue;
            var bestMove = moves[0];

            foreach (var (b, c) in moves)
            {
                GameLogic clone = CloneLogic(logic);
                clone.TryPlay(b, c);
                int score = Minimax(clone, depth - 1, false, int.MinValue, int.MaxValue);
                if (score > best)
                {
                    best = score;
                    bestMove = (b, c);
                }
            }
            return bestMove;
        }

        private int Minimax(GameLogic logic, int depth, bool isMaximizing,
                            int alpha, int beta)
        {
            if (depth == 0 || logic.globalState != BoardState.InProgress)
                return logic.EvaluateBoard(aiMark);

            var moves = logic.GetValidMoves();
            if (moves.Count == 0) return logic.EvaluateBoard(aiMark);

            if (isMaximizing)
            {
                int maxEval = int.MinValue;
                foreach (var (b, c) in moves)
                {
                    GameLogic clone = CloneLogic(logic);
                    clone.TryPlay(b, c);
                    int eval = Minimax(clone, depth - 1, false, alpha, beta);
                    maxEval = Mathf.Max(maxEval, eval);
                    alpha   = Mathf.Max(alpha, eval);
                    if (beta <= alpha) break;
                }
                return maxEval;
            }
            else
            {
                int minEval = int.MaxValue;
                foreach (var (b, c) in moves)
                {
                    GameLogic clone = CloneLogic(logic);
                    clone.TryPlay(b, c);
                    int eval = Minimax(clone, depth - 1, true, alpha, beta);
                    minEval = Mathf.Min(minEval, eval);
                    beta    = Mathf.Min(beta, eval);
                    if (beta <= alpha) break;
                }
                return minEval;
            }
        }

        // ── Clonagem rápida do estado ────────────────────────────────────
        private GameLogic CloneLogic(GameLogic src)
        {
            var dst = new GameLogic();
            dst.currentPlayer   = src.currentPlayer;
            dst.globalState     = src.globalState;
            dst.forcedBoardIndex = src.forcedBoardIndex;

            for (int i = 0; i < 9; i++)
            {
                dst.metaCells[i] = src.metaCells[i];
                dst.boards[i].state = src.boards[i].state;
                src.boards[i].cells.CopyTo(dst.boards[i].cells, 0);
            }
            return dst;
        }
    }
}
