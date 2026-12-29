using UnityEngine;

// Yol kenarında akan sokak lambaları ve çim. Gece lambalar yola ışık vurur.
public class StreetLamps : MonoBehaviour
{
    public PlayerController player;
    public SideRoads sideRoads;
    public TrainCrossing trainCrossing;
    public Material poleMaterial;
    public Material lampMaterial;
    public Material glowMaterial;
    public Mesh cubeMesh;
    public Mesh quadMesh;

    public int count = 10;
    public float spacing = 45f;
    public float sideDistance = 6.2f;
    public float roadY = 0.25f;
    public float behind = 90f;         // Arkada kaç birim devam etsin (menü kamerası geriye bakıyor)

    private static readonly int DistanceId = Shader.PropertyToID("_WLDistance");
    private Transform[] lamps;
    private float distance;

    void Start()
    {
        lamps = new Transform[count];
        for (int i = 0; i < count; i++)
        {
            float side = i % 2 == 0 ? -1f : 1f;
            Transform lamp = new GameObject("StreetLamp").transform;
            lamp.SetParent(transform, false);
            lamp.position = new Vector3(side * sideDistance, roadY, i * spacing - behind);
            Part(lamp, cubeMesh, poleMaterial, new Vector3(0f, 3.5f, 0f), new Vector3(0.16f, 7f, 0.16f));
            Part(lamp, cubeMesh, poleMaterial, new Vector3(-side * 0.9f, 7f, 0f), new Vector3(1.9f, 0.12f, 0.14f));
            Part(lamp, cubeMesh, lampMaterial, new Vector3(-side * 1.6f, 6.9f, 0f), new Vector3(0.7f, 0.1f, 0.3f));
            Part(lamp, quadMesh, glowMaterial, new Vector3(-side * 2.4f, 0.05f, 0f), new Vector3(7f, 13f, 1f));
            lamps[i] = lamp;
        }
    }

    void Part(Transform parent, Mesh mesh, Material material, Vector3 position, Vector3 scale)
    {
        GameObject part = new GameObject("Part");
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        if (mesh == quadMesh) part.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        part.AddComponent<MeshFilter>().sharedMesh = mesh;
        part.AddComponent<MeshRenderer>().sharedMaterial = material;
    }

    void Update()
    {
        float move = player.CurrentSpeed * Time.deltaTime;
        distance = (distance + move) % 1000f; // 20 ve 40'ın katı: başa dönünce atlamaz
        Shader.SetGlobalFloat(DistanceId, distance);
        foreach (Transform lamp in lamps)
        {
            Vector3 p = lamp.position;
            p.z -= move;
            if (p.z < -behind) p.z += count * spacing; // Arkada kalan en öne geçer
            lamp.position = p;

            // Yan yolun ya da rayların üstünde lamba durmasın
            bool blocked = sideRoads.IsNear(p.z, 5.5f) || trainCrossing.IsNear(p.z, 9f);
            if (lamp.gameObject.activeSelf == blocked) lamp.gameObject.SetActive(!blocked);
        }
    }
}
