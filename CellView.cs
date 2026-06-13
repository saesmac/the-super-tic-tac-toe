// ============================================================
//  CellView.cs  –  Célula clicável individual do mini-board
// ============================================================
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SuperTicTacToe
{
    /// <summary>
    /// Attach em cada um dos 81 botões de célula.
    /// Requer um Button e um TextMeshProUGUI filho.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class CellView : MonoBehaviour
    {
        [Header("Componentes")]
        public TextMeshProUGUI markText;

        [Header("Cores das marcas")]
        public Color colorX     = new Color(0.18f, 0.46f, 0.90f, 1f); // azul
        public Color colorO     = new Color(0.90f, 0.25f, 0.25f, 1f); // vermelho
        public Color colorEmpty = new Color(0.5f,  0.5f,  0.5f,  0.3f);

        [Header("Hover")]
        public Color hoverColor = new Color(1f, 1f, 0.6f, 0.4f);

        private Button button;
        private Image  bgImage;
        private int    boardIndex;
        private int    cellIndex;

        private void Awake()
        {
            button  = GetComponent<Button>();
            bgImage = GetComponent<Image>();
            button.onClick.AddListener(OnClick);
        }

        public void SetIndices(int board, int cell)
        {
            boardIndex = board;
            cellIndex  = cell;
        }

        public void SetMark(PlayerMark mark)
        {
            if (markText == null) return;
            switch (mark)
            {
                case PlayerMark.X:
                    markText.text  = "X";
                    markText.color = colorX;
                    break;
                case PlayerMark.O:
                    markText.text  = "O";
                    markText.color = colorO;
                    break;
                default:
                    markText.text  = "";
                    markText.color = colorEmpty;
                    break;
            }
        }

        public void SetInteractable(bool interactable)
        {
            button.interactable = interactable;
            // Feedback visual: células jogáveis ficam mais claras
            if (bgImage)
            {
                Color c = bgImage.color;
                c.a = interactable ? 1f : 0.6f;
                bgImage.color = c;
            }
        }

        private void OnClick()
        {
            GameManager.Instance?.OnCellClicked(boardIndex, cellIndex);
        }

        // ── Chamado pelo EventSystem (pointer enter/exit) ─────────────────
        public void OnPointerEnter()
        {
            if (button.interactable && bgImage) bgImage.color = hoverColor;
        }

        public void OnPointerExit()
        {
            if (bgImage) bgImage.color = Color.white;
        }
    }
}
