using System.Collections;
using System.Collections.Generic;
using UnityEngine;


#region Script Summary
//--------------------------------------
//this script is spawning enemies in waves
//--------------------------------------
#endregion

public class Spawner : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public bool infinite;
        public int enemyCount;
        public float timeBetweenSpawn;
        public float moveSpeed;
        public int hitsToKillPlayer;
        public float enemyHealth;
        public Color skinColor;
    }

    #region Variable Declaration
    //--------------------------------------

    public bool devMode;
    public Wave[] waves;
    public Enemy enemy;
    public Material tileMatColor;

    public event System.Action<int> OnNewWave;

    LivingEntity playerEntity;
    Transform playerT;

    Wave currentWave;
    int currentWaveNumber = 0;

    int enemiesRemainingToSpawn;
    int enemiesRemainingAlive;
    float nextSpawnTime;
    MapGenerator map;

    float timeBetweenCampingChecks = 2f;
    float campThresholdDistance = 1.5f;
    float nextCampCheckTime;
    Vector3 campPositionOld;
    bool isCamping;
    bool isDisabled;

    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------
    
	void Awake()
	{
        playerEntity = FindObjectOfType<Player>();
        playerT = playerEntity.transform;
        map = FindObjectOfType<MapGenerator>();
        playerEntity.OnDeath += OnPlayerDeath;
        nextCampCheckTime = timeBetweenCampingChecks + Time.time;
        campPositionOld = playerT.position;
	}

    void Start()
    {
        NextWave();
    }

    void Update () 
	{
        if (!isDisabled)
        {
            if (Time.time > nextCampCheckTime)
            {
                nextCampCheckTime = Time.time + timeBetweenCampingChecks;
                isCamping = Vector3.Distance(playerT.position, campPositionOld) < campThresholdDistance;
                campPositionOld = playerT.position;
            }

            if ((enemiesRemainingToSpawn > 0 || currentWave.infinite) && Time.time > nextSpawnTime)
            {
                nextSpawnTime = Time.time + currentWave.timeBetweenSpawn;
                enemiesRemainingToSpawn--;
                StartCoroutine("SpawnEnemy");
            }
        }
        if (devMode)
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                StartCoroutine(DevMode());
            }
        }
	}

    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------
    
    IEnumerator DevMode()
    {
        StopCoroutine("SpawnEnemy");
        yield return new WaitForSeconds(1);
        foreach (var enemy in FindObjectsOfType<Enemy>())
        {
            Destroy(enemy.gameObject);
        }
        //yield return null;
        NextWave();
    }

    void ResetPlayerPosition()
    {
        playerT.position = map.GetTileFromPositon(Vector3.zero).position + Vector3.up * 3;
    }

    IEnumerator SpawnEnemy()
    {
        float spawnDelay = 1;
        float tileFlashSpeed = 4;
        Transform spawnTile = map.GetRandomOpenTile();
        if (!spawnTile)
            yield break;
        if (isCamping)
        {
            spawnTile = map.GetTileFromPositon(playerT.position);
        }

        Material tileMat = spawnTile.GetComponent<Renderer>().material;
        Color initialColor = tileMatColor.color;
        Color flashColor = Color.red;
        float spawnTimer = 0;

        while (spawnTimer < spawnDelay)
        {
            tileMat.color = Color.Lerp(initialColor,flashColor,Mathf.PingPong(spawnTimer * tileFlashSpeed, 1));
            spawnTimer += Time.deltaTime;
            yield return null;
        }

        Enemy spawnedEnemy = Instantiate(enemy, spawnTile.position + Vector3.up, Quaternion.identity);
        spawnedEnemy.OnDeath += OnEnemyDeath;
        spawnedEnemy.SetCharacteristics(currentWave.moveSpeed,
            currentWave.hitsToKillPlayer, currentWave.enemyHealth, currentWave.skinColor);
    }

    void NextWave()
    {
        if (currentWaveNumber > 0)
            AudioManager.instance.PlaySound2D("Level Complete");

        currentWaveNumber++;

        if (currentWaveNumber <= waves.Length)
        {
            currentWave = waves[currentWaveNumber - 1];
            enemiesRemainingToSpawn = currentWave.enemyCount;
            enemiesRemainingAlive = currentWave.enemyCount;

            OnNewWave?.Invoke(currentWaveNumber);
            ResetPlayerPosition();
        }
    }

    void OnEnemyDeath()
    {
        enemiesRemainingAlive--;

        if(enemiesRemainingAlive <= 0)  NextWave();
    }

    void OnPlayerDeath()
    {
        isDisabled = true;
    }

    //--------------------------------------
    #endregion
}
