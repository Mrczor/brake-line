using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Tek satırlık yazıda harflerin arasını açar
[RequireComponent(typeof(Text))]
public class LetterSpacing : BaseMeshEffect
{
    public float spacing = 10f;

    private readonly List<UIVertex> verts = new List<UIVertex>();

    public override void ModifyMesh(VertexHelper helper)
    {
        if (!IsActive()) return;
        verts.Clear();
        helper.GetUIVertexStream(verts);
        int letters = verts.Count / 6;
        for (int i = 0; i < verts.Count; i++)
        {
            UIVertex v = verts[i];
            v.position.x += (i / 6 - (letters - 1) / 2f) * spacing; // Ortadan iki yana aç
            verts[i] = v;
        }
        helper.Clear();
        helper.AddUIVertexTriangleStream(verts);
    }
}
