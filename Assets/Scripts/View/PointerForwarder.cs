using UnityEngine;
using UnityEngine.EventSystems;

namespace Autobattler2D.View
{
    /// <summary>
    /// Forwards pointer enter/exit events from a child raycast target
    /// to a UnitUI component found in parents. Attach this to the UI
    /// element that actually receives the raycast (e.g., the visible
    /// background Image of the unit display) when UnitUI is placed on
    /// a different GameObject.
    /// </summary>
    public class PointerForwarder : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private UnitUI target; // optional explicit target

        private UnitUI Resolve()
        {
            if (target != null) return target;
            return GetComponentInParent<UnitUI>();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            var ui = Resolve();
            if (ui != null)
                ui.OnPointerEnter(eventData);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            var ui = Resolve();
            if (ui != null)
                ui.OnPointerExit(eventData);
        }
    }
}

