// ============================================================
//  BoardView.cs  –  Visão do tabuleiro principal (9 mini-boards)
// ============================================================
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SuperTicTacToe
{
    /// <summary>
    /// Attach to o GameObject raiz do tabuleiro.
    /// Crie 9 filhos SmallBoardView numerados de 0 a 8.
    /// </summary>
    public class BoardView : MonoBehaviour
    {
        [Header("9 Mini-Boards (ordem: linha a linha, esq→dir)")]
        public SmallBoardView[] smallBoardViews = new SmallBoardView[9];

        // Cores de destaque dos tabuleiros ativos / conquistados
        [Header("Cores")]
        public Color colorActive   = new Color(1f, 0.95f, 0.6f, 1f);   // amarelo claro
        public Color colorIdle     = new Color(0.95f, 0.95f, 0.95f, 1f);
        public Color colorWonX     = new Color(0.6f, 0.85f, 1f, 1f);   // azul claro
        public Color colorWonO     = new Color(1f, 0.7f, 0.7f, 1f);    // vermelho claro
        public Color colorDraw     = new Color(0.8f, 0.8f, 0.8f, 1f);

        // ── Redesenha o estado inteiro ───────────────────────────────────
        public void Refresh(GameLogic logic)
        {
            for (int i = 0; i < 9; i++)
            {
                var view  = smallBoardViews[i];
                var board = logic.boards[i];

                if (view == null) continue;

                // Atualiza as células individuais
                view.Refresh(board, i, logic);

                // Cor de fundo do mini-board
                Color bg;
                switch (board.state)
                {
                    case BoardState.WonByX: bg = colorWonX; break;
                    case BoardState.WonByO: bg = colorWonO; break;
                    case BoardState.Draw:   bg = colorDraw;  break;
                    default:
                        bool isForced = (logic.forcedBoardIndex == -1 && board.IsAvailable())
                                     || logic.forcedBoardIndex == i;
                        bg = (isForced && logic.globalState == BoardState.InProgress)
                           ? colorActive : colorIdle;
                        break;
                }
                view.SetBackground(bg);

                // Overlay de vitória (X grande ou O grande)
                view.ShowWinOverlay(board.Winner());
            }
        }
    }
}
