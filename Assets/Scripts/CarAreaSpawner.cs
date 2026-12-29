using System.Collections.Generic;
using UnityEngine;

// Yan yollara araba koyar. Zorluk zamanla artar.
public class CarAreaSpawner : MonoBehaviour
{
    public GameObject[] carPrefabs; // Spawnlanacak araba prefabları
    public BoxCollider spawnArea;   // Arabaların doğduğu bölge (solda, x aralığı buradan alınır)
    public SideRoads sideRoads;
    public TrainCrossing trainCrossing;
    public PlayerController player;

    [Header("Zorluk: başlangıçtan en zora")]
    public float rampSeconds = 90f;       // En zor hale kaç saniyede ulaşılsın
    public float startCarsPerSecond = 1f;
    public float maxCarsPerSecond = 2f;
    public float startCarSpeed = 22f;
    public float maxCarSpeed = 38f;

    [Header("Oyuncuya denk gelen arabalar (kaç saniyede bir)")]
    public float startAimedInterval = 2.5f;
    public float minAimedInterval = 1.5f;

    [Header("Özel araçlar")]
    public GameObject[] bigPrefabs;        // Otobüs, itfaiye gibi uzun araçlar
    public GameObject sportPrefab;         // Hızlı yollarda
    [Range(0f, 1f)] public float truckChance = 0.15f;
    public float trucksAfter = 8f;         // İlk saniyelerde uzun araç yok

    private const float MinDistance = 110f;
    private const float MaxDistance = 370f;

    private readonly List<SideRoads.Road> candidates = new List<SideRoads.Road>();
    private float elapsed;
    private float aimedTimer = 0.3f;      // İlki oyun başlar başlamaz yola çıkar
    private float spawnProgress;          // 1 olunca bir araba doğar

    // 0 = başlangıç, 1 = en zor
    public float Difficulty => Mathf.Clamp01(elapsed / rampSeconds);

    float BaseCarSpeed => Mathf.Lerp(startCarSpeed, maxCarSpeed, Difficulty);

    void Update()
    {
        if (player.Crashed) return;

        elapsed += Time.deltaTime;
        spawnProgress += Mathf.Lerp(startCarsPerSecond, maxCarsPerSecond, Difficulty) * Time.deltaTime;
        if (spawnProgress >= 1f)
        {
            spawnProgress -= 1f;
            SpawnRandomCar();
        }

        if (trainCrossing.IsAhead) return; // Tren zaten yeterince tehlikeli

        aimedTimer -= Time.deltaTime;
        if (aimedTimer <= 0f)
        {
            aimedTimer = Mathf.Lerp(startAimedInterval, minAimedInterval, Difficulty);
            SpawnAimedCar();
        }
    }

    void SpawnRandomCar()
    {
        candidates.Clear();
        foreach (SideRoads.Road road in sideRoads.All)
        {
            // Oyuncu treni beklerken önündeki yollara yeni araba gelmesin
            bool waitingForTrain = trainCrossing.IsAhead && road.Z < trainCrossing.CrossingZ;
            if (road.Z > MinDistance && road.Z < MaxDistance && !waitingForTrain) candidates.Add(road);
        }
        if (candidates.Count == 0) return;

        Bounds area = spawnArea.bounds;
        SpawnCar(candidates[Random.Range(0, candidates.Count)], Random.Range(area.min.x, area.max.x));
    }

    // Oyuncu hızını değiştirmezse tam ona çarpacak araba
    void SpawnAimedCar()
    {
        candidates.Clear();
        SideRoads.Road nearest = null;
        foreach (SideRoads.Road road in sideRoads.All)
        {
            if (road.Z < MinDistance) continue;
            if (nearest == null || road.Z < nearest.Z) nearest = road;
            if (road.Z < 230f && AimedX(road) > spawnArea.bounds.min.x) candidates.Add(road);
        }

        SideRoads.Road chosen = candidates.Count > 0 ? candidates[Random.Range(0, candidates.Count)] : nearest;
        if (chosen != null) SpawnCar(chosen, AimedX(chosen) + Random.Range(-1.5f, 1.5f));
    }

    float AimedX(SideRoads.Road road)
    {
        float arrivalTime = (road.Z - player.transform.position.z) / player.CurrentSpeed;
        return player.transform.position.x - RoadSpeed(road) * arrivalTime;
    }

    // Yolda araba varsa onun hızı, yoksa şimdiki zorluğun hızı
    float RoadSpeed(SideRoads.Road road)
    {
        foreach (CarsMove car in road.cars)
        {
            if (car != null) return car.speedCar;
        }
        return BaseCarSpeed * road.speedFactor;
    }

    void SpawnCar(SideRoads.Road road, float x)
    {
        float speed = RoadSpeed(road);
        GameObject prefab = PickPrefab(road);
        float halfLength = prefab.GetComponent<BoxCollider>().size.z / 2f;
        foreach (CarsMove other in road.cars)
        {
            // Yolda yer yoksa bu arabadan vazgeç
            if (other != null && Mathf.Abs(other.transform.position.x - x) < halfLength + other.HalfLength + 2f) return;
        }

        GameObject car = Instantiate(prefab, new Vector3(x, spawnArea.bounds.center.y, road.Z), Quaternion.Euler(0f, 90f, 0f));
        CarsMove move = car.GetComponent<CarsMove>();
        move.speedCar = speed;
        move.road = road.transform;
        road.cars.RemoveAll(c => c == null);
        road.cars.Add(move);
    }

    GameObject PickPrefab(SideRoads.Road road)
    {
        if (road.fast) return sportPrefab;
        if (elapsed > trucksAfter && Random.value < truckChance) return bigPrefabs[Random.Range(0, bigPrefabs.Length)];
        return carPrefabs[Random.Range(0, carPrefabs.Length)];
    }
}
