using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    float spawnDistance = 12f;
    float nextEnemy = 1; // Waktu tunggu musuh pertama muncul

    void Update()
    {
        nextEnemy -= Time.deltaTime;

        if(nextEnemy <= 0)
        {
            // 1. TENTUKAN KECEPATAN SPAWN BERDASARKAN LEVEL
            float currentSpawnDelay = 4f; // Default Level 1 (Lambat)

            // Membaca level dari PlayerSpawner
            if (PlayerSpawner.instance != null) {
                if (PlayerSpawner.instance.currentLevel == 2) {
                    currentSpawnDelay = 2.5f; // Level 2 (Sedang)
                } 
                else if (PlayerSpawner.instance.currentLevel == 3) {
                    currentSpawnDelay = 1f;   // Level 3 (Sangat Cepat/Susah)
                }
            }

            // 2. RESET TIMER DENGAN KECEPATAN LEVEL SAAT INI
            nextEnemy = currentSpawnDelay;

            // 3. MUNCULKAN MUSUH
            Vector3 offset = Random.onUnitSphere;
            offset.z = 0;
            offset = offset.normalized * spawnDistance;

            Instantiate(enemyPrefab, transform.position + offset, Quaternion.identity);
        }
    }
}