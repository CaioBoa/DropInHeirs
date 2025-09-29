using UnityEngine;
using System.Collections.Generic;
using Autobattler2D.Core;
using Autobattler2D.Logic;

namespace Autobattler2D.View
{
    /// <summary>
    /// View de DOIS tabuleiros 3×3: à ESQUERDA ficam SEMPRE as unidades do
    /// "viewer" (cliente local), e à DIREITA as do inimigo.
    ///
    /// O método UpdateView espera um BoardState já na PERSPECTIVA do cliente
    /// (LeftBoard = meu, RightBoard = inimigo). Para destacar/animar em
    /// eventos, use as versões que recebem Seat + (row,col) e informe o
    /// viewerSeat para decidir em qual tabuleiro aplicar.
    /// </summary>
    public class GridView2D : MonoBehaviour
    {
        [Header("Slots do MEU tabuleiro (esquerda): índice = row*3+col")]
        [Tooltip("9 RectTransforms para o tabuleiro da ESQUERDA (do viewer).")]
        public RectTransform[] LeftSlots = new RectTransform[9];

        [Header("Slots do tabuleiro INIMIGO (direita): índice = row*3+col")]
        [Tooltip("9 RectTransforms para o tabuleiro da DIREITA (inimigo).")]
        public RectTransform[] RightSlots = new RectTransform[9];

        [Header("Prefab UI da unidade")]
        public UnitUI UnitPrefab;

        [Header("Turn Indicator")]
        [SerializeField] private TurnIndicatorPanel turnIndicator;

        [Header("Readiness Sidebar")]
        [SerializeField] private ReadinessSidebar readinessSidebar;

        private UnitUI[] _leftUnits  = new UnitUI[9];
        private UnitUI[] _rightUnits = new UnitUI[9];

        private void Awake()
        {
            if (turnIndicator == null)
                turnIndicator = Object.FindObjectOfType<TurnIndicatorPanel>(includeInactive: true);

            if (readinessSidebar == null)
                readinessSidebar = Object.FindObjectOfType<ReadinessSidebar>(includeInactive: true);
        }

        /// <summary>
        /// Atualiza os DOIS tabuleiros com base em um BoardState já
        /// "perspectivado": LeftBoard = meu, RightBoard = inimigo.
        /// </summary>
        public void UpdateView(BoardState state)
        {
            if (state == null) { Debug.LogWarning("GridView2D.UpdateView: state null"); return; }

            // MEU tabuleiro (esquerda)
            for (int i = 0; i < BoardState.CellCount; i++)
            {
                var u = state.LeftBoard[i];
                UpdateCell(LeftSlots, _leftUnits, i, u);
            }

            // Tabuleiro INIMIGO (direita)
            for (int i = 0; i < BoardState.CellCount; i++)
            {
                var u = state.RightBoard[i];
                UpdateCell(RightSlots, _rightUnits, i, u);
            }

            readinessSidebar?.UpdateFromState(state);
        }

        /// <summary>
        /// Destaca a unidade que vai agir. Esta versão NOVA usa Seat + (row,col)
        /// e precisa saber o viewerSeat para decidir se destaca no tabuleiro
        /// esquerdo (meu) ou direito (inimigo).
        /// </summary>
        public void HighlightActor(Seat actorSeat, int row, int col, Seat viewerSeat)
        {
            ClearHighlights();

            int idx = BoardState.IndexOf(row, col);
            if (idx < 0 || idx >= BoardState.CellCount)
                return;

            UnitUI target = null;
            if (actorSeat == viewerSeat)
            {
                target = _leftUnits[idx];
            }
            else
            {
                target = _rightUnits[idx];
            }

            ShowTurnIndicator(target);
        }

        public void AnimateReadiness(IReadOnlyList<ReadinessAdvance> advances, float duration)

        {

            readinessSidebar?.PlayAdvance(advances, duration);

        }



        /// <summary>
        /// Exibe/propaga a ação (animações simples). Versão NOVA que recebe Seat + (row,col)
        /// do ator, e (row,col) do alvo quando existir. Usa viewerSeat para escolher em qual grid.
        /// </summary>
        public void DisplayAction(
            string action,
            Seat actorSeat, int actorRow, int actorCol,
            Seat viewerSeat)
        {
        }

        /// <summary>
        /// Notifica o vencedor.
        /// </summary>
        public void ShowWinner(Seat winner)
        {
            Debug.Log($"Vencedor: {winner}");
        }

        // -------------------------------------------------------------
        //  Compatibilidade com a API antiga (um único tabuleiro):
        //  Mantidas para não quebrar chamadas existentes no MatchClient antigo.
        // -------------------------------------------------------------

        /// <summary>
        /// Versão ANTIGA: destacava por índice único. Agora assume "meu tabuleiro".
        /// </summary>
        public void HighlightActor(int actorIdx)
        {
            ClearHighlights();
            if (actorIdx < 0 || actorIdx >= _leftUnits.Length)
                return;

            var unitUI = _leftUnits[actorIdx];
            ShowTurnIndicator(unitUI);
        }

        // -------------------------------------------------------------
        // Helpers
        // -------------------------------------------------------------
        private TurnIndicatorPanel ResolveTurnIndicator()
        {
            if (turnIndicator == null)
                turnIndicator = FindObjectOfType<TurnIndicatorPanel>(includeInactive: true);
            return turnIndicator;
        }
        private void ShowTurnIndicator(UnitUI unit)
        {
            if (unit == null)
                return;

            var indicator = ResolveTurnIndicator();
            if (indicator != null)
                indicator.Show(unit);
            else if (unit != null)
                unit.Highlight(true);
        }

        private void UpdateCell(RectTransform[] slots, UnitUI[] cache, int idx, UnitState u)
        {
            var indicator = ResolveTurnIndicator();

            // Remove UI se n�o h� unidade viva
            if (u == null || !u.Alive)
            {
                if (cache[idx] != null)
                {
                    indicator?.HideIfUnit(cache[idx]);
                    Destroy(cache[idx].gameObject);
                    cache[idx] = null;
                }
                return;
            }

            // Garante inst�ncia do UnitUI
            if (cache[idx] == null)
            {
                if (slots == null || idx >= slots.Length || slots[idx] == null)
                {
                    Debug.LogWarning($"GridView2D: Slot[{idx}] n�o est� atribu�do.");
                    return;
                }
                cache[idx] = Instantiate(UnitPrefab, slots[idx]);
            }

            // Atualiza dados no UnitUI (presume que seu UnitUI tem SetData(UnitState))
            cache[idx].SetData(u);
            indicator?.RefreshIfCurrent(cache[idx]);
        }

        private void ClearHighlights()
        {
            var indicator = ResolveTurnIndicator();
            indicator?.Hide();

            for (int i = 0; i < _leftUnits.Length; i++)
                if (_leftUnits[i] != null) _leftUnits[i].Highlight(false);

            for (int i = 0; i < _rightUnits.Length; i++)
                if (_rightUnits[i] != null) _rightUnits[i].Highlight(false);
        }
    }
}





















