using System.Collections.Generic;
using UnityEngine;

public class ObstacleObjectPool : MonoBehaviour
{
    public GameObject obstacleBarrelPrefab;
    public GameObject obstacleBarrierPrefab;
    public GameObject obstacleStoneWallPrefab;

    public int poolSize = 10;

    private List<GameObject>[] pools;
    private GameObject[] prefabs;

    public int ObstacleTypeCount
    {
        get
        {
            return prefabs != null ? prefabs.Length : 3;
        }
    }

    private void Awake()
    {
        prefabs = new GameObject[]
        {
            obstacleBarrelPrefab,
            obstacleBarrierPrefab,
            obstacleStoneWallPrefab
        };

        pools = new List<GameObject>[prefabs.Length];

        for (int type = 0; type < prefabs.Length; type++)
        {
            pools[type] = new List<GameObject>();
            FillPool(type, poolSize);
        }
    }

    private void FillPool(int obstacleType, int amount)
    {
        if (!IsKnownType(obstacleType) || prefabs[obstacleType] == null)
        {
            return;
        }

        for (int i = 0; i < amount; i++)
        {
            GameObject obstacle = CreateObstacle(obstacleType, false);
            pools[obstacleType].Add(obstacle);
        }
    }

    public GameObject Acquire(int obstacleType)
    {
        if (!IsKnownType(obstacleType))
        {
            return null;
        }

        foreach (GameObject obstacle in pools[obstacleType])
        {
            if (!obstacle.activeSelf)
            {
                obstacle.SetActive(true);
                return obstacle;
            }
        }

        GameObject extraObstacle = CreateObstacle(obstacleType, true);
        if (extraObstacle == null)
        {
            return null;
        }

        pools[obstacleType].Add(extraObstacle);
        return extraObstacle;
    }

    public void Release(GameObject obstacle, int obstacleType)
    {
        if (obstacle == null)
        {
            return;
        }

        obstacle.SetActive(false);
        obstacle.transform.SetParent(transform);

        if (IsKnownType(obstacleType) && !pools[obstacleType].Contains(obstacle))
        {
            pools[obstacleType].Add(obstacle);
        }
    }

    private GameObject CreateObstacle(int obstacleType, bool active)
    {
        if (!IsKnownType(obstacleType) || prefabs[obstacleType] == null)
        {
            return null;
        }

        GameObject obstacle = Instantiate(prefabs[obstacleType], transform);
        obstacle.SetActive(active);
        return obstacle;
    }

    private bool IsKnownType(int obstacleType)
    {
        return pools != null && obstacleType >= 0 && obstacleType < pools.Length;
    }
}
