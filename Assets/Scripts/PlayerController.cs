using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float maxSpeed = 100f;     // normal hız
    public float minSpeed = 15f;      // frenle yavaşlayacağı hız
    public float accelPower = 10f;    // hızlanma gücü
    public float brakePower = 1f;    // fren gücü (düşük = daha zor yavaşlar)

    [Header("En zor anda ulaşılan hızlar")]
    public float hardMaxSpeed = 115f;
    public float hardMinSpeed = 28f;  // Hep frende durarak kaçılamasın

    private CarAreaSpawner spawner;
    private float currentSpeed;
    public float CurrentSpeed => currentSpeed; // Skor bunu okuyor
    public bool IsBraking { get; private set; }
    public bool Crashed { get; private set; }

    // Trene çarpınca dünya bir anda durur, arabaya çarpınca kayarak
    public void Crash(bool hard)
    {
        Crashed = true;
        if (hard) currentSpeed *= 0.1f;
    }

    void Start()
    {
        spawner = FindAnyObjectByType<CarAreaSpawner>();
        currentSpeed = maxSpeed;
    }

    void Update()
    {
        // Dokunma ya da mouse butonuna basma:
        bool braking = Input.GetMouseButton(0) || Input.touchCount > 0;

        IsBraking = braking;

        if (Crashed)
        {
            // Çarpınca dünya hızla durur
            currentSpeed = Mathf.Lerp(currentSpeed, 0f, 8f * Time.deltaTime);
        }
        else if (braking)
        {
            // Fren → hızı minSpeed’e doğru azalt
            currentSpeed = Mathf.Lerp(currentSpeed, Mathf.Lerp(minSpeed, hardMinSpeed, spawner.Difficulty), brakePower * Time.deltaTime);
        }
        else
        {
            // Hızlanma → hızı maxSpeed’e doğru çıkar
            currentSpeed = Mathf.Lerp(currentSpeed, Mathf.Lerp(maxSpeed, hardMaxSpeed, spawner.Difficulty), accelPower * Time.deltaTime);
        }

        // Arabayı ileri hareket ettirmek yerine yollara speed vermek istersen
        foreach(GameObject cars in GameObject.FindGameObjectsWithTag("Car"))
        {
            cars.GetComponent(typeof(MoveTowardsCamera)).GetComponent<MoveTowardsCamera>().currentSpeed = currentSpeed;
        }
        foreach (GameObject plane in GameObject.FindGameObjectsWithTag("Plane"))
        {
            plane.GetComponent(typeof(MoveTowardsCamera)).GetComponent<MoveTowardsCamera>().currentSpeed = currentSpeed;
        }



        // Eğer arabayı gerçekten fiziksel olarak ileri hareket ettireceksen:
        //transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);
    }

    public void DecreaseBrakePower(float amount)
    {
        // Zorluk arttıkça fren gücünü düşür
        brakePower = Mathf.Max(0.5f, brakePower - amount);
    }
}
