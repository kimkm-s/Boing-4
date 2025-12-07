using UnityEngine;

public class RoundManager : MonoBehaviour
{
    public static RoundManager Instance;
    public GameObject User;
    private GameObject currentPlayerInstance;
    private GameObject roundContainer;

    private void Awake() => Instance = this;

    // 핵심: 이제 외부에서 호출할 때 어떤 데이터를 쓸지 넘겨받음
    public void LoadRound(RoundData data)
    {
        // 1. 기존 오브젝트 제거
        if (roundContainer != null) Destroy(roundContainer);
        if (currentPlayerInstance != null) Destroy(currentPlayerInstance);

        roundContainer = new GameObject("RoundContainer");

        // 2. 오브젝트 스폰
        SpawnObjects(data.enemyPrefabs, data.enemyPositions);
        SpawnObjects(data.obstaclePrefabs, data.obstaclePositions);
        SpawnObjects(data.wallPrefabs, data.wallPositions);

        // 3. 플레이어 스폰
        currentPlayerInstance = Instantiate(User, data.userStartPosition, Quaternion.identity);

        // 4. 몬스터 타겟 설정
        AssignTargetToMonsters();
    }

    private void AssignTargetToMonsters()
    {
        MonsterAttack[] monsters = FindObjectsOfType<MonsterAttack>();
        foreach (var monster in monsters)
        {
            monster.player = currentPlayerInstance.transform;
        }
    }

    private void SpawnObjects(GameObject[] prefabs, Vector2[] positions)
    {
        for (int i = 0; i < prefabs.Length && i < positions.Length; i++)
        {
            Instantiate(prefabs[i], positions[i], Quaternion.identity, roundContainer.transform);
        }
    }
}