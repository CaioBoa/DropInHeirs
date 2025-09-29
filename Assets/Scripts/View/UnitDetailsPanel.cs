using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Autobattler2D.Core;

namespace Autobattler2D.View
{
    public class UnitDetailsPanel : MonoBehaviour
    {
        [Header("General")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private UnitDataCatalog catalog;
        [SerializeField] private Image portraitImage;
        [SerializeField] private TextMeshProUGUI nameText;

        [Header("Bars")]
        [SerializeField] private Slider hpSlider;
        [SerializeField] private TextMeshProUGUI hpValueText;
        [SerializeField] private Slider energySlider;
        [SerializeField] private TextMeshProUGUI energyValueText;

        [Header("Status Display")]
        [SerializeField] private UnitStatusDisplay statusDisplay;

        [Header("Stats")]
        [SerializeField] private StatField[] statFields;

        [Header("Skills")]
        [SerializeField] private SkillIconView baseSkillView;
        [SerializeField] private SkillIconView supremeSkillView;
        [SerializeField] private SkillIconView passiveSkillView;

        private UnitUI _currentSource;
        private UnitState _currentUnit;

        [Serializable]
        private struct StatField
        {
            public StatType stat;
            public TextMeshProUGUI valueText;
            public string format;
        }

        void Awake()
        {
            SetVisible(false);
        }

        public void Show(UnitState unit, UnitUI source)
        {
            if (unit == null)
                return;

            _currentSource = source;
            _currentUnit = unit;
            SetVisible(true);
            RefreshContents(unit);
        }

        public void RefreshIfOwner(UnitUI source, UnitState unit)
        {
            if (source == null || source != _currentSource)
                return;

            if (unit == null)
            {
                Hide(source);
                return;
            }

            _currentUnit = unit;
            RefreshContents(unit);
        }

        public void Hide(UnitUI source)
        {
            if (source != null && source != _currentSource)
                return;

            _currentSource = null;
            _currentUnit = null;
            statusDisplay?.SetSource(null);
            statusDisplay?.Refresh();
            baseSkillView?.Clear();
            supremeSkillView?.Clear();
            passiveSkillView?.Clear();
            SetVisible(false);
        }

        private void RefreshContents(UnitState unit)
        {
            if (unit == null)
                return;

            var info = catalog ? catalog.GetSO(unit.UnitTypeKey) : null;
            if (portraitImage != null)
                portraitImage.sprite = info ? info.IconSprite : null;

            if (nameText != null)
                nameText.text = info ? info.DisplayName : unit.UnitTypeKey;

            UpdateBars(unit);
            UpdateStats(unit);
            UpdateSkills(info);

            if (statusDisplay != null)
            {
                statusDisplay.SetSource(unit);
                statusDisplay.Refresh();
            }
        }

        private void UpdateBars(UnitState unit)
        {
            float hpCur = unit.Stats.GetCurrent(StatType.HP);
            float hpMax = Mathf.Max(1f, unit.Stats.GetMax(StatType.HP));
            float enCur = unit.Stats.GetCurrent(StatType.Energy);
            float enMax = Mathf.Max(1f, unit.Stats.GetMax(StatType.Energy));

            if (hpSlider != null)
                hpSlider.value = Mathf.Clamp01(hpCur / hpMax);
            if (energySlider != null)
                energySlider.value = Mathf.Clamp01(enCur / enMax);

            if (hpValueText != null)
                hpValueText.text = $"{Mathf.FloorToInt(hpCur)}/{Mathf.FloorToInt(hpMax)}";
            if (energyValueText != null)
                energyValueText.text = $"{Mathf.FloorToInt(enCur)}/{Mathf.FloorToInt(enMax)}";
        }

        private void UpdateStats(UnitState unit)
        {
            if (statFields == null)
                return;

            foreach (var field in statFields)
            {
                if (field.valueText == null)
                    continue;

                float value = unit.Stats.GetCurrent(field.stat);
                string format = string.IsNullOrEmpty(field.format) ? "0" : field.format;
                field.valueText.text = value.ToString(format);
            }
        }

        private void UpdateSkills(UnitInformation info)
        {
            baseSkillView?.SetSkill(info ? info.BaseSkill : null);
            supremeSkillView?.SetSkill(info ? info.SupremeSkill : null);
            passiveSkillView?.SetSkill(info ? info.PassiveSkill : null);
        }

        private void SetVisible(bool visible)
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = visible ? 1f : 0f;
                canvasGroup.blocksRaycasts = visible;
                canvasGroup.interactable = visible;
            }
            else
            {
                gameObject.SetActive(visible);
            }
        }
    }
}



