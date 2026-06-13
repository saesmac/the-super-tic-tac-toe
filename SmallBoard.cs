// ============================================================
//  SmallBoard.cs  –  Lógica de um tabuleiro 3x3 interno
// ============================================================
using UnityEngine;

namespace SuperTicTacToe
{
    /// <summary>
    /// Representa um dos 9 mini-tabuleiros 3x3 do Super Jogo da Velha.
    /// Não contém nenhuma referência visual – só lógica pura.
    /// </summary>
    [System.Serializable]
    public class SmallBoard
    {
        // Índice 0-8  (linha * 3 + coluna)
        public PlayerMark[] cells = new PlayerMark[9];
        public BoardState   state = BoardState.InProgress;

        // Padrões vencedores (índices dentro do mini-tabuleiro)
        private static readonly int[][] WIN_PATTERNS = new int[][]
        {
            new[]{ 0,1,2 }, new[]{ 3,4,5 }, new[]{ 6,7,8 }, // linhas
            new[]{ 0,3,6 }, new[]{ 1,4,7 }, new[]{ 2,5,8 }, // colunas
            new[]{ 0,4,8 }, new[]{ 2,4,6 }                  // diagonais
        };

        public void Reset()
        {
            for (int i = 0; i < 9; i++) cells[i] = PlayerMark.None;
            state = BoardState.InProgress;
        }

        /// <summary>Tenta colocar uma marca. Retorna false se a célula já estiver ocupada ou o board encerrado.</summary>
        public bool TryPlay(int cellIndex, PlayerMark mark)
        {
            if (state != BoardState.InProgress) return false;
            if (cells[cellIndex] != PlayerMark.None) return false;

            cells[cellIndex] = mark;
            UpdateState();
            return true;
        }

        public bool IsFull()
        {
            foreach (var c in cells)
                if (c == PlayerMark.None) return false;
            return true;
        }

        public bool IsAvailable() => state == BoardState.InProgress && !IsFull();

        private void UpdateState()
        {
            foreach (var pattern in WIN_PATTERNS)
            {
                PlayerMark a = cells[pattern[0]];
                if (a == PlayerMark.None) continue;
                if (a == cells[pattern[1]] && a == cells[pattern[2]])
                {
                    state = (a == PlayerMark.X) ? BoardState.WonByX : BoardState.WonByO;
                    return;
                }
            }
            if (IsFull()) state = BoardState.Draw;
        }

        /// <summary>Retorna o vencedor deste mini-board, ou None.</summary>
        public PlayerMark Winner()
        {
            if (state == BoardState.WonByX) return PlayerMark.X;
            if (state == BoardState.WonByO) return PlayerMark.O;
            return PlayerMark.None;
        }
    }
}
