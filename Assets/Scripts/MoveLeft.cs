using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    public float speed = 10f;

    [HideInInspector] public int obstacleType;
    [HideInInspector] public ObstacleObjectPool pool;

    private PlayerController player;

    private void Start()
    {
        player = FindFirstObjectByType<PlayerController>();

        if (pool == null)
        {
            pool = FindFirstObjectByType<ObstacleObjectPool>();
        }
    }

    private void Update()
    {
        if (player != null && player.gameOver)
        {
            return;
        }

        transform.position += Vector3.left * speed * Time.deltaTime;

        if (transform.position.x < -15f)
        {
            if (pool != null)
            {
                pool.Release(gameObject, obstacleType);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}
