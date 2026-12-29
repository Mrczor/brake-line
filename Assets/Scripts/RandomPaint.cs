using UnityEngine;

// Aynı modelden farklı renkte arabalar
public class RandomPaint : MonoBehaviour
{
    public MeshRenderer paint;

    private static readonly int HueId = Shader.PropertyToID("_Hue");

    void Start()
    {
        MaterialPropertyBlock block = new MaterialPropertyBlock();
        block.SetFloat(HueId, Random.value);
        paint.SetPropertyBlock(block);
    }
}
