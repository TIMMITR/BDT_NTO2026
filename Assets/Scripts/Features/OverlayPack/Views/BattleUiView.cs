using Features.SpellPack.View;
using Scellecs.Morpeh;
using UnityEngine;

namespace Features.OverlayPack.Views
{
    public class BattleUiView : MonoBehaviour
    {
        [SerializeField] private GameObject canvasUI;
        [SerializeField] private PickUnitsPanelView unitsPanel;
        [SerializeField] private SpellPanelView spellPanel;
        [SerializeField] private UnitHoverPanelView unitHoverPanel;

        public PickUnitsPanelView UnitsPanel => unitsPanel;
        public SpellPanelView SpellPanel => spellPanel;
        public UnitHoverPanelView UnitHoverPanel => unitHoverPanel;

        public void SetActive(bool active)
        {
            canvasUI.SetActive(active);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (canvasUI == null)
                Debug.LogWarning($"{name}: не задан canvasUI", this);

            if (unitsPanel == null)
                Debug.LogWarning($"{name}: не задан unitsPanel", this);

            if (spellPanel == null)
                Debug.LogWarning($"{name}: не задан spellPanel", this);

            if (unitHoverPanel == null)
                Debug.LogWarning($"{name}: не задан unitHoverPanel", this);
        }
#endif
    }

    public struct BattleUiRequest : IRequestData
    {
        public bool active;
    }
}