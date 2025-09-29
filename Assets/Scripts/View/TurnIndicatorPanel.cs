using UnityEngine;
using UnityEngine.UI;

namespace Autobattler2D.View
{
    /// <summary>
    /// Displays the portrait of the unit whose turn is active.
    /// </summary>
    public class TurnIndicatorPanel : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Image portraitImage;

        private UnitUI _currentUnit;

        public UnitUI CurrentUnit => _currentUnit;

        private void Awake()
        {
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();

            if (root == gameObject)
            {
                Debug.LogWarning($"{name}: TurnIndicatorPanel Root is pointing to this GameObject. Leave Root empty or assign a child container instead to avoid disabling the indicator GameObject.", this);
                root = null;
            }

            Hide();
        }

        public void Show(UnitUI unitUI)
        {
            if (unitUI == null)
            {
                Hide();
                return;
            }

            _currentUnit = unitUI;
            UpdateVisual();
        }

        public void Hide()
        {
            _currentUnit = null;

            if (portraitImage != null)
            {
                portraitImage.sprite = null;
                portraitImage.enabled = false;
            }

            SetVisible(false);
        }

        public void HideIfUnit(UnitUI unitUI)
        {
            if (_currentUnit == unitUI)
                Hide();
        }

        public void RefreshIfCurrent(UnitUI unitUI)
        {
            if (_currentUnit == unitUI && _currentUnit != null)
                UpdateVisual();
        }

        private void UpdateVisual()
        {
            if (_currentUnit == null)
            {
                SetVisible(false);
                return;
            }

            var sprite = _currentUnit.CurrentIconSprite;
            if (portraitImage != null)
            {
                portraitImage.sprite = sprite;
                portraitImage.enabled = sprite != null;
            }

            bool shouldShow = sprite != null;
            SetVisible(shouldShow);
        }

        private void SetVisible(bool visible)
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = visible ? 1f : 0f;
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = false;
            }

            if (root != null && root != gameObject)
            {
                root.SetActive(visible);
            }
            else if (canvasGroup == null && portraitImage != null)
            {
                portraitImage.enabled = visible && portraitImage.sprite != null;
            }
        }
    }
}
