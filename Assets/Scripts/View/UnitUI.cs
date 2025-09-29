using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Autobattler2D.Core;
using TMPro;

namespace Autobattler2D.View
{
    public class UnitUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("Texts")]
        [SerializeField] private TextMeshProUGUI hpText;
        [SerializeField] private TextMeshProUGUI energyText;

        [Header("Background / FX")]
        [SerializeField] private Image characterIcon;
        [SerializeField] private AspectRatioFitter characterIconAspect;

        [Header("Bars (assign in prefab)")]
        [SerializeField] private Slider hpBar;
        [SerializeField] private Slider energyBar;

        [Header("Status Display")]
        [SerializeField] private UnitStatusDisplay statusDisplay;

        [Header("Details Panel")]
        [SerializeField] private UnitDetailsPanel detailsPanel;

        [Tooltip("Interpolacao suave das barras (0 = instantaneo)")]
        [Range(0f, 30f)] [SerializeField] private float barLerpSpeed = 12f;

        [Header("References")]
        [SerializeField] private UnitDataCatalog catalog;

        private UnitState _boundUnit;
        private bool _isHovered;
        private Color _bgOriginalColor = Color.white;

        private float _hpShown;
        private float _enShown;

        public UnitState BoundUnit => _boundUnit;
        public Sprite CurrentIconSprite => characterIcon != null ? characterIcon.sprite : null;

        void Awake()
        {
            if (characterIcon != null)
            {
                _bgOriginalColor = characterIcon.color;
                characterIcon.preserveAspect = true;
            }

            // Ensure this root can receive pointer events
            var graphic = GetComponent<Graphic>();
            if (graphic == null)
            {
                var img = gameObject.AddComponent<Image>();
                img.color = new Color(0f, 0f, 0f, 0f);
                img.raycastTarget = true;
            }
            else
            {
                graphic.raycastTarget = true;
            }

            // Ensure details panel is a scene instance (supports prefab reference)
            EnsureDetailsPanelInstance();

            SetupSlider(hpBar);
            SetupSlider(energyBar);
        }

        static void SetupSlider(Slider s)
        {
            if (s == null) return;
            s.wholeNumbers = false;
            s.minValue = 0f;
            s.maxValue = 1f;
            s.value = 1f;
        }

        public void SetData(UnitState unit)
        {
            if (unit == null)
            {
                _boundUnit = null;
                statusDisplay?.SetSource(null);
                statusDisplay?.Refresh();
                if (_isHovered)
                {
                    _isHovered = false;
                    detailsPanel?.Hide(this);
                }

                if (characterIcon != null)
                {
                    characterIcon.sprite = null;
                    ApplyCharacterIconAspect(null);
                }
                return;
            }

            _boundUnit = unit;

            statusDisplay?.SetSource(unit);
            statusDisplay?.Refresh();

            if (_isHovered && detailsPanel != null)
                detailsPanel.RefreshIfOwner(this, unit);

            var info = catalog ? catalog.GetSO(unit.UnitTypeKey) : null;
            if (characterIcon != null)
            {
                characterIcon.sprite = info ? info.IconSprite : null;
                ApplyCharacterIconAspect(characterIcon.sprite);
            }

            UpdateTextsAndBars(unit, true);
        }

        public void Refresh(UnitState unit)
        {
            if (unit == null)
            {
                if (_isHovered)
                {
                    _isHovered = false;
                    detailsPanel?.Hide(this);
                }
                return;
            }

            _boundUnit = unit;

            statusDisplay?.Refresh(unit);

            if (_isHovered && detailsPanel != null)
                detailsPanel.RefreshIfOwner(this, unit);

            UpdateTextsAndBars(unit, false);
        }

        private void UpdateTextsAndBars(UnitState unit, bool instant)
        {
            float hpCur = unit.Stats.GetCurrent(StatType.HP);
            float hpMax = Mathf.Max(1f, unit.Stats.GetMax(StatType.HP));
            float enCur = unit.Stats.GetCurrent(StatType.Energy);
            float enMax = Mathf.Max(1f, unit.Stats.GetMax(StatType.Energy));

            if (hpText != null)
                hpText.text = $"HP: {Mathf.FloorToInt(hpCur)}/{Mathf.FloorToInt(hpMax)}";
            if (energyText != null)
                energyText.text = $"EN: {Mathf.FloorToInt(enCur)}/{Mathf.FloorToInt(enMax)}";

            float hpNorm = Mathf.Clamp01(hpCur / hpMax);
            float enNorm = Mathf.Clamp01(enCur / enMax);

            if (instant)
            {
                _hpShown = hpNorm;
                _enShown = enNorm;
                if (hpBar != null) hpBar.value = _hpShown;
                if (energyBar != null) energyBar.value = _enShown;
            }
            else
            {
                StopCoroutineSafe(nameof(CoLerpBars));
                StartCoroutine(CoLerpBars(hpNorm, enNorm));
            }
        }

        public void Highlight(bool active)
        {
            if (characterIcon != null)
                characterIcon.color = active ? Color.yellow : _bgOriginalColor;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            EnsureDetailsPanelInstance();
            if (_boundUnit == null) return;
            _isHovered = true;
            detailsPanel?.Show(_boundUnit, this);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!_isHovered) return;
            _isHovered = false;
            detailsPanel?.Hide(this);
        }

        private void StopCoroutineSafe(string name)
        {
            StopCoroutine(name);
        }

        private void ApplyCharacterIconAspect(Sprite sprite)
        {
            if (characterIcon == null)
                return;

            characterIcon.preserveAspect = true;

            if (characterIconAspect != null)
            {
                characterIconAspect.aspectMode = AspectRatioFitter.AspectMode.HeightControlsWidth;
                if (sprite != null && sprite.rect.height > 0f)
                    characterIconAspect.aspectRatio = sprite.rect.width / sprite.rect.height;
            }
            else if (sprite != null && sprite.rect.height > 0f)
            {
                var rect = characterIcon.rectTransform;
                float height = rect.rect.height;
                if (height <= 0f)
                    height = rect.sizeDelta.y;
                if (height <= 0f)
                    height = sprite.rect.height;

                float ratio = sprite.rect.width / sprite.rect.height;
                if (height > 0f)
                    rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, height * ratio);
            }
        }

        private IEnumerator CoLerpBars(float hpTarget, float enTarget)
        {
            if (barLerpSpeed <= 0f)
            {
                if (hpBar != null) hpBar.value = hpTarget;
                if (energyBar != null) energyBar.value = enTarget;
                _hpShown = hpTarget;
                _enShown = enTarget;
                yield break;
            }

            const float eps = 0.001f;
            while (true)
            {
                bool done = true;
                _hpShown = Mathf.MoveTowards(_hpShown, hpTarget, barLerpSpeed * Time.deltaTime);
                _enShown = Mathf.MoveTowards(_enShown, enTarget, barLerpSpeed * Time.deltaTime);
                if (hpBar != null) hpBar.value = _hpShown;
                if (energyBar != null) energyBar.value = _enShown;
                if (Mathf.Abs(_hpShown - hpTarget) > eps) done = false;
                if (Mathf.Abs(_enShown - enTarget) > eps) done = false;
                if (done) yield break;
                yield return null;
            }
        }

        private void EnsureDetailsPanelInstance()
        {
            // If not set, try find existing scene instance
            if (detailsPanel == null)
            {
                var found = Object.FindObjectOfType<UnitDetailsPanel>();
                if (found != null)
                {
                    detailsPanel = found;
                }
                return;
            }

            // If set to a prefab (not part of any scene), instantiate it under a Canvas
            var scene = detailsPanel.gameObject.scene;
            if (!scene.IsValid())
            {
                var existing = Object.FindObjectOfType<UnitDetailsPanel>();
                if (existing != null)
                {
                    detailsPanel = existing;
                    return;
                }

                var parentCanvas = GetComponentInParent<Canvas>();
                if (parentCanvas == null)
                    parentCanvas = Object.FindObjectOfType<Canvas>();
                if (parentCanvas != null)
                {
                    detailsPanel = Instantiate(detailsPanel, parentCanvas.transform);
                }
            }
        }
    }
}





