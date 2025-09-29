using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Autobattler2D.Core;

namespace Autobattler2D.View
{
    public class SkillIconView : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI nameLabel;
        [SerializeField] private GameObject emptyPlaceholder;

        public void SetSkill(Skill skill)
        {
            if (iconImage != null)
            {
                iconImage.sprite = skill ? skill.Icon : null;
                iconImage.enabled = skill != null;
            }

            if (nameLabel != null)
                nameLabel.text = skill ? skill.DisplayName : string.Empty;

            if (emptyPlaceholder != null)
                emptyPlaceholder.SetActive(skill == null);

            gameObject.SetActive(true);
        }

        public void Clear()
        {
            SetSkill(null);
        }
    }
}
