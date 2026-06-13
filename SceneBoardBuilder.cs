// ============================================================
//  SceneBoardBuilder.cs  –  Monta toda a hierarquia de UI em runtime
//  Attach este script num GameObject vazio na cena.
//  Não é necessário nenhum prefab manual – tudo é criado aqui.
// ============================================================
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SuperTicTacToe
{
    public class SceneBoardBuilder : MonoBehaviour
    {
        // ── Paleta de cores ──────────────────────────────────────────────
        private static readonly Color C_BG         = new Color(0.11f, 0.13f, 0.18f);
        private static readonly Color C_PANEL      = new Color(0.16f, 0.19f, 0.26f);
        private static readonly Color C_BORDER     = new Color(0.25f, 0.30f, 0.42f);
        private static readonly Color C_CELL       = new Color(0.20f, 0.24f, 0.33f);
        private static readonly Color C_CELL_HOV   = new Color(0.28f, 0.34f, 0.46f);
        private static readonly Color C_X          = new Color(0.35f, 0.72f, 1.00f);
        private static readonly Color C_O          = new Color(1.00f, 0.45f, 0.45f);
        private static readonly Color C_TEXT       = new Color(0.90f, 0.93f, 1.00f);
        private static readonly Color C_ACCENT     = new Color(1.00f, 0.80f, 0.20f);
        private static readonly Color C_BTN        = new Color(0.27f, 0.55f, 0.90f);
        private static readonly Color C_BTN_HOV    = new Color(0.35f, 0.65f, 1.00f);
        private static readonly Color C_ACTIVE_BRD = new Color(0.30f, 0.36f, 0.52f);
        private static readonly Color C_IDLE_BRD   = new Color(0.19f, 0.22f, 0.30f);

        private Canvas       rootCanvas;
        private GameManager  gm;
        private BoardView    boardView;

        // Arrays de referências
        private SmallBoardView[] sbViews  = new SmallBoardView[9];
        private CellView[][]     cellMatrix = new CellView[9][];

        // UI panels
        private GameObject menuPanel;
        private GameObject gamePanel;
        private GameObject overPanel;

        // ── Status / score
        private TextMeshProUGUI statusTMP;
        private TextMeshProUGUI score1TMP;
        private TextMeshProUGUI score2TMP;
        private TextMeshProUGUI name1TMP;
        private TextMeshProUGUI name2TMP;

        // ── Menu refs
        private TMP_InputField  inp1;
        private TMP_InputField  inp2;
        private TextMeshProUGUI modeLabel;
        private TextMeshProUGUI diffLabel;
        private TextMeshProUGUI overTMP;

        // ── Botões de toggle
        private Button btnModeHuman;
        private Button btnModeCPU;
        private Button[] btnDiff = new Button[3];

        // ─────────────────────────────────────────────────────────────────
        private void Awake()
        {
            BuildScene();
            SetupGameManager();
        }

        // =================================================================
        //  1. Canvas raiz
        // =================================================================
        private void BuildScene()
        {
            // Fundo da câmera
            Camera.main.backgroundColor = C_BG;
            Camera.main.clearFlags      = CameraClearFlags.SolidColor;

            // Canvas
            var cvGO = new GameObject("Canvas");
            rootCanvas = cvGO.AddComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = 0;
            var cs = cvGO.AddComponent<CanvasScaler>();
            cs.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1080, 1920);
            cs.matchWidthOrHeight  = 0.5f;
            cvGO.AddComponent<GraphicRaycaster>();

            // EventSystem (só um na cena)
            if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<UnityEngine.EventSystems.EventSystem>();
                es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            BuildBackground(cvGO.transform);
            BuildMenuPanel(cvGO.transform);
            BuildGamePanel(cvGO.transform);
            BuildOverPanel(cvGO.transform);

            menuPanel.SetActive(true);
            gamePanel.SetActive(false);
            overPanel.SetActive(false);
        }

        // =================================================================
        //  2. Fundo degradê decorativo
        // =================================================================
        private void BuildBackground(Transform parent)
        {
            var bg = MakeRectFull("Background", parent);
            var img = bg.AddComponent<Image>();
            img.color = C_BG;
        }

        // =================================================================
        //  3. Painel de Menu
        // =================================================================
        private void BuildMenuPanel(Transform parent)
        {
            menuPanel = MakeRectFull("MenuPanel", parent).gameObject;
            var img = menuPanel.AddComponent<Image>();
            img.color = new Color(0,0,0,0.85f);

            var rect = menuPanel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;

            // ── Título ──────────────────────────────────────────────────
            var title = MakeTMP("Title", menuPanel.transform, 72, FontStyles.Bold);
            title.text      = "Super Jogo\nda Velha";
            title.color     = C_ACCENT;
            title.alignment = TextAlignmentOptions.Center;
            var tR = title.GetComponent<RectTransform>();
            tR.anchorMin = new Vector2(0.05f, 0.72f);
            tR.anchorMax = new Vector2(0.95f, 0.88f);
            tR.offsetMin = tR.offsetMax = Vector2.zero;

            // ── Modo de jogo ─────────────────────────────────────────────
            var modeLabel = MakeTMP("ModeLabel", menuPanel.transform, 36);
            modeLabel.text      = "Modo de Jogo";
            modeLabel.color     = C_TEXT;
            modeLabel.alignment = TextAlignmentOptions.Center;
            var mlR = modeLabel.GetComponent<RectTransform>();
            mlR.anchorMin = new Vector2(0.05f, 0.63f);
            mlR.anchorMax = new Vector2(0.95f, 0.69f);
            mlR.offsetMin = mlR.offsetMax = Vector2.zero;

            // Botões de modo
            btnModeHuman = MakeButton("BtnModeHuman", menuPanel.transform,
                "👥 2 Jogadores",
                new Vector2(0.05f, 0.56f), new Vector2(0.48f, 0.63f));
            btnModeCPU = MakeButton("BtnModeCPU", menuPanel.transform,
                "🤖 Vs Computador",
                new Vector2(0.52f, 0.56f), new Vector2(0.95f, 0.63f));

            // ── Dificuldade ──────────────────────────────────────────────
            var diffLbl = MakeTMP("DiffLabel", menuPanel.transform, 36);
            diffLbl.text      = "Dificuldade";
            diffLbl.color     = C_TEXT;
            diffLbl.alignment = TextAlignmentOptions.Center;
            var dlR = diffLbl.GetComponent<RectTransform>();
            dlR.anchorMin = new Vector2(0.05f, 0.49f);
            dlR.anchorMax = new Vector2(0.95f, 0.55f);
            dlR.offsetMin = dlR.offsetMax = Vector2.zero;

            string[] diffs  = { "Fácil", "Médio", "Difícil" };
            float[]  xs     = { 0.05f, 0.37f, 0.69f };
            float[]  xe     = { 0.35f, 0.65f, 0.95f };
            for (int d = 0; d < 3; d++)
            {
                btnDiff[d] = MakeButton($"BtnDiff{d}", menuPanel.transform,
                    diffs[d],
                    new Vector2(xs[d], 0.43f), new Vector2(xe[d], 0.49f));
            }

            // ── Nomes ────────────────────────────────────────────────────
            var n1Lbl = MakeTMP("N1Lbl", menuPanel.transform, 32);
            n1Lbl.text = "Nome – Jogador 1 (X)";
            n1Lbl.color = C_X;
            n1Lbl.alignment = TextAlignmentOptions.Left;
            SetAnchors(n1Lbl.rectTransform, 0.05f, 0.36f, 0.95f, 0.41f);

            inp1 = MakeInputField("Inp1", menuPanel.transform, "Jogador 1");
            SetAnchors(inp1.GetComponent<RectTransform>(), 0.05f, 0.30f, 0.95f, 0.36f);

            var n2Lbl = MakeTMP("N2Lbl", menuPanel.transform, 32);
            n2Lbl.text = "Nome – Jogador 2 (O)";
            n2Lbl.color = C_O;
            n2Lbl.alignment = TextAlignmentOptions.Left;
            SetAnchors(n2Lbl.rectTransform, 0.05f, 0.23f, 0.95f, 0.28f);

            inp2 = MakeInputField("Inp2", menuPanel.transform, "Jogador 2");
            SetAnchors(inp2.GetComponent<RectTransform>(), 0.05f, 0.17f, 0.95f, 0.23f);

            // ── Botão Iniciar ─────────────────────────────────────────────
            var btnStart = MakeButton("BtnStart", menuPanel.transform,
                "▶  INICIAR JOGO",
                new Vector2(0.15f, 0.07f), new Vector2(0.85f, 0.15f));
            SetButtonColor(btnStart, C_ACCENT, new Color(0.2f,0.1f,0f));

            // ── Wiring ───────────────────────────────────────────────────
            this.btnModeHuman.onClick.AddListener(OnClickModeHuman);
            this.btnModeCPU  .onClick.AddListener(OnClickModeCPU);
            btnDiff[0].onClick.AddListener(() => OnClickDiff(Difficulty.Easy));
            btnDiff[1].onClick.AddListener(() => OnClickDiff(Difficulty.Medium));
            btnDiff[2].onClick.AddListener(() => OnClickDiff(Difficulty.Hard));
            btnStart.onClick.AddListener(OnClickStart);

            RefreshMenuToggles();
        }

        // =================================================================
        //  4. Painel de Jogo
        // =================================================================
        private void BuildGamePanel(Transform parent)
        {
            gamePanel = new GameObject("GamePanel");
            var gR = gamePanel.AddComponent<RectTransform>();
            gamePanel.transform.SetParent(parent, false);
            gR.anchorMin = Vector2.zero; gR.anchorMax = Vector2.one;
            gR.offsetMin = gR.offsetMax = Vector2.zero;

            // ── Cabeçalho ────────────────────────────────────────────────
            BuildHeader(gamePanel.transform);

            // ── Tabuleiro ────────────────────────────────────────────────
            BuildMainBoard(gamePanel.transform);

            // ── Botões de ação ────────────────────────────────────────────
            var btnRestart = MakeButton("BtnRestart", gamePanel.transform,
                "🔄  Reiniciar",
                new Vector2(0.05f, 0.02f), new Vector2(0.47f, 0.09f));
            var btnMenu = MakeButton("BtnMenu", gamePanel.transform,
                "☰  Menu",
                new Vector2(0.53f, 0.02f), new Vector2(0.95f, 0.09f));

            btnRestart.onClick.AddListener(() =>
            {
                if (gm) gm.RestartGame();
            });
            btnMenu.onClick.AddListener(() =>
            {
                gamePanel.SetActive(false);
                menuPanel.SetActive(true);
            });
        }

        // ── Cabeçalho com placar ─────────────────────────────────────────
        private void BuildHeader(Transform parent)
        {
            // Painel fundo
            var hdr = new GameObject("Header");
            var hR  = hdr.AddComponent<RectTransform>();
            hdr.transform.SetParent(parent, false);
            hR.anchorMin = new Vector2(0, 0.88f);
            hR.anchorMax = Vector2.one;
            hR.offsetMin = hR.offsetMax = Vector2.zero;
            var hImg = hdr.AddComponent<Image>();
            hImg.color = C_PANEL;

            // Player 1 score
            name1TMP = MakeTMP("Name1", hdr.transform, 30, FontStyles.Bold);
            name1TMP.text = "Jogador 1 (X)";
            name1TMP.color = C_X;
            name1TMP.alignment = TextAlignmentOptions.Center;
            SetAnchors(name1TMP.rectTransform, 0.02f, 0.55f, 0.35f, 1.0f);

            score1TMP = MakeTMP("Score1", hdr.transform, 56, FontStyles.Bold);
            score1TMP.text = "0";
            score1TMP.color = C_X;
            score1TMP.alignment = TextAlignmentOptions.Center;
            SetAnchors(score1TMP.rectTransform, 0.02f, 0.05f, 0.35f, 0.60f);

            // VS
            var vs = MakeTMP("VS", hdr.transform, 42, FontStyles.Bold);
            vs.text = "VS";
            vs.color = C_ACCENT;
            vs.alignment = TextAlignmentOptions.Center;
            SetAnchors(vs.rectTransform, 0.38f, 0.10f, 0.62f, 0.90f);

            // Player 2 score
            name2TMP = MakeTMP("Name2", hdr.transform, 30, FontStyles.Bold);
            name2TMP.text = "Jogador 2 (O)";
            name2TMP.color = C_O;
            name2TMP.alignment = TextAlignmentOptions.Center;
            SetAnchors(name2TMP.rectTransform, 0.65f, 0.55f, 0.98f, 1.0f);

            score2TMP = MakeTMP("Score2", hdr.transform, 56, FontStyles.Bold);
            score2TMP.text = "0";
            score2TMP.color = C_O;
            score2TMP.alignment = TextAlignmentOptions.Center;
            SetAnchors(score2TMP.rectTransform, 0.65f, 0.05f, 0.98f, 0.60f);

            // Status
            statusTMP = MakeTMP("Status", parent, 38, FontStyles.Bold);
            statusTMP.text = "Vez de Jogador 1 (X)";
            statusTMP.color = C_TEXT;
            statusTMP.alignment = TextAlignmentOptions.Center;
            SetAnchors(statusTMP.rectTransform, 0.02f, 0.82f, 0.98f, 0.88f);
        }

        // ── Tabuleiro principal 3×3 de mini-boards ───────────────────────
        private void BuildMainBoard(Transform parent)
        {
            // Container do tabuleiro
            var board = new GameObject("MainBoard");
            board.transform.SetParent(parent, false);
            var bR = board.AddComponent<RectTransform>();
            bR.anchorMin = new Vector2(0.02f, 0.10f);
            bR.anchorMax = new Vector2(0.98f, 0.82f);
            bR.offsetMin = bR.offsetMax = Vector2.zero;
            var bImg = board.AddComponent<Image>();
            bImg.color = C_BORDER;

            // Adiciona GridLayoutGroup
            var grid = board.AddComponent<GridLayoutGroup>();
            grid.constraint      = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 3;
            grid.spacing         = new Vector2(6, 6);
            grid.padding         = new RectOffset(6, 6, 6, 6);
            grid.childAlignment  = TextAnchor.MiddleCenter;
            // cellSize será calculado no ContentSizeFitter mas usamos AspectRatioFitter por mini-board
            grid.cellSize        = new Vector2(330, 330);

            // Cria BoardView
            boardView = board.AddComponent<BoardView>();
            boardView.smallBoardViews = sbViews;
            boardView.colorActive = C_ACTIVE_BRD;
            boardView.colorIdle   = C_IDLE_BRD;
            boardView.colorWonX   = new Color(0.22f, 0.50f, 0.80f, 1f);
            boardView.colorWonO   = new Color(0.75f, 0.22f, 0.22f, 1f);
            boardView.colorDraw   = new Color(0.30f, 0.30f, 0.30f, 1f);

            // Cria os 9 mini-boards
            for (int b = 0; b < 9; b++)
                sbViews[b] = BuildSmallBoard(board.transform, b);
        }

        // ── Um mini-board 3×3 ────────────────────────────────────────────
        private SmallBoardView BuildSmallBoard(Transform parent, int bIndex)
        {
            var sb = new GameObject($"SmallBoard_{bIndex}");
            sb.transform.SetParent(parent, false);
            var sbR = sb.AddComponent<RectTransform>();
            // O GridLayoutGroup vai dimensionar; só precisamos do RectTransform

            var sbImg = sb.AddComponent<Image>();
            sbImg.color = C_IDLE_BRD;

            var sbView = sb.AddComponent<SmallBoardView>();

            // Grid interno 3×3
            var innerGrid = sb.AddComponent<GridLayoutGroup>();
            innerGrid.constraint      = GridLayoutGroup.Constraint.FixedColumnCount;
            innerGrid.constraintCount = 3;
            innerGrid.spacing         = new Vector2(3, 3);
            innerGrid.padding         = new RectOffset(4, 4, 4, 4);
            innerGrid.childAlignment  = TextAnchor.MiddleCenter;
            innerGrid.cellSize        = new Vector2(100, 100);

            // Cria 9 células
            cellMatrix[bIndex] = new CellView[9];
            for (int c = 0; c < 9; c++)
                cellMatrix[bIndex][c] = BuildCell(sb.transform, bIndex, c);

            sbView.cellViews = cellMatrix[bIndex];

            // Overlay de vitória
            var overlay = new GameObject("WinOverlay");
            overlay.transform.SetParent(sb.transform, false);
            var ovR = overlay.AddComponent<RectTransform>();
            ovR.anchorMin = Vector2.zero; ovR.anchorMax = Vector2.one;
            ovR.offsetMin = ovR.offsetMax = Vector2.zero;
            var ovImg = overlay.AddComponent<Image>();
            ovImg.color = new Color(0, 0, 0, 0.55f);
            overlay.transform.SetAsLastSibling();

            var ovTMP = MakeTMP("WinText", overlay.transform, 120, FontStyles.Bold);
            ovTMP.alignment = TextAlignmentOptions.Center;
            ovTMP.color     = C_TEXT;
            SetAnchors(ovTMP.rectTransform, 0, 0, 1, 1);

            sbView.winOverlay     = overlay;
            sbView.winOverlayText = ovTMP;
            sbView.background     = sbImg;
            overlay.SetActive(false);

            return sbView;
        }

        // ── Uma célula clicável ──────────────────────────────────────────
        private CellView BuildCell(Transform parent, int bIndex, int cIndex)
        {
            var cell = new GameObject($"Cell_{bIndex}_{cIndex}");
            cell.transform.SetParent(parent, false);
            cell.AddComponent<RectTransform>();

            var img = cell.AddComponent<Image>();
            img.color = C_CELL;

            var btn = cell.AddComponent<Button>();
            var colors = btn.colors;
            colors.normalColor      = C_CELL;
            colors.highlightedColor = C_CELL_HOV;
            colors.pressedColor     = new Color(0.15f, 0.18f, 0.25f);
            colors.disabledColor    = new Color(0.15f, 0.17f, 0.22f, 0.6f);
            btn.colors = colors;
            btn.targetGraphic = img;

            // Texto da marca
            var markGO = new GameObject("Mark");
            markGO.transform.SetParent(cell.transform, false);
            var markR = markGO.AddComponent<RectTransform>();
            markR.anchorMin = Vector2.zero; markR.anchorMax = Vector2.one;
            markR.offsetMin = markR.offsetMax = Vector2.zero;

            var markTMP = markGO.AddComponent<TextMeshProUGUI>();
            markTMP.fontSize  = 60;
            markTMP.fontStyle = FontStyles.Bold;
            markTMP.alignment = TextAlignmentOptions.Center;
            markTMP.color     = Color.clear;

            var cv = cell.AddComponent<CellView>();
            cv.markText  = markTMP;
            cv.colorX    = C_X;
            cv.colorO    = C_O;
            cv.colorEmpty = Color.clear;
            cv.SetIndices(bIndex, cIndex);

            return cv;
        }

        // =================================================================
        //  5. Painel de Game Over
        // =================================================================
        private void BuildOverPanel(Transform parent)
        {
            overPanel = new GameObject("OverPanel");
            var oR = overPanel.AddComponent<RectTransform>();
            overPanel.transform.SetParent(parent, false);
            oR.anchorMin = new Vector2(0.05f, 0.30f);
            oR.anchorMax = new Vector2(0.95f, 0.70f);
            oR.offsetMin = oR.offsetMax = Vector2.zero;
            var oImg = overPanel.AddComponent<Image>();
            oImg.color = C_PANEL;

            // Borda arredondada simulada com outline
            var outline = overPanel.AddComponent<Outline>();
            outline.effectColor    = C_ACCENT;
            outline.effectDistance = new Vector2(3, 3);

            overTMP = MakeTMP("OverText", overPanel.transform, 60, FontStyles.Bold);
            overTMP.text      = "";
            overTMP.color     = C_TEXT;
            overTMP.alignment = TextAlignmentOptions.Center;
            SetAnchors(overTMP.rectTransform, 0.05f, 0.55f, 0.95f, 0.90f);

            var btnRestart = MakeButton("OvBtnRestart", overPanel.transform,
                "🔄  Jogar Novamente",
                new Vector2(0.10f, 0.30f), new Vector2(0.90f, 0.50f));
            SetButtonColor(btnRestart, C_ACCENT, new Color(0.15f, 0.10f, 0f));

            var btnMenu = MakeButton("OvBtnMenu", overPanel.transform,
                "☰  Menu Principal",
                new Vector2(0.10f, 0.08f), new Vector2(0.90f, 0.28f));

            btnRestart.onClick.AddListener(() =>
            {
                overPanel.SetActive(false);
                if (gm) gm.RestartGame();
            });
            btnMenu.onClick.AddListener(() =>
            {
                overPanel.SetActive(false);
                gamePanel.SetActive(false);
                menuPanel.SetActive(true);
            });
        }

        // =================================================================
        //  6. GameManager
        // =================================================================
        private void SetupGameManager()
        {
            var gmGO = new GameObject("GameManager");
            gm = gmGO.AddComponent<GameManager>();

            gm.boardView         = boardView;
            gm.statusText        = statusTMP;
            gm.player1ScoreText  = score1TMP;
            gm.player2ScoreText  = score2TMP;
            gm.player1NameText   = name1TMP;
            gm.player2NameText   = name2TMP;
            gm.menuPanel         = menuPanel;
            gm.gameOverPanel     = overPanel;
            gm.gameOverText      = overTMP;
            gm.player1NameInput  = inp1;
            gm.player2NameInput  = inp2;

            // AudioSource
            var audio = gmGO.AddComponent<AudioSource>();
            audio.playOnAwake = false;
            gm.audioSource = audio;
        }

        // =================================================================
        //  7. Callbacks de menu
        // =================================================================
        private void OnClickModeHuman()
        {
            if (gm) gm.SetModeTwoPlayers();
            RefreshMenuToggles();
        }
        private void OnClickModeCPU()
        {
            if (gm) gm.SetModeVsComputer();
            RefreshMenuToggles();
        }
        private void OnClickDiff(Difficulty d)
        {
            if (gm) {
                switch (d) {
                    case Difficulty.Easy:   gm.SetDifficultyEasy();   break;
                    case Difficulty.Medium: gm.SetDifficultyMedium(); break;
                    case Difficulty.Hard:   gm.SetDifficultyHard();   break;
                }
            }
            RefreshMenuToggles();
        }
        private void OnClickStart()
        {
            menuPanel.SetActive(false);
            gamePanel.SetActive(true);
            if (gm) gm.StartGame();
        }

        private void RefreshMenuToggles()
        {
            bool isCPU = gm != null && gm.gameMode == GameMode.VsComputer;
            HighlightButton(btnModeHuman, !isCPU);
            HighlightButton(btnModeCPU,   isCPU);
            for (int d = 0; d < 3; d++)
            {
                bool sel = gm != null && (int)gm.difficulty == d;
                HighlightButton(btnDiff[d], sel);
            }
        }

        // =================================================================
        //  Helpers de construção de UI
        // =================================================================
        private RectTransform MakeRectFull(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var r = go.AddComponent<RectTransform>();
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
            return r;
        }

        private TextMeshProUGUI MakeTMP(string name, Transform parent,
            float size, FontStyles style = FontStyles.Normal)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();
            var t = go.AddComponent<TextMeshProUGUI>();
            t.fontSize  = size;
            t.fontStyle = style;
            t.color     = C_TEXT;
            t.enableWordWrapping = true;
            return t;
        }

        private Button MakeButton(string name, Transform parent, string label,
            Vector2 anchorMin, Vector2 anchorMax)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var r = go.AddComponent<RectTransform>();
            r.anchorMin = anchorMin; r.anchorMax = anchorMax;
            r.offsetMin = r.offsetMax = Vector2.zero;

            var img = go.AddComponent<Image>();
            img.color = C_BTN;

            var btn = go.AddComponent<Button>();
            var c   = btn.colors;
            c.normalColor      = C_BTN;
            c.highlightedColor = C_BTN_HOV;
            c.pressedColor     = new Color(0.15f, 0.35f, 0.65f);
            btn.colors = c;
            btn.targetGraphic = img;

            var txt = MakeTMP("Label", go.transform, 34, FontStyles.Bold);
            txt.text      = label;
            txt.color     = Color.white;
            txt.alignment = TextAlignmentOptions.Center;
            SetAnchors(txt.rectTransform, 0.02f, 0.05f, 0.98f, 0.95f);

            return btn;
        }

        private void SetButtonColor(Button btn, Color normal, Color textColor)
        {
            if (btn.targetGraphic is Image img) img.color = normal;
            var c = btn.colors;
            c.normalColor      = normal;
            c.highlightedColor = normal * 1.15f;
            c.pressedColor     = normal * 0.8f;
            btn.colors = c;
            var lbl = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (lbl) lbl.color = textColor;
        }

        private void HighlightButton(Button btn, bool on)
        {
            if (btn == null) return;
            if (btn.targetGraphic is Image img)
                img.color = on ? C_ACCENT : C_BTN;
            var c = btn.colors;
            c.normalColor = on ? C_ACCENT : C_BTN;
            btn.colors = c;
        }

        private TMP_InputField MakeInputField(string name, Transform parent, string placeholder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();

            var img = go.AddComponent<Image>();
            img.color = new Color(0.12f, 0.14f, 0.20f);

            var field = go.AddComponent<TMP_InputField>();

            // Viewport
            var vpGO = new GameObject("Viewport");
            vpGO.transform.SetParent(go.transform, false);
            var vpR = vpGO.AddComponent<RectTransform>();
            vpR.anchorMin = Vector2.zero; vpR.anchorMax = Vector2.one;
            vpR.offsetMin = new Vector2(8, 4); vpR.offsetMax = new Vector2(-8, -4);
            vpGO.AddComponent<RectMask2D>();

            // Text area
            var txtGO = new GameObject("Text");
            txtGO.transform.SetParent(vpGO.transform, false);
            var txtR = txtGO.AddComponent<RectTransform>();
            txtR.anchorMin = Vector2.zero; txtR.anchorMax = Vector2.one;
            txtR.offsetMin = txtR.offsetMax = Vector2.zero;
            var tmp = txtGO.AddComponent<TextMeshProUGUI>();
            tmp.fontSize  = 34;
            tmp.color     = C_TEXT;
            tmp.alignment = TextAlignmentOptions.Left;

            // Placeholder
            var phGO = new GameObject("Placeholder");
            phGO.transform.SetParent(vpGO.transform, false);
            var phR = phGO.AddComponent<RectTransform>();
            phR.anchorMin = Vector2.zero; phR.anchorMax = Vector2.one;
            phR.offsetMin = phR.offsetMax = Vector2.zero;
            var phTMP = phGO.AddComponent<TextMeshProUGUI>();
            phTMP.text      = placeholder;
            phTMP.fontSize  = 34;
            phTMP.color     = new Color(0.5f, 0.5f, 0.5f, 0.7f);
            phTMP.alignment = TextAlignmentOptions.Left;
            phTMP.fontStyle = FontStyles.Italic;

            field.textViewport        = vpR;
            field.textComponent       = tmp;
            field.placeholder         = phTMP;
            field.characterLimit      = 20;
            field.contentType         = TMP_InputField.ContentType.Standard;

            return field;
        }

        private void SetAnchors(RectTransform r,
            float xMin, float yMin, float xMax, float yMax)
        {
            r.anchorMin = new Vector2(xMin, yMin);
            r.anchorMax = new Vector2(xMax, yMax);
            r.offsetMin = r.offsetMax = Vector2.zero;
        }
    }
}
