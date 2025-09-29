using System.Collections.Generic;
using UnityEngine;
using Autobattler2D.Core;

namespace Autobattler2D.View
{
    /// <summary>
    /// Displays status icons in horizontal rows with a fixed column count.
    /// </summary>
    public sealed class UnitStatusDisplay : MonoBehaviour
    {
        [SerializeField] private RectTransform iconRoot;
        [SerializeField] private StatusIconView iconPrefab;

        [Header("Grid")]
        [Min(1)]
        [SerializeField] private int maxColumns = 6;
        [SerializeField] private float iconWidth = 30f;
        [SerializeField] private float iconHeight = 30f;
        [SerializeField] private float horizontalSpacing = 4f;
        [SerializeField] private float verticalSpacing = 4f;
        [Tooltip("If true, rows stack upward (next row is placed above the previous).")]
        [SerializeField] private bool growUpward = false;

        private readonly List<StatusIconView> _pool = new();
        private readonly List<StatusIconView> _visibleIcons = new();

        private UnitState _boundUnit;
        private bool _layoutDirty;

        private RectTransform IconRoot => iconRoot != null ? iconRoot : (RectTransform)transform;

        private void Awake()
        {
            _layoutDirty = true;
        }

        private void OnEnable()
        {
            _layoutDirty = true;
        }

        private void LateUpdate()
        {
            if (_layoutDirty)
            {
                LayoutIcons();
                _layoutDirty = false;
            }
        }

        public void SetSource(UnitState unit)
        {
            _boundUnit = unit;
            Refresh();
        }

        public void Refresh(UnitState unit)
        {
            _boundUnit = unit;
            Refresh();
        }

        public void Refresh()
        {
            if (_boundUnit == null)
            {
                HideAll();
                return;
            }

            SyncIcons(_boundUnit.Status?.Active);
        }

        private void HideAll()
        {
            for (int i = 0; i < _pool.Count; i++)
                _pool[i].gameObject.SetActive(false);

            _visibleIcons.Clear();
            _layoutDirty = true;
        }

        private void SyncIcons(IReadOnlyList<StatusInstance> statuses)
        {
            if (iconPrefab == null)
            {
                Debug.LogWarning($"{name}: UnitStatusDisplay has no iconPrefab assigned.");
                HideAll();
                return;
            }

            int required = statuses?.Count ?? 0;
            EnsurePoolSize(required);

            _visibleIcons.Clear();
            if (statuses != null)
            {
                for (int i = 0; i < statuses.Count; i++)
                {
                    var inst = statuses[i];
                    if (inst == null || inst.Def == null)
                        continue;

                    var view = _pool[_visibleIcons.Count];
                    view.SetData(inst);
                    _visibleIcons.Add(view);
                }
            }

            for (int i = 0; i < _pool.Count; i++)
                _pool[i].gameObject.SetActive(i < _visibleIcons.Count);

            _layoutDirty = true;
        }

        private void LayoutIcons()
        {
            int count = _visibleIcons.Count;
            if (count == 0)
                return;

            float width = iconWidth > 0f ? iconWidth : 30f;
            float height = iconHeight > 0f ? iconHeight : 30f;
            float stepX = width + Mathf.Max(0f, horizontalSpacing);
            float stepY = height + Mathf.Max(0f, verticalSpacing);

            int columns = Mathf.Clamp(maxColumns, 1, Mathf.Max(1, count));

            for (int i = 0; i < count; i++)
            {
                int col = i % columns;
                int row = i / columns;

                float posX = col * stepX;
                float posY = row * stepY;
                if (!growUpward)
                    posY = -posY;

                var view = _visibleIcons[i];
                var rect = view.RectTransform;

                rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
                rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);

                if (growUpward)
                {
                    rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 0f);
                }
                else
                {
                    rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
                }

                rect.anchoredPosition = new Vector2(posX, posY);
            }
        }

        private void EnsurePoolSize(int required)
        {
            if (iconPrefab == null)
                return;

            var root = IconRoot;
            while (_pool.Count < required)
            {
                var view = Instantiate(iconPrefab, root);
                view.gameObject.SetActive(false);
                _pool.Add(view);
            }
        }

        private void OnRectTransformDimensionsChange()
        {
            _layoutDirty = true;
        }
    }
}
