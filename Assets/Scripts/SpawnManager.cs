using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Transform spawnPoint;
    public GameObject obstaclePrefab;
    Coroutine releaseObs;

    public void StartSpawn()
    {
        InvokeRepeating(nameof(Spawn), 0, 2f);
    }

    void Spawn()
    {
        // 1.18 stop moving left when the game is over
        GameObject player = GameObject.Find("Player");
        bool isGameOver = player.GetComponent<PlayerController>().gameOver;
        if (isGameOver)
        {
            StopCoroutine(releaseObs);
            return;
        }

        int randomIndex = Random.Range(0, 3);
        var obstacle = ObstacleObjectPool.instance.Acquire(randomIndex);
        obstacle.transform.SetPositionAndRotation(spawnPoint.position, Quaternion.identity);
        releaseObs = StartCoroutine(ReleaseObstacle(obstacle, randomIndex, 3f));
    }

    IEnumerator ReleaseObstacle(GameObject obstacle, int obstacleType, float delay)
    {
        yield return new WaitForSeconds(delay);
        ObstacleObjectPool.instance.Release(obstacle, obstacleType);
    }
}
