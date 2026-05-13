using System.Collections;
using UnityEngine;

public class TreasureRoom : MonoBehaviour
{
    [Header("Spawn Point")]
    [SerializeField]private Transform[] spawnPoint;

    [Header("Wave 1 Enemies")]
    [SerializeField]private GameObject[] wave1Enemies;

    [Header("Wave 2 Enemies")]
    [SerializeField]private GameObject[] wave2Enemies;

    [SerializeField]private GameObject climbOrbPrefab;
    [SerializeField]private Transform climbOrbSpawnPoint;

    private int wave1AliveEnemies;
    private int wave2AliveEnemies;
    private bool roomStarted;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (roomStarted) return;
        if (collision.CompareTag("Player"))
        {
            roomStarted = true;
            StartCoroutine(RoomRoutine());
        }
    }

    IEnumerator RoomRoutine()
    {
        yield return new WaitForSeconds(2);

        yield return StartCoroutine(Wave1Spawn(wave1Enemies, spawnPoint));

        yield return new WaitForSeconds(2);

        yield return StartCoroutine(Wave2Spawn(wave2Enemies, spawnPoint));

        yield return new WaitForSeconds(1);

        Instantiate(climbOrbPrefab, climbOrbSpawnPoint.position, Quaternion.identity);
    }

    IEnumerator Wave1Spawn(GameObject[] wave, Transform[] position)
    {
        wave1AliveEnemies = wave.Length;

        for(int i = 0; i < wave.Length; i++)
        {
            GameObject enemy = Instantiate(wave[i], position[i].position, Quaternion.identity);
            enemy.GetComponent<EnemyHealth>().OnEnemyDeath += EnemyDead;
        }

        while (wave1AliveEnemies > 0)
        {
            yield return null;
        }

        void EnemyDead()
        {
            wave1AliveEnemies--;
        }
    }

    IEnumerator Wave2Spawn(GameObject[] wave, Transform[] position)
    {
        wave2AliveEnemies = wave.Length;

        for (int i = 0; i < wave.Length; i++)
        {
            GameObject enemy = Instantiate(wave[i], position[i].position, Quaternion.identity);
            enemy.GetComponent<EnemyHealth>().OnEnemyDeath += EnemyDead;
        }

        while (wave2AliveEnemies > 0)
        {
            yield return null;
        }

        void EnemyDead()
        {
            wave2AliveEnemies--;
        }
    }
}
