using Autobattler2D.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Autobattler2D.View
{
    /// <summary>
    /// Small visual marker placed on the readiness sidebar to represent a unit.
    /// </summary>
    public class ReadinessMarkerView : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Image borderImage;

        private Color _baseColor = Color.white;
        private Color _highlightColor = Color.yellow;

        public RectTransform RectTransform => (RectTransform)transform;
        public string UnitId { get; private set; }
        public Seat Seat { get; private set; }

        public void Configure(UnitState unit, Sprite icon, Color baseColor, Color highlightColor)
        {
            UnitId = unit?.Id;
            Seat = unit?.Owner ?? Seat.Left;

            _baseColor = baseColor;
            _highlightColor = highlightColor;

            if (iconImage != null)
            {
                iconImage.sprite = icon;
                iconImage.enabled = icon != null;
                iconImage.color = Color.white;
            }

            if (backgroundImage != null)
                backgroundImage.color = baseColor;

            if (borderImage != null)
            {
                borderImage.color = highlightColor;
                borderImage.enabled = false;
            }

            SetHighlight(false);
        }

        public void SetHighlight(bool active)
        {
            if (backgroundImage != null)
                backgroundImage.color = active ? _highlightColor : _baseColor;

            if (borderImage != null)
                borderImage.enabled = active;

            if (iconImage != null)
                iconImage.color = active ? Color.white : Color.white;
        }

        public void ResetMarker()
        {
            UnitId = null;
            Seat = Seat.Left;

            if (iconImage != null)
            {
                iconImage.sprite = null;
                iconImage.enabled = false;
                iconImage.color = Color.white;
            }

            if (backgroundImage != null)
                backgroundImage.color = _baseColor;

            if (borderImage != null)
                borderImage.enabled = false;
        }
    }
}

