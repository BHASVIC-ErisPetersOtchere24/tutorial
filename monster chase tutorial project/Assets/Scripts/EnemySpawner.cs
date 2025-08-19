using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject[] monsterReference;

    private GameObject spawnedMonster;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnMonsters());
    }

    private IEnumerator SpawnMonsters()
    {
        while (true) {
            yield return new WaitForSeconds(Random.Range(1, 5));

            spawnedMonster = Instantiate(monsterReference[Random.Range(0, monsterReference.Length)]);
            int side = Random.Range(0, 2);
            int enemySpeed = Random.Range(4, 10);
            int xPos;

            if (side == 0)
            {
                xPos = -70;
            } else {
                xPos = 68;
                enemySpeed = -enemySpeed;
                spawnedMonster.GetComponent<SpriteRenderer>().flipX = true;
            }

            spawnedMonster.transform.position = new Vector3(xPos, -2.8f, 0);
            spawnedMonster.GetComponent<Enemy>().SetSpeed(enemySpeed);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
