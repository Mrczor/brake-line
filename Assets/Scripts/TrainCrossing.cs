using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Arada bir yola hemzemin geçit gelir: önce zil ve kırmızı ışık, sonra tren.
// Tren, oyuncu hiç fren yapmazsa tam ona denk gelecek şekilde zamanlanır.
public class TrainCrossing : MonoBehaviour
{
    [Header("Bağlantılar")]
    public PlayerController player;
    public GameManager gameManager;
    public NearMissBonus bonus;
    public SideRoads sideRoads;
    public Text warningText;
    public Mesh cubeMesh;
    public Mesh quadMesh;
    public Material bodyMaterial;
    public Material stripeMaterial;
    public Material darkMaterial;
    public Material railMaterial;
    public Material windowMaterial;
    public Material headMaterial;
    public Material redLightMaterial;
    public Material redGlowMaterial;
    public AudioSource bellSource;
    public AudioSource trainSource;
    public AudioClip hornSound;

    [Header("Ayarlar")]
    public float firstDelay = 14f;     // İlk tren oyunun kaçıncı saniyesinde
    public float minInterval = 16f;
    public float maxInterval = 26f;
    public float spawnDistance = 430f;
    public float trainSpeed = 45f;
    public int wagons = 5;
    public int passBonus = 25;

    private const float WagonLength = 16f;
    private const float Gap = 0.8f;
    private const float RoadY = 0.25f;

    private static readonly int BrakeId = Shader.PropertyToID("_Brake");
    private readonly List<MeshRenderer> leftLamps = new List<MeshRenderer>();
    private readonly List<MeshRenderer> rightLamps = new List<MeshRenderer>();
    private MaterialPropertyBlock onBlock;
    private MaterialPropertyBlock offBlock;
    private Transform crossing;
    private Transform train;
    private float trainLength;
    private float timer;
    private float activeTime;
    private float enterTime;   // Trenin burnu yola girdiği an
    private bool passed;
    private bool hornPlayed;

    public bool IsActive { get; private set; }

    // Oyuncu geçidi geçene kadar hedefli araba gelmesin: iki tehlike üst üste binmesin
    public bool IsAhead => IsActive && !passed;

    public bool IsNear(float z, float distance) => IsActive && Mathf.Abs(z - crossing.position.z) < distance;

    public float ClearTimeLeft => enterTime + (trainLength + 6f) / trainSpeed - activeTime;
    public float CrossingZ => crossing.position.z;

    void Awake()
    {
        onBlock = new MaterialPropertyBlock();
        onBlock.SetFloat(BrakeId, 1f);
        offBlock = new MaterialPropertyBlock();
        offBlock.SetFloat(BrakeId, 0f);
        BuildCrossing();
        BuildTrain();
        crossing.gameObject.SetActive(false);
        timer = firstDelay;
    }

    void Update()
    {
        if (!gameManager.IsPlaying)
        {
            // Menüde ve çarpınca zil sussun, ama çarpma anında tren ağır çekimde kaysın
            bellSource.Stop();
            trainSource.volume = Mathf.MoveTowards(trainSource.volume, 0f, Time.unscaledDeltaTime);
            warningText.enabled = false;
            if (!player.Crashed) return;
        }

        if (!IsActive)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f && gameManager.IsPlaying) Begin();
            return;
        }

        activeTime += Time.deltaTime;
        Vector3 p = crossing.position;
        p.z -= player.CurrentSpeed * Time.deltaTime;
        crossing.position = p;
        train.localPosition = new Vector3((activeTime - enterTime) * trainSpeed - 3f, 0f, 0f);

        if (!gameManager.IsPlaying) return;

        Blink();
        float toRoad = Mathf.Abs(train.localPosition.x - trainLength / 2f);
        trainSource.volume = 0.7f * Mathf.InverseLerp(170f, 30f, toRoad) * Mathf.InverseLerp(450f, 40f, Mathf.Abs(p.z));
        if (!hornPlayed && activeTime > enterTime - 1.6f)
        {
            hornPlayed = true;
            trainSource.PlayOneShot(hornSound, 1f);
        }

        if (!passed && p.z < -4f)
        {
            passed = true;
            bonus.Give("TRAIN!", passBonus);
        }
        if (p.z < -60f) End();
    }

    void Begin()
    {
        IsActive = true;
        passed = false;
        hornPlayed = false;
        activeTime = 0f;
        float startZ = sideRoads.FreeZNear(spawnDistance); // İki yan yolun arasına
        crossing.position = new Vector3(0f, RoadY, startZ);
        crossing.gameObject.SetActive(true);

        // Fren yapmayan oyuncu geldiğinde trenin ön üçte biri yoldan geçmiş olur
        float arrival = startZ / Mathf.Max(player.CurrentSpeed, 80f);
        enterTime = arrival - trainLength / trainSpeed * 0.35f;

        bellSource.Play();
        trainSource.volume = 0f;
        trainSource.Play();
    }

    void End()
    {
        IsActive = false;
        crossing.gameObject.SetActive(false);
        warningText.enabled = false;
        bellSource.Stop();
        trainSource.Stop();
        timer = Random.Range(minInterval, maxInterval);
    }

    void Blink()
    {
        bool left = Mathf.Repeat(activeTime, 0.7f) < 0.35f;
        bool warn = !passed && ClearTimeLeft > 0f;
        foreach (MeshRenderer r in leftLamps) r.SetPropertyBlock(warn && left ? onBlock : offBlock);
        foreach (MeshRenderer r in rightLamps) r.SetPropertyBlock(warn && !left ? onBlock : offBlock);
        warningText.enabled = warn && left;
        if (!warn) bellSource.Stop();
    }

    // --- Parçaları kurma ---

    MeshRenderer Box(Transform parent, Material material, Vector3 position, Vector3 scale, Quaternion? rotation = null)
    {
        return Part(parent, cubeMesh, material, position, scale, rotation ?? Quaternion.identity);
    }

    MeshRenderer Part(Transform parent, Mesh mesh, Material material, Vector3 position, Vector3 scale, Quaternion rotation)
    {
        GameObject part = new GameObject("Part");
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localRotation = rotation;
        part.transform.localScale = scale;
        part.AddComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer r = part.AddComponent<MeshRenderer>();
        r.sharedMaterial = material;
        return r;
    }

    void BuildCrossing()
    {
        crossing = new GameObject("Crossing").transform;
        crossing.SetParent(transform, false);

        Box(crossing, darkMaterial, new Vector3(0f, -0.03f, 0f), new Vector3(400f, 0.08f, 4.4f));  // Balast
        for (int x = -60; x <= 60; x += 2)
        {
            if (Mathf.Abs(x) > 5) Box(crossing, railMaterial, new Vector3(x, 0.02f, 0f), new Vector3(0.5f, 0.08f, 3.2f)); // Travers
        }
        Box(crossing, railMaterial, new Vector3(0f, 0.06f, -0.9f), new Vector3(400f, 0.1f, 0.14f));
        Box(crossing, railMaterial, new Vector3(0f, 0.06f, 0.9f), new Vector3(400f, 0.1f, 0.14f));
        Box(crossing, stripeMaterial, new Vector3(0f, 0.01f, -5f), new Vector3(9f, 0.02f, 0.5f));    // Dur çizgisi

        BuildSignal(-6f);
        BuildSignal(6f);
    }

    void BuildSignal(float x)
    {
        const float z = -4f;
        Box(crossing, railMaterial, new Vector3(x, 1.9f, z), new Vector3(0.16f, 3.8f, 0.16f));
        Box(crossing, headMaterial, new Vector3(x, 3.9f, z - 0.1f), new Vector3(1.9f, 0.26f, 0.05f), Quaternion.Euler(0f, 0f, 35f));
        Box(crossing, headMaterial, new Vector3(x, 3.9f, z - 0.12f), new Vector3(1.9f, 0.26f, 0.05f), Quaternion.Euler(0f, 0f, -35f));
        Box(crossing, darkMaterial, new Vector3(x, 2.9f, z - 0.05f), new Vector3(1.7f, 0.65f, 0.1f));
        leftLamps.Add(Box(crossing, redLightMaterial, new Vector3(x - 0.5f, 2.9f, z - 0.13f), new Vector3(0.45f, 0.45f, 0.08f)));
        rightLamps.Add(Box(crossing, redLightMaterial, new Vector3(x + 0.5f, 2.9f, z - 0.13f), new Vector3(0.45f, 0.45f, 0.08f)));
        MeshRenderer glow = Part(crossing, quadMesh, redGlowMaterial, new Vector3(x * 0.7f, 0.05f, z - 3f), new Vector3(9f, 9f, 1f), Quaternion.Euler(90f, 0f, 0f));
        (x < 0f ? leftLamps : rightLamps).Add(glow);
    }

    // Trenin burnu x = 0'da, vagonlar -x yönünde uzanır. +x yönüne gider.
    void BuildTrain()
    {
        train = new GameObject("Train").transform;
        train.SetParent(crossing, false);
        int count = wagons + 1;
        trainLength = count * (WagonLength + Gap) - Gap;

        for (int i = 0; i < count; i++)
        {
            float x = -(i * (WagonLength + Gap) + WagonLength / 2f);
            Box(train, bodyMaterial, new Vector3(x, 2.35f, 0f), new Vector3(WagonLength, 2.9f, 2.9f));
            Box(train, stripeMaterial, new Vector3(x, 1.35f, 0f), new Vector3(WagonLength + 0.04f, 0.4f, 2.96f));
            Box(train, darkMaterial, new Vector3(x, 3.95f, 0f), new Vector3(WagonLength - 0.6f, 0.35f, 2.4f));
            Box(train, darkMaterial, new Vector3(x, 0.6f, 0f), new Vector3(WagonLength - 1.5f, 0.7f, 2.2f));
            if (i > 0) Box(train, darkMaterial, new Vector3(x + WagonLength / 2f + Gap / 2f, 2f, 0f), new Vector3(Gap + 0.2f, 2f, 1.6f));
            for (int w = 0; w < 6; w++)
            {
                if (i == 0 && w == 5) continue; // Lokomotifin burnunda kapı camı yok
                Box(train, windowMaterial, new Vector3(x - WagonLength / 2f + 1.7f + w * 2.5f, 2.85f, 0f), new Vector3(1.6f, 0.95f, 2.96f));
            }
        }
        Box(train, windowMaterial, new Vector3(0f, 3f, 0f), new Vector3(0.1f, 0.9f, 2.2f));
        Box(train, headMaterial, new Vector3(0.03f, 1.5f, -0.9f), new Vector3(0.1f, 0.35f, 0.5f));
        Box(train, headMaterial, new Vector3(0.03f, 1.5f, 0.9f), new Vector3(0.1f, 0.35f, 0.5f));

        BoxCollider box = train.gameObject.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.center = new Vector3(-trainLength / 2f, 2f, 0f);
        box.size = new Vector3(trainLength, 4f, 2.9f);
    }

    // Çarpan şey bu tren mi?
    public bool IsTrain(Collider other) => other.transform == train;
}
