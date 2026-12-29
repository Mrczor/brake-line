using System.Collections.Generic;
using UnityEngine;

// Arabanın lambalarını ve yola vuran ışıklarını oluşturur.
// Parlaklık gece kendiliğinden artar (DayNight), fren lambasını CarFeel yakar.
public class CarLights : MonoBehaviour
{
    public Material tailMaterial;
    public Material headMaterial;
    public Material tailGlowMaterial;
    public Material headGlowMaterial;
    public MeshRenderer[] ownTailLamps; // Modelin kendi stopları (varsa kutu lamba eklenmez)
    public Mesh cubeMesh;
    public Mesh quadMesh;

    public float lampHeight = 0.63f;
    public bool headGlow = true;

    private static readonly int BrakeId = Shader.PropertyToID("_Brake");
    private MeshRenderer[] brakeRenderers;
    private MeshRenderer tailGlowRenderer;
    private MeshRenderer headGlowRenderer;
    private MaterialPropertyBlock block;
    private float shownBrake = -1f;

    void Awake()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        float side = box.size.x * 0.36f;
        float back = box.center.z - box.size.z / 2f;
        float front = box.center.z + box.size.z / 2f;
        Vector3 lamp = new Vector3(0.3f, 0.14f, 0.06f);
        float x = box.center.x;

        List<MeshRenderer> brakes = new List<MeshRenderer>();
        if (ownTailLamps != null) brakes.AddRange(ownTailLamps);
        if (tailMaterial != null)
        {
            // Lambası olmayan basit modeller (kutu kamyon) için
            brakes.Add(Add("TailLeft", cubeMesh, tailMaterial, new Vector3(x - side, lampHeight, back), lamp));
            brakes.Add(Add("TailRight", cubeMesh, tailMaterial, new Vector3(x + side, lampHeight, back), lamp));
            Add("HeadLeft", cubeMesh, headMaterial, new Vector3(x - side, lampHeight, front), lamp);
            Add("HeadRight", cubeMesh, headMaterial, new Vector3(x + side, lampHeight, front), lamp);
        }
        MeshRenderer tailGlow = Add("TailGlow", quadMesh, tailGlowMaterial, new Vector3(x, 0.04f, back - 1.4f), new Vector3(4.6f, 5.5f, 1f));
        tailGlowRenderer = tailGlow;
        if (headGlow) headGlowRenderer = Add("HeadGlow", quadMesh, headGlowMaterial, new Vector3(x, 0.04f, front + 4f), new Vector3(4.5f, 10f, 1f));

        brakes.Add(tailGlow);
        brakeRenderers = brakes.ToArray();
        block = new MaterialPropertyBlock();
    }

    MeshRenderer Add(string partName, Mesh mesh, Material material, Vector3 position, Vector3 scale)
    {
        GameObject part = new GameObject(partName);
        part.transform.SetParent(transform, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        if (mesh == quadMesh) part.transform.localRotation = Quaternion.Euler(90f, 0f, 0f); // Yere yatır
        part.AddComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer r = part.AddComponent<MeshRenderer>();
        r.sharedMaterial = material;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return r;
    }

    // Savrulan arabanın yere vuran ışığı havada kalmasın
    public void HideGroundGlow()
    {
        tailGlowRenderer.enabled = false;
        if (headGlowRenderer != null) headGlowRenderer.enabled = false;
    }

    public void SetBrake(float amount)
    {
        if (Mathf.Approximately(amount, shownBrake)) return;
        shownBrake = amount;
        block.SetFloat(BrakeId, amount);
        foreach (MeshRenderer r in brakeRenderers) r.SetPropertyBlock(block);
    }
}
