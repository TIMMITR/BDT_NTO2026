using System.Collections.Generic;
using UnityEngine;

namespace Features.MeshPack.Views
{
    public class UnitMaterialsView : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        [SerializeField] private List<Renderer> renderers;

        private Color[] _originalColors;
        private int[] _colorPropertyIds;

        private void Awake()
        {
            _originalColors = new Color[renderers.Count];
            _colorPropertyIds = new int[renderers.Count];

            for (var i = 0; i < renderers.Count; i++)
            {
                var material = renderers[i].material;
                _colorPropertyIds[i] = material.HasProperty(BaseColorId) ? BaseColorId : ColorId;
                _originalColors[i] = material.GetColor(_colorPropertyIds[i]);
            }
        }

        public void SetColor(Color color)
        {
            for (var i = 0; i < renderers.Count; i++)
                renderers[i].material.SetColor(_colorPropertyIds[i], color);
        }

        public void SetColorLerp(Color flashColor, float t)
        {
            for (var i = 0; i < renderers.Count; i++)
            {
                renderers[i].material.SetColor(
                    _colorPropertyIds[i],
                    Color.Lerp(flashColor, _originalColors[i], t));
            }
        }
    }
}
