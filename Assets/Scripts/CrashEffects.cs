using UnityEngine;

// Çarpma anı: iki araba savrulur, kıvılcım ve duman çıkar
public class CrashEffects : MonoBehaviour
{
    public Material particleMaterial;

    private ParticleSystem sparks;
    private ParticleSystem smoke;

    void Awake()
    {
        sparks = Create("Sparks", new Color(1f, 0.75f, 0.25f), 0.05f, 0.16f, 6f, 18f, 0.5f, 1.2f);
        smoke = Create("Smoke", new Color(0.35f, 0.35f, 0.38f, 0.55f), 0.8f, 1.8f, 1f, 4f, 0.35f, -0.1f);
    }

    ParticleSystem Create(string effectName, Color color, float minSize, float maxSize, float minSpeed, float maxSpeed, float life, float gravity)
    {
        GameObject go = new GameObject(effectName);
        go.transform.SetParent(transform, false);
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop();

        var main = ps.main;
        main.playOnAwake = false;
        main.loop = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startColor = color;
        main.startSize = new ParticleSystem.MinMaxCurve(minSize, maxSize);
        main.startSpeed = new ParticleSystem.MinMaxCurve(minSpeed, maxSpeed);
        main.startLifetime = new ParticleSystem.MinMaxCurve(life * 0.6f, life);
        main.gravityModifier = gravity;

        var emission = ps.emission;
        emission.enabled = false; // Sadece Emit ile
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Hemisphere;
        shape.radius = 0.4f;
        go.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f); // Yukarı doğru

        go.GetComponent<ParticleSystemRenderer>().sharedMaterial = particleMaterial;
        return ps;
    }

    public void Play(Rigidbody player, Collider car, bool hitTrain)
    {
        player.GetComponent<CarLights>().HideGroundGlow();
        player.useGravity = true;

        if (hitTrain)
        {
            // Tren durmaz, arabayı gittiği yöne fırlatır
            transform.position = player.position + new Vector3(0f, 0.8f, 2f);
            sparks.Emit(90);
            smoke.Emit(24);
            player.linearVelocity = new Vector3(24f, 5f, -12f);
            player.angularVelocity = new Vector3(1f, 7f, -2f);
            return;
        }

        transform.position = Vector3.Lerp(player.position, car.transform.position, 0.5f) + Vector3.up * 0.8f;
        sparks.Emit(60);
        smoke.Emit(18);

        // Karşı araba artık düz gitmesin, fiziğe bırak
        car.GetComponent<CarsMove>().enabled = false;
        car.GetComponent<MoveTowardsCamera>().enabled = false;
        car.isTrigger = false;
        car.GetComponent<CarLights>().HideGroundGlow();
        Rigidbody carBody = car.gameObject.AddComponent<Rigidbody>();
        carBody.linearVelocity = new Vector3(14f, 4f, 20f);
        carBody.angularVelocity = new Vector3(1f, 5f, -2.5f);

        player.linearVelocity = new Vector3(4f, 2f, 4f);
        player.angularVelocity = new Vector3(0.6f, 3.5f, -0.8f);
    }
}
