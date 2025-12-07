using UnityEngine;

public class MapGimmickManager : MonoBehaviour
{
    [Header("현재 스테이지 설정")]
    public StageGimmickType currentGimmickType = StageGimmickType.None;

    [Header("기믹 프리팹 연결")]
    // ⭐ 프리팹을 Inspector에서 연결받을 슬롯 (Prefab)
    public DesertGimmick desertGimmickPrefab;
    public SnowGimmick snowGimmickPrefab;
    public CaveGimmick caveGimmickPrefab;

    // ⭐ 런타임에 인스턴스화된 오브젝트를 저장할 변수 (Instance)
    private DesertGimmick desertGimmickInstance;
    private SnowGimmick snowGimmickInstance;
    private CaveGimmick caveGimmickInstance;

    private void Start()
    {
        InitializeGimmicks();
    }

    private void InitializeGimmicks()
    {
        // 1. 모든 인스턴스를 삭제하고 초기화
        if (desertGimmickInstance != null) Destroy(desertGimmickInstance.gameObject);
        if (snowGimmickInstance != null) Destroy(snowGimmickInstance.gameObject);
        if (caveGimmickInstance != null) Destroy(caveGimmickInstance.gameObject);

        // 2. 현재 설정된 기믹 타입에 따라 인스턴스화 및 활성화합니다.
        switch (currentGimmickType)
        {
            case StageGimmickType.Desert_Sinking:
                if (desertGimmickPrefab != null)
                {
                    desertGimmickInstance = Instantiate(desertGimmickPrefab);

                    // ⭐ 요청하신 비활성화 -> 즉시 활성화 로직 추가
                    desertGimmickInstance.gameObject.SetActive(false);
                    desertGimmickInstance.gameObject.SetActive(true);

                    Debug.Log("사막 기믹 활성화: 서서히 가라앉는 효과 적용.");
                }
                break;

            case StageGimmickType.Snow_Freezing:
                if (snowGimmickPrefab != null)
                {
                    snowGimmickInstance = Instantiate(snowGimmickPrefab);

                    // ⭐ 요청하신 비활성화 -> 즉시 활성화 로직 추가
                    snowGimmickInstance.gameObject.SetActive(false);
                    snowGimmickInstance.gameObject.SetActive(true);

                    Debug.Log("설산 기믹 활성화: 빙결 효과 적용.");
                }
                break;

            case StageGimmickType.Cave_Darkness:
                if (caveGimmickPrefab != null)
                {
                    caveGimmickInstance = Instantiate(caveGimmickPrefab);

                    if (caveGimmickInstance != null)
                    {
                        // ⭐ 요청하신 비활성화 -> 즉시 활성화 로직 추가
                        caveGimmickInstance.gameObject.SetActive(false);
                        caveGimmickInstance.gameObject.SetActive(true);

                        Debug.Log("동굴 기믹 활성화: 어두운 효과 적용. 인스턴스 생성 성공.");
                    }
                    else
                    {
                        Debug.LogError("동굴 기믹 프리팹에서 CaveGimmick 컴포넌트를 찾을 수 없습니다!");
                    }
                }
                else
                {
                    Debug.LogError("CaveGimmick Prefab이 MapGimmickManager에 할당되지 않았습니다!");
                }
                break;

            case StageGimmickType.None:
                Debug.Log("현재 스테이지에는 특수 기믹이 없습니다.");
                break;
        }
    }

    public CaveGimmick GetCaveGimmickInstance()
    {
        return caveGimmickInstance;
    }

    // 다른 스크립트에서 현재 기믹 상태를 문의할 수 있는 Public Getter
    public StageGimmickType GetCurrentGimmickType()
    {
        return currentGimmickType;
    }
}