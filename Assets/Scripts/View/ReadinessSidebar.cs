using System.Collections;
using System.Collections.Generic;
using Autobattler2D.Core;
using Autobattler2D.Logic;
using UnityEngine;
using UnityEngine.UI;

namespace Autobattler2D.View
{
    /// <summary>
    /// Displays unit readiness along a vertical bar. Ready units appear higher.
    /// </summary>
    public class ReadinessSidebar : MonoBehaviour
    {
        [Header("Hierarchy")]
        [SerializeField] private RectTransform barArea;
        [SerializeField] private ReadinessMarkerView markerPrefab;

        [Header("Optional Data")]
        [SerializeField] private UnitDataCatalog unitCatalog;

        [Header("Layout")]
        [Tooltip("Readiness value that maps to the top of the bar. Values above are clamped.")]
        [SerializeField] private float maxReadiness = 100f;
        [Tooltip("Horizontal offset between the center of the bar and each team's markers.")]
        [SerializeField] private float laneOffset = 24f;
        [SerializeField] private float minHeightFallback = 300f;

        [Header("Appearance")]
        [SerializeField] private Color leftTeamColor = new Color(0.4f, 0.8f, 1f, 0.8f);
        [SerializeField] private Color rightTeamColor = new Color(1f, 0.5f, 0.5f, 0.8f);
        [SerializeField] private Color highlightColor = Color.yellow;

        [Header("Animation")]
        [SerializeField] private AnimationCurve readinessEase = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private readonly List<ReadinessMarkerView> _pool = new();
        private readonly List<ReadinessMarkerView> _active = new();
        private readonly Dictionary<string, ReadinessMarkerView> _markersById = new();
        private readonly List<AnimationItem> _animationItems = new();
        private Coroutine _animationCoroutine;
        private string _highlightedUnitId;

        private RectTransform BarArea => barArea != null ? barArea : (RectTransform)transform;

        private void Awake()
        {
            if (barArea == null)
                barArea = (RectTransform)transform;
        }

        public void UpdateFromState(BoardState state)
        {
            _active.Clear();
            _markersById.Clear();

            if (_animationCoroutine != null)
            {
                StopCoroutine(_animationCoroutine);
                _animationCoroutine = null;
            }
            _animationItems.Clear();

            int required = CountUnits(state?.LeftBoard) + CountUnits(state?.RightBoard);
            EnsurePool(required);

            int index = 0;
            index = PopulateLane(state?.LeftBoard, Seat.Left, index);
            index = PopulateLane(state?.RightBoard, Seat.Right, index);

            for (int i = index; i < _pool.Count; i++)
                _pool[i].gameObject.SetActive(false);

            if (!string.IsNullOrEmpty(_highlightedUnitId))
                HighlightById(_highlightedUnitId);
            else
                ClearHighlight();
        }

        public void HighlightUnit(UnitState unit)
        {
            HighlightById(unit?.Id);
        }

        public void HighlightById(string unitId)
        {
            _highlightedUnitId = unitId;

            foreach (var marker in _active)
                marker.SetHighlight(false);

            if (string.IsNullOrEmpty(unitId))
                return;

            if (_markersById.TryGetValue(unitId, out var markerView))
                markerView.SetHighlight(true);
        }

        public void PlayAdvance(IReadOnlyList<ReadinessAdvance> advances, float duration)
        {
            if (advances == null || advances.Count == 0)
                return;

            if (!isActiveAndEnabled)
            {
                ApplyAdvancesInstant(advances);
                return;
            }

            if (_animationCoroutine != null)
            {
                StopCoroutine(_animationCoroutine);
                _animationCoroutine = null;
            }

            _animationCoroutine = StartCoroutine(CoAnimate(advances, duration));
        }

        public void ClearHighlight()
        {
            _highlightedUnitId = null;
            foreach (var marker in _active)
                marker.SetHighlight(false);
        }

        private void ApplyAdvancesInstant(IReadOnlyList<ReadinessAdvance> advances)
        {
            if (advances == null)
                return;

            float height = ResolveBarHeight();
            foreach (var advance in advances)
            {
                if (string.IsNullOrEmpty(advance.UnitId))
                    continue;

                if (!_markersById.TryGetValue(advance.UnitId, out var marker))
                    continue;

                var rect = marker.RectTransform;
                float x = GetLaneX(advance.Seat);
                float y = ComputeY(advance.End, height);
                rect.anchoredPosition = new Vector2(x, y);
            }
        }

        private IEnumerator CoAnimate(IReadOnlyList<ReadinessAdvance> advances, float duration)
        {
            _animationItems.Clear();
            float height = ResolveBarHeight();

            foreach (var advance in advances)
            {
                if (string.IsNullOrEmpty(advance.UnitId))
                    continue;

                if (!_markersById.TryGetValue(advance.UnitId, out var marker))
                    continue;

                var rect = marker.RectTransform;
                float x = GetLaneX(advance.Seat);
                float startY = ComputeY(advance.Start, height);
                rect.anchoredPosition = new Vector2(x, startY);

                _animationItems.Add(new AnimationItem
                {
                    Rect = rect,
                    Seat = advance.Seat,
                    StartReadiness = advance.Start,
                    EndReadiness = advance.End,
                    LaneX = x
                });
            }

            if (_animationItems.Count == 0)
            {
                _animationCoroutine = null;
                yield break;
            }

            if (duration <= Mathf.Epsilon)
            {
                ApplyAdvancesInstant(advances);
                _animationItems.Clear();
                _animationCoroutine = null;
                yield break;
            }

            float elapsed = 0f;
            while (elapsed < duration)
            {
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = readinessEase != null ? readinessEase.Evaluate(t) : t;
                height = ResolveBarHeight();

                for (int i = 0; i < _animationItems.Count; i++)
                {
                    var item = _animationItems[i];
                    float readiness = Mathf.Lerp(item.StartReadiness, item.EndReadiness, eased);
                    float y = ComputeY(readiness, height);
                    item.Rect.anchoredPosition = new Vector2(item.LaneX, y);
                }

                elapsed += Time.deltaTime;
                yield return null;
            }

            ApplyAdvancesInstant(advances);
            _animationItems.Clear();
            _animationCoroutine = null;
        }

        private float ResolveBarHeight()
        {
            float height = BarArea.rect.height;
            if (height <= 0f)
                height = minHeightFallback;
            return height;
        }

        private float ComputeY(float readiness, float height)
        {
            float max = Mathf.Max(1f, maxReadiness);
            float normalized = Mathf.Clamp01(readiness / max);
            return normalized * height;
        }

        private float GetLaneX(Seat seat) => seat == Seat.Left ? -laneOffset : laneOffset;

        private int CountUnits(UnitState[] board)
        {
            if (board == null)
                return 0;

            int count = 0;
            for (int i = 0; i < board.Length; i++)
            {
                var unit = board[i];
                if (unit != null && unit.Alive)
                    count++;
            }
            return count;
        }

        private int PopulateLane(UnitState[] board, Seat seat, int startIndex)
        {
            if (board == null)
                return startIndex;

            Color baseColor = seat == Seat.Left ? leftTeamColor : rightTeamColor;

            for (int i = 0; i < board.Length; i++)
            {
                var unit = board[i];
                if (unit == null || !unit.Alive)
                    continue;

                var marker = _pool[startIndex++];
                marker.gameObject.SetActive(true);
                _active.Add(marker);

                Sprite icon = null;
                if (unitCatalog != null)
                {
                    var data = unitCatalog.GetSO(unit.UnitTypeKey);
                    if (data != null)
                        icon = data.IconSprite;
                }

                marker.Configure(unit, icon, baseColor, highlightColor);
                PositionMarker(marker.RectTransform, unit, seat);

                if (!string.IsNullOrEmpty(unit.Id))
                    _markersById[unit.Id] = marker;
            }

            return startIndex;
        }

        private void PositionMarker(RectTransform marker, UnitState unit, Seat seat)
        {
            if (marker == null || unit == null)
                return;

            marker.SetParent(BarArea, false);
            marker.anchorMin = new Vector2(0.5f, 0f);
            marker.anchorMax = new Vector2(0.5f, 0f);
            marker.pivot = new Vector2(0.5f, 0.5f);

            float readiness = unit.Stats?.GetCurrent(StatType.Readiness) ?? 0f;
            float height = ResolveBarHeight();
            float y = ComputeY(readiness, height);
            float x = GetLaneX(seat);
            marker.anchoredPosition = new Vector2(x, y);
        }

        private struct AnimationItem
        {
            public RectTransform Rect;
            public Seat Seat;
            public float StartReadiness;
            public float EndReadiness;
            public float LaneX;
        }

        private void EnsurePool(int required)
        {
            if (markerPrefab == null)
                return;

            while (_pool.Count < required)
            {
                var instance = Instantiate(markerPrefab, BarArea);
                instance.ResetMarker();
                instance.gameObject.SetActive(false);
                _pool.Add(instance);
            }
        }
    }
}
