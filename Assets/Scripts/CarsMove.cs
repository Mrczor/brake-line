
using System.Collections.Generic;
using UnityEngine;

public class CarsMove : MonoBehaviour
{
    public static readonly List<CarsMove> Active = new List<CarsMove>();

    public  float speedCar = 10f;
    public float maxX = 130f;   // Duvarın içi: araba burada görünmez olur
    public float minZ = -50f;   // Kameranın arkası

    [HideInInspector] public Transform road; // Üzerinde gittiği yan yol
    public float HalfLength => box.size.z / 2f;

    private BoxCollider box;
    private float closestGap = float.MaxValue;
    private bool passed;

    void Awake() { box = GetComponent<BoxCollider>(); }
    void OnEnable() { Active.Add(this); }
    void OnDisable() { Active.Remove(this); }

    // Araba oyuncunun yanından çarpmadan ama çok yakından geçtiyse bir kez true döner
    public bool CheckNearMiss(BoxCollider player, float maxGap)
    {
        if (passed) return false;

        // Araba 90 derece dönük olduğu için x ve z yer değiştirir
        Vector3 carCenter = transform.TransformPoint(box.center);
        Vector3 playerCenter = player.transform.TransformPoint(player.center);
        float gapX = Mathf.Abs(carCenter.x - playerCenter.x) - (box.size.z + player.size.x) / 2f;
        float gapZ = Mathf.Abs(carCenter.z - playerCenter.z) - (box.size.x + player.size.z) / 2f;
        float gap = Mathf.Max(gapX, gapZ);

        if (gap <= closestGap)
        {
            closestGap = gap;
            return false;
        }
        if (closestGap > maxGap) return false; // Henüz yakına gelmedi

        passed = true;                         // Uzaklaşmaya başladı
        return closestGap > 0f;
    }

    // Yoldan kaymasın diye yan yolla aynı hizada tut
    void LateUpdate()
    {
        if (road == null) return;
        Vector3 p = transform.position;
        p.z = road.position.z;
        transform.position = p;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(speedCar * Time.deltaTime * Vector3.forward);

        // Ekrandan çıkan arabayı sil
        if (transform.position.x > maxX || transform.position.z < minZ)
        {
            Destroy(gameObject);
        }
    }
}
