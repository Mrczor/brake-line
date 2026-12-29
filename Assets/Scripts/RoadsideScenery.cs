using System.Collections.Generic;
using UnityEngine;

// Yol kenarı: sağda binalar ve kaldırım ağaçları, solda açık arazi.
// Arabalar soldan geldiği için sol taraf bilerek alçak ve seyrek: görüş kapanmasın.
public class RoadsideScenery : MonoBehaviour
{
    class Item
    {
        public Transform transform;
        public float halfLength;
    }

    public PlayerController player;
    public SideRoads sideRoads;
    public TrainCrossing trainCrossing;
    public Mesh cubeMesh;
    public Material buildingMaterial;
    public GameObject[] treePrefabs;
    public GameObject bushPrefab;

    public float length = 520f;        // Görünen şeridin boyu
    public float behind = 90f;         // Arkada ne kadar kalsın
    public int fieldTrees = 34;
    public int bushes = 40;

    private readonly List<Item> items = new List<Item>();

    void Start()
    {
        // Binalar
        for (float z = -behind; z < length - behind - 10f; z += 22f)
        {
            float depth = Random.Range(11f, 16f);
            AddBuilding(new Vector3(12.5f + depth / 2f, 0f, z), new Vector3(depth, 4f + 3.2f * Random.Range(2, 9), Random.Range(17f, 21.5f)));
        }
        // Kaldırım ağaçları
        for (float z = -behind + 8f; z < length - behind - 5f; z += 16f)
        {
            AddPlant(treePrefabs[0], new Vector3(8.9f, 0f, z), Random.Range(0.75f, 0.95f));
        }
        // Tarladaki ağaçlar: uzakta sık, yola yakın yok
        for (int i = 0; i < fieldTrees; i++)
        {
            float x = -Mathf.Lerp(22f, 150f, Mathf.Sqrt(Random.value));
            AddPlant(treePrefabs[Random.Range(0, treePrefabs.Length)], new Vector3(x, 0f, Random.Range(-behind, length - behind)), Random.Range(0.9f, 1.4f));
        }
        for (int i = 0; i < bushes; i++)
        {
            AddPlant(bushPrefab, new Vector3(-Random.Range(8.5f, 60f), 0f, Random.Range(-behind, length - behind)), Random.Range(0.6f, 1.2f));
        }
        Hide();
    }

    void AddBuilding(Vector3 position, Vector3 size)
    {
        Transform building = new GameObject("Building").transform;
        building.SetParent(transform, false);
        building.localPosition = position;
        Box(building, new Vector3(0f, size.y / 2f, 0f), size);
        Box(building, new Vector3(0f, size.y + 0.3f, 0f), new Vector3(size.x + 0.5f, 0.6f, size.z + 0.5f)); // Çatı kenarı
        if (Random.value < 0.6f) Box(building, new Vector3(1f, size.y + 1.6f, Random.Range(-4f, 4f)), new Vector3(4f, 2.6f, 5f)); // Çatı odası
        items.Add(new Item { transform = building, halfLength = size.z / 2f });
    }

    void Box(Transform parent, Vector3 position, Vector3 size)
    {
        GameObject part = new GameObject("Part");
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = size;
        part.AddComponent<MeshFilter>().sharedMesh = cubeMesh;
        part.AddComponent<MeshRenderer>().sharedMaterial = buildingMaterial;
    }

    void AddPlant(GameObject prefab, Vector3 position, float scale)
    {
        Transform plant = Instantiate(prefab, transform).transform;
        plant.localPosition = position;
        plant.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        plant.localScale = Vector3.one * scale;
        items.Add(new Item { transform = plant, halfLength = 1.5f });
    }

    void Update()
    {
        float move = player.CurrentSpeed * Time.deltaTime;
        foreach (Item item in items)
        {
            Vector3 p = item.transform.localPosition;
            p.z -= move;
            if (p.z < -behind) p.z += length; // Arkada kalan en öne geçer
            item.transform.localPosition = p;
        }
        Hide();
    }

    // Yan yolların ve rayların üstüne gelenleri gizle
    void Hide()
    {
        foreach (Item item in items)
        {
            float z = item.transform.localPosition.z;
            bool blocked = sideRoads.IsNear(z, item.halfLength + 5.5f) || trainCrossing.IsNear(z, item.halfLength + 4f);
            if (item.transform.gameObject.activeSelf == blocked) item.transform.gameObject.SetActive(!blocked);
        }
    }
}
