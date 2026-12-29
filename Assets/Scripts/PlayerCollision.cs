using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public GameManager gameManager;
    public CrashEffects crashEffects;
    public TrainCrossing trainCrossing;

    void OnTriggerEnter(Collider other)
    {
        if (!gameManager.IsPlaying) return;

        bool hitTrain = trainCrossing.IsTrain(other);
        if (hitTrain || other.CompareTag("Car"))
        {
            GetComponent<PlayerController>().Crash(hitTrain);
            crashEffects.Play(GetComponent<Rigidbody>(), other, hitTrain);
            gameManager.GameOver();
        }
    }
}