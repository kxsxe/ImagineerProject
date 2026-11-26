using UnityEngine;

public class RoomManager : MonoBehaviour
{
    [Header("방 설정")]
    public bool startRoom = false;

    [Header("적 생성 설정")]
    public EnemySpawnData[] spawnSettings;

    [Header("오염된 적 설정")]
    public GameObject corruptedEnemyPrefab;
    public int corruptionThreshold = 40;
    public int highCorruptionThreshold = 70;

    [Range(0f, 1f)]
    public float corruptedSpawnChance = 0.3f;

    [Range(0f, 1f)]
    public float highCorruptedSpawnChance = 0.6f;

    [Header("문 설정")]
    public Door door;

    private int aliveEnemyCount = 0;
    private bool roomStarted = false;
    private bool roomCleared = false;

    private PlayerCorruption playerCorruption;

    void Start()
    {
        FindPlayerCorruption();

        if (door != null)
        {
            door.CloseDoor();
        }

        if (startRoom)
        {
            ActivateRoom();
        }
    }

    void FindPlayerCorruption()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            playerCorruption =
                playerObject.GetComponent<PlayerCorruption>();
        }
    }

    public void ActivateRoom()
    {
        // BGM 변경은 Door.cs에서만 처리

        if (roomStarted)
            return;

        roomStarted = true;

        if (playerCorruption == null)
        {
            FindPlayerCorruption();
        }

        if (door != null)
        {
            door.CloseDoor();
        }

        SpawnEnemies();
    }

    void SpawnEnemies()
    {
        aliveEnemyCount = 0;

        if (spawnSettings != null)
        {
            foreach (EnemySpawnData spawnData in spawnSettings)
            {
                if (spawnData == null)
                    continue;

                if (spawnData.spawnPoint == null)
                    continue;

                if (spawnData.enemyPrefab == null)
                    continue;

                GameObject prefabToSpawn =
                    spawnData.enemyPrefab;

                if (corruptedEnemyPrefab != null &&
                    playerCorruption != null)
                {
                    int corruption =
                        playerCorruption.GetCorruption();

                    float spawnChance = 0f;

                    if (corruption >= highCorruptionThreshold)
                    {
                        spawnChance =
                            highCorruptedSpawnChance;
                    }
                    else if (corruption >= corruptionThreshold)
                    {
                        spawnChance =
                            corruptedSpawnChance;
                    }

                    if (Random.value < spawnChance)
                    {
                        prefabToSpawn =
                            corruptedEnemyPrefab;
                    }
                }

                GameObject enemy = Instantiate(
                    prefabToSpawn,
                    spawnData.spawnPoint.position,
                    Quaternion.identity
                );

                EnemyHealth enemyHealth =
                    enemy.GetComponent<EnemyHealth>();

                if (enemyHealth != null)
                {
                    enemyHealth.SetRoomManager(this);
                    aliveEnemyCount++;
                }
            }
        }

        if (aliveEnemyCount == 0)
        {
            RoomClear();
        }
    }

    public void OnEnemyDead()
    {
        if (roomCleared)
            return;

        aliveEnemyCount--;

        if (aliveEnemyCount <= 0)
        {
            RoomClear();
        }
    }

    void RoomClear()
    {
        if (roomCleared)
            return;

        roomCleared = true;

        if (door != null)
        {
            door.OpenDoor();
        }
    }
}