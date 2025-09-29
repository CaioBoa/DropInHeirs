using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Autobattler2D.Core;

namespace Autobattler2D.View
{
    public class StatusIconView : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI stackLabel;
        [SerializeField] private TextMeshProUGUI durationLabel;
        [SerializeField] private string infiniteDurationSymbol = "INF";

        public RectTransform RectTransform => (RectTransform)transform;

        public void SetData(StatusInstance instance)
        {
            if (iconImage != null)
                iconImage.sprite = instance != null && instance.Def != null ? instance.Def.IconSprite : null;

            if (stackLabel != null)
                stackLabel.text = instance != null && instance.Stacks > 1 ? instance.Stacks.ToString() : string.Empty;

            if (durationLabel != null)
            {
                if (instance == null || instance.HasInfiniteDuration)
                    durationLabel.text = string.IsNullOrWhiteSpace(infiniteDurationSymbol) ? string.Empty : infiniteDurationSymbol;
                else
                    durationLabel.text = Mathf.Max(0, instance.RemainingTurns).ToString();
            }
        }
    }
}


