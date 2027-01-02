using System;
using Unity.VisualScripting;
using UnityEngine;

public class Pickup : MonoBehaviour
{

    [Header("Time Pickup")]
    [SerializeField] private Player player;
    [SerializeField] private float destroyTimer;
    [SerializeField] private float pickupTime = 3f;
    [SerializeField] private float instanceTime = 30f;
    [SerializeField] private float destroyDistance = 5f;

    void Awake()
    {
        player = FindAnyObjectByType<Player>();
    }

    void Update()
    {
        HandleInstance(player.transform, pickupTime, destroyDistance, instanceTime);
    }

    void HandleInstance(Transform target_transform, float timeRewarded, float pickupDistance)
    {
        this.transform.LookAt(target_transform);
        float distanceToPlayer = Vector3.Distance(this.transform.position, target_transform.position);

        if (distanceToPlayer < pickupDistance)
        {
            Manager.Instance.gameTime += timeRewarded;
            Destroy(this.gameObject);
        }
    }

    void HandleInstance(Transform target_transform, float timeRewarded, float pickupDistance, float timeUntilDestroy)
    {
        this.transform.LookAt(target_transform);
        float distanceToPlayer = Vector3.Distance(this.transform.position, target_transform.position);
        destroyTimer += Time.deltaTime;

        if (distanceToPlayer < pickupDistance)
        {
            Manager.Instance.gameTime += timeRewarded;
            Destroy(this.gameObject);
        }

        if (destroyTimer > timeUntilDestroy)
        {
            Destroy(this.gameObject);
        }
    }
}
