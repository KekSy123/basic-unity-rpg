using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
        private bool hasSpawned;
        private Transform player;

        public GameObject[] enemiesToSpawn;

    public int maxSpawnAmount;
    public int minSpawnAmount;

    //Range
    public float spawnRange;
    public float detectionRange;

    private void Start()
    {
        player = PlayerManager.instance.ourPlayer.transform; 
    }

    private void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);
        if (distance <= detectionRange)
        {
            if (!hasSpawned)
            {
                SpawnEnemies();
            }
        }
    }





    void SpawnEnemies ()
    {
        hasSpawned = true;
        int spawnAmount = Random.Range(minSpawnAmount, maxSpawnAmount+1);

        for (int i = 0; i < spawnAmount; i++ )
        {          
           
            //Circle
            float idk = 360f * Random.value;
            float radius = Random.Range(0f, spawnRange);

            Vector3 center = transform.position;
            Vector3 point = new Vector3(radius * Mathf.Sin(idk),0,radius * Mathf.Cos(idk));

            Vector3 spawnPoint = center + point;

            float rot = 360f * Random.value;
            Quaternion spawnRotation = Quaternion.Euler(0,rot,0);

            GameObject newEnemy = Instantiate(enemiesToSpawn[Random.Range(0, enemiesToSpawn.Length)],spawnPoint,spawnRotation) as GameObject;


        }
    
    }

    void OnDrawGizmos()
    {
        Handles.color = Color.blue;
        Handles.DrawWireArc(transform.position, transform.up, transform.right, 360, detectionRange);

        Handles.color = Color.red;
        Handles.DrawWireArc(transform.position, transform.up, transform.right, 360, spawnRange);

    }


}  
