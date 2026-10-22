using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject invaderPrefab;
    [SerializeField] private float invaderInterval = 3.5f;
    [SerializeField] private GameObject invaderLPrefab;
    [SerializeField] private float invaderIntervalL = 7f;
    [SerializeField] private GameObject invaderSPrefab;
    [SerializeField] private float invaderIntervalS = 10f;
    private bool _level2 = false;
    private bool _level3 = false;

    void Start()
    {
        if (GameBehavior.Instance.State == Utilities.GameState.Play)
            StartCoroutine(spawnEnemy(invaderInterval, invaderPrefab));
    }
 
    // Update is called once per frame
    void Update()
    {
        if (GameBehavior.Instance.State == Utilities.GameState.Pause)
            StopAllCoroutines();
        if ((GameBehavior.Instance.Score >= 10) && !_level2)
        {
            Level2();
        }
        if ((GameBehavior.Instance.Score >= 50) && !_level3)
        {
            Level3();
        }
    }

    private void Level2()
    {
        StartCoroutine(spawnEnemyL(invaderIntervalL, invaderLPrefab));
        _level2 = true;
    }

    private void Level3()
    {
        StartCoroutine(spawnEnemyS(invaderIntervalS, invaderSPrefab));
        _level3 = true;
    }

    private IEnumerator spawnEnemy(float interval, GameObject enemy)
    {
        yield return new WaitForSeconds(interval);
        GameObject newEnemy = Instantiate(enemy, new Vector3(Random.Range(-2f, 2), 5, Random.Range(-10f, 10)),
            Quaternion.identity);
        StartCoroutine(spawnEnemy(interval, enemy));
    }
    private IEnumerator spawnEnemyL(float interval, GameObject enemyL)
    {
        yield return new WaitForSeconds(interval);
        GameObject newEnemyL = Instantiate(enemyL, new Vector3(Random.Range(-1f, 1), 5, Random.Range(-5f, 5)),
            Quaternion.identity);
        StartCoroutine(spawnEnemyL(interval, enemyL));
    }
    private IEnumerator spawnEnemyS(float interval, GameObject enemyS)
    {
        yield return new WaitForSeconds(interval);
        GameObject newEnemyS = Instantiate(enemyS, new Vector3(Random.Range(-1f, 1), 5, Random.Range(-5f, 5)),
            Quaternion.identity);
        StartCoroutine(spawnEnemyL(interval, enemyS));
    }
}
