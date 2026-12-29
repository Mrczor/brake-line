using UnityEngine;

public class MoveTowardsCamera : MonoBehaviour
{
    // Hızı inspector’dan ayarlayabilirsin

    public float currentSpeed =100f;
    public Vector3 vector;
    void Update()
    {
        transform.Translate(currentSpeed * Time.deltaTime * vector);
    }
}
