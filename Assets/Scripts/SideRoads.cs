using System.Collections.Generic;
using UnityEngine;

// Ana yolu kesen yan yollar. Bütün arabalar bu yollardan gelir.
// Bir yoldaki arabalar aynı hızda gider, böylece iç içe girmezler.
public class SideRoads : MonoBehaviour
{
    public class Road
    {
        public Transform transform;
        public float speedFactor;   // Normal araba hızına göre
        public bool fast;           // Spor arabaların yolu
        public readonly List<CarsMove> cars = new List<CarsMove>();
        public float Z => transform.position.z;
    }

    public PlayerController player;
    public Material asphaltMaterial;
    public Material lineMaterial;
    public Mesh cubeMesh;

    public int count = 7;
    public float minSpacing = 70f;
    public float maxSpacing = 105f;
    public float firstRoadZ = 120f;
    [Range(0f, 1f)] public float fastRoadChance = 0.15f;

    private readonly List<Road> roads = new List<Road>();
    private bool allowFast;         // İlk ekrandaki yollar normal olsun

    public IReadOnlyList<Road> All => roads;

    void Awake()
    {
        float z = firstRoadZ;
        for (int i = 0; i < count; i++)
        {
            Road road = new Road { transform = Build() };
            Place(road, z);
            roads.Add(road);
            z += Random.Range(minSpacing, maxSpacing);
        }
        allowFast = true;
    }

    Transform Build()
    {
        Transform road = new GameObject("SideRoad").transform;
        road.SetParent(transform, false);
        Box(road, asphaltMaterial, new Vector3(0f, -0.03f, 0f), new Vector3(420f, 0.06f, 9f));
        foreach (float side in new[] { -1f, 1f })
        {
            // Kenar çizgileri ana yolun üstünden geçmesin
            Box(road, lineMaterial, new Vector3(side * 108f, 0.005f, 4.2f), new Vector3(204f, 0.02f, 0.3f));
            Box(road, lineMaterial, new Vector3(side * 108f, 0.005f, -4.2f), new Vector3(204f, 0.02f, 0.3f));
        }

        // Kavşak: ana yolun üstünde düz asfalt ve iki yaya geçidi
        Box(road, asphaltMaterial, new Vector3(0f, 0.045f, 0f), new Vector3(10f, 0.04f, 9f));
        foreach (float z in new[] { -6.2f, 6.2f })
        {
            for (int i = 0; i < 7; i++) Box(road, lineMaterial, new Vector3(-4.2f + i * 1.4f, 0.045f, z), new Vector3(0.75f, 0.04f, 2.4f));
        }
        Merge(road);
        return road;
    }

    // Aynı malzemeli kutuları tek parça yap: yol başına 20 yerine 2 çizim. Dümdüz oldukları için gölgeleri de gereksiz.
    static void Merge(Transform road)
    {
        var groups = new Dictionary<Material, List<CombineInstance>>();
        foreach (MeshFilter part in road.GetComponentsInChildren<MeshFilter>())
        {
            Material material = part.GetComponent<MeshRenderer>().sharedMaterial;
            if (!groups.ContainsKey(material)) groups[material] = new List<CombineInstance>();
            groups[material].Add(new CombineInstance { mesh = part.sharedMesh, transform = road.worldToLocalMatrix * part.transform.localToWorldMatrix });
            Destroy(part.gameObject);
        }
        foreach (KeyValuePair<Material, List<CombineInstance>> group in groups)
        {
            Mesh mesh = new Mesh { name = "SideRoad" };
            mesh.CombineMeshes(group.Value.ToArray());
            GameObject merged = new GameObject("Merged");
            merged.transform.SetParent(road, false);
            merged.AddComponent<MeshFilter>().sharedMesh = mesh;
            MeshRenderer r = merged.AddComponent<MeshRenderer>();
            r.sharedMaterial = group.Key;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }

    void Box(Transform parent, Material material, Vector3 position, Vector3 scale)
    {
        GameObject part = new GameObject("Part");
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        part.AddComponent<MeshFilter>().sharedMesh = cubeMesh;
        part.AddComponent<MeshRenderer>().sharedMaterial = material;
    }

    void Place(Road road, float z)
    {
        road.transform.position = new Vector3(0f, 0.22f, z);
        road.fast = allowFast && Random.value < fastRoadChance;
        road.speedFactor = road.fast ? 1.5f : Random.Range(0.85f, 1.1f);
        road.cars.Clear();
    }

    void Update()
    {
        float move = player.CurrentSpeed * Time.deltaTime;
        float farthest = 0f;
        foreach (Road road in roads)
        {
            road.transform.position += Vector3.back * move;
            farthest = Mathf.Max(farthest, road.Z);
        }
        foreach (Road road in roads)
        {
            if (road.Z < -70f)
            {
                farthest += Random.Range(minSpacing, maxSpacing);
                Place(road, farthest); // Arkada kalan yol en öne geçer
            }
        }
    }

    // Verilen uzaklığa en yakın iki yolun tam ortası (tren için)
    public float FreeZNear(float z)
    {
        float before = float.MinValue, after = float.MaxValue;
        foreach (Road road in roads)
        {
            if (road.Z <= z) before = Mathf.Max(before, road.Z);
            else after = Mathf.Min(after, road.Z);
        }
        return after < float.MaxValue ? (before + after) / 2f : before + minSpacing / 2f;
    }

    public bool IsNear(float z, float distance)
    {
        foreach (Road road in roads)
        {
            if (Mathf.Abs(road.Z - z) < distance) return true;
        }
        return false;
    }
}
