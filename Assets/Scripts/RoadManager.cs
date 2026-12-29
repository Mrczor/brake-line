using UnityEngine;
using System.Collections.Generic;

public class RoadManager : MonoBehaviour
{
    public Transform player;              // Arabanın transform’u
    public float tileLength = 10f;         // Yol parçası uzunluğu
    public int numberOfTiles = 5;          // Ekranda kaç parça tutulsun

    public GameObject[] roadPrefabs;       // Normal, trenli, arabali yollar

    private List<GameObject> activeTiles = new List<GameObject>();
    public float behind = 100f;           // Arkada kaç birim yol kalsın
    private float spawnZ;            // Son spawn edilen yolun Z pozisyonu

    void Start()
    {
        spawnZ = -behind;
        for (int i = 0; i < numberOfTiles; i++)
        {
            if (i == 0)
                SpawnTile(0); // ilk normal yol
            else
                SpawnTile(Random.Range(0, roadPrefabs.Length));
        }
    }

    // Yollar Update içinde hareket ettiği için LateUpdate kullanılıyor
    void LateUpdate()
    {
        // Araba belli mesafeyi geçince en öndeki yol silinir yenisi eklenir
        if (player.position.z - behind - tileLength > activeTiles[0].transform.position.z)
        {
            GameObject goPlane = Instantiate(roadPrefabs[0],Vector3.zero, Quaternion.identity);
            activeTiles.Add(goPlane);
            //SpawnTile(Random.Range(0, roadPrefabs.Length));
            DeleteTile();
        }

        // Parçaları uç uca diz: boşluk ve üst üste binme olmasın
        float firstZ = activeTiles[0].transform.position.z;
        for (int i = 1; i < activeTiles.Count; i++)
        {
            activeTiles[i].transform.position = new Vector3(0, 0, firstZ + i * tileLength);
        }
    }

    void SpawnTile(int prefabIndex)
    {
        GameObject go = Instantiate(roadPrefabs[prefabIndex],
            Vector3.forward * spawnZ, Quaternion.identity);
        activeTiles.Add(go);
        spawnZ += tileLength;
    }

    void DeleteTile()
    {
        Destroy(activeTiles[0]);
        activeTiles.RemoveAt(0);
    }
}