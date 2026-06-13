// ============================================================
//  SmallBoardView.cs  –  Visão de um mini-tabuleiro 3x3
// ============================================================
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SuperTicTacToe
{
    /// <summary>
    /// Attach em cada um dos 9 mini-boards.
    /// Filho direto do BoardView.
    /// </summary>
    public class SmallBoardView : MonoBehaviour
    {
        [Header("9 Células (0-8, linha a linha)")]
        public CellView[] cellViews = new CellView[9];

        [Header("Componentes visuais")]
        public Image           background;
        public GameObject      winOverlay;    // painel semitransparente exibido ao vencer
        public TextMeshProUGUI winOverlayText; // exibe X ou O grande

        private int boardIndex;

        public void SetBoardIndex(int idx) => boardIndex = idx;

        // ── Atualiza todas as células ────────────────────────────────────
        public void Refresh(SmallBoard board, int bIndex, GameLogic logic)
        {
            boardIndex = bIndex;

            bool boardPlayable = board.IsAvailable()
                              && logic.globalState == BoardState.InProgress
                              && (logic.forcedBoardIndex == -1 || logic.forcedBoardIndex == bIndex);

            for (int i = 0; i < 9; i++)
            {
                if (cellViews[i] == null) continue;

                cellViews[i].SetMark(board.cells[i]);

                bool cellPlayable = boardPlayable
                                 && board.cells[i] == PlayerMark.None
                                 && board.state == BoardState.InProgress;
                cellViews[i].SetInteractable(cellPlayable);
                cellViews[i].SetIndices(bIndex, i);
            }
        }

        public void SetBackground(Color c)
        {
            if (background) background.color = c;
        }

        public void ShowWinOverlay(PlayerMark winner)
        {
            if (winOverlay == null) return;
            bool show = (winner != PlayerMark.None);
            winOverlay.SetActive(show);
            if (show && winOverlayText)
                winOverlayText.text = (winner == PlayerMark.X) ? "X" : "O";
        }
    }
}
