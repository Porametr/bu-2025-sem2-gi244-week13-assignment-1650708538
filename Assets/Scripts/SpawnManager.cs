using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private ObstacleObjectPool pool;
    [SerializeField] private float firstSpawnDelay = 0.25f;
    [SerializeField] private float spawnDelay = 1f;
    [SerializeField] private float obstacleSpeed = 10f;

    private int previousObstacleID = -1;

    private void Start()
    {
        if (pool == null)
        {
            pool = FindFirstObjectByType<ObstacleObjectPool>();
        }

        InvokeRepeating(nameof(CreateObstacle), firstSpawnDelay, spawnDelay);
    }

    private void CreateObstacle()
    {
        PlayerController player = FindFirstObjectByType<PlayerController>();

        if (player != null && player.gameOver)
        {
            return;
        }

        if (pool == null || spawnPoint == null)
        {
            return;
        }

        int obstacleID = GetRandomObstacleID();

        GameObject obstacle = pool.Acquire(obstacleID);

        if (obstacle == null)
        {
            return;
        }

        obstacle.transform.SetPositionAndRotation(
            spawnPoint.position,
            spawnPoint.rotation
        );

        Rigidbody rb = obstacle.GetComponent<Rigidbody>();

        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        MoveLeft moveScript = obstacle.GetComponent<MoveLeft>();

        if (moveScript != null)
        {
            moveScript.speed = obstacleSpeed;
            moveScript.obstacleType = obstacleID;
            moveScript.pool = pool;
        }
    }

    private int GetRandomObstacleID()
    {
        int obstacleID = Random.Range(0, pool.ObstacleTypeCount);

        if (pool.ObstacleTypeCount > 1)
        {
            while (obstacleID == previousObstacleID)
            {
                obstacleID = Random.Range(0, pool.ObstacleTypeCount);
            }
        }

        previousObstacleID = obstacleID;
        return obstacleID;
    }
}
