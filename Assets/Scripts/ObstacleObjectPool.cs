using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleObjectPool : MonoBehaviour
{
    public GameObject obstacleBarrelPrefab;
    public GameObject obstacleBarrierPrefab;
    public GameObject obstacleStoneWallPrefab;
    public int poolSize = 10;

    private List<GameObject> obstacleBarrelPool;
    private List<GameObject> obstacleBarrierPool;
    private List<GameObject> obstacleStoneWallPool;

    public static ObstacleObjectPool instance;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(this.gameObject);
            return;
        } 

        DontDestroyOnLoad(gameObject);
        instance = this;

        obstacleBarrelPool = new List<GameObject>();
        obstacleBarrierPool = new List<GameObject>();
        obstacleStoneWallPool = new List<GameObject>();
    }

    private IEnumerator Start() 
    {
        for (int i = 0; i < poolSize; i++)
        {
            CreateNewObstacle(obstacleBarrelPrefab, obstacleBarrelPool);
            CreateNewObstacle(obstacleBarrierPrefab, obstacleBarrierPool);
            CreateNewObstacle(obstacleStoneWallPrefab, obstacleStoneWallPool);

            if (i % 20 == 0)
            {
                yield return null;
            }
        }

        FindFirstObjectByType<SpawnManager>().StartSpawn();
    }

    void CreateNewObstacle(GameObject prefab, List<GameObject> pool)
    {
        var obstaclePrefab = Instantiate(prefab);
        obstaclePrefab.SetActive(false);
        pool.Add(obstaclePrefab);
    }

    public GameObject Acquire(int obstacleType)
    {
        var obstacle = GetPool(obstacleType)[0];
        GetPool(obstacleType).RemoveAt(0);
        obstacle.SetActive(true);
        return obstacle;
    }

    public void Release(GameObject obstacle, int obstacleType)
    {
        GetPool(obstacleType).Add(obstacle);
        obstacle.SetActive(false);
    }

    List<GameObject> GetPool(int obstacleType)
    {
        return obstacleType switch
        {
            0 => obstacleBarrelPool,
            1 => obstacleBarrierPool,
            2 => obstacleStoneWallPool,
            _ => null
        };
    }
}
