using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Template.Core.UI
{
    /// <summary>Tints a UI graphic with a top-to-bottom gradient through vertex colors. No texture, so recoloring is an Inspector change.</summary>
    [RequireComponent(typeof(Graphic))]
    public sealed class UIVerticalGradient : BaseMeshEffect
    {
        [SerializeField] private Color top = Color.white;
        [SerializeField] private Color bottom = Color.white;

        private static readonly List<UIVertex> Vertices = new List<UIVertex>(64);

        public void SetColors(Color topColor, Color bottomColor)
        {
            top = topColor;
            bottom = bottomColor;
            if (graphic != null) graphic.SetVerticesDirty();
        }

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || vh.currentVertCount == 0) return;

            var rect = graphic.rectTransform.rect;
            if (rect.height <= 0f) return;

            Vertices.Clear();
            vh.GetUIVertexStream(Vertices);
            for (var i = 0; i < Vertices.Count; i++)
            {
                var vertex = Vertices[i];
                var t = Mathf.InverseLerp(rect.yMin, rect.yMax, vertex.position.y);
                vertex.color *= Color.Lerp(bottom, top, t);
                Vertices[i] = vertex;
            }
            vh.Clear();
            vh.AddUIVertexTriangleStream(Vertices);
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            if (graphic != null) graphic.SetVerticesDirty();
        }
#endif
    }
}
