using UnityEngine;
using System.Linq;

public class DarknessDataManager : MonoBehaviour
{
    [Header("조명 마스킹 설정")]
    public float lightRadius = 5f; // 밝게 만들 반경 (월드 유닛 기준)
    public float aimLightRadiusMultiplier = 1.5f; // 조준점은 더 밝게
    public LayerMask raycastLayer; // 조준 Raycast가 충돌할 2D 레이어

    private const int MAX_LIGHT_SOURCES = 10; // 셰이더로 전달할 최대 광원 수
    private GameObject[] m_TargetObjects;
    private Camera m_MainCamera;

    // 이 배열은 셰이더로 전달될 데이터입니다. (x, y, z, w=Radius)
    private Vector4[] m_LightSourceData = new Vector4[MAX_LIGHT_SOURCES];

    void Start()
    {
        m_MainCamera = Camera.main;

        // 태그를 가진 모든 오브젝트를 찾습니다. (Linq의 Concat 사용)
        m_TargetObjects = GameObject.FindGameObjectsWithTag("Player")
                          .Concat(GameObject.FindGameObjectsWithTag("Monster"))
                          .Concat(GameObject.FindGameObjectsWithTag("Goal"))
                          .ToArray();

        if (m_MainCamera == null)
        {
            Debug.LogError("Main Camera를 찾을 수 없습니다. 태그를 확인하세요.");
            enabled = false;
        }
    }

    void Update()
    {
        // 1. 타겟 오브젝트 위치 업데이트
        int currentCount = UpdateTargetPositions();

        // 2. 조준 위치 업데이트
        currentCount += HandleAimLighting(currentCount);

        // 3. GPU 전역 셰이더 변수 설정 (Custom Shader에서 이 변수들을 읽을 것입니다)
        Shader.SetGlobalVectorArray("_TargetLightSources", m_LightSourceData);
        Shader.SetGlobalInt("_LightSourceCount", currentCount);
        Shader.SetGlobalFloat("_GlobalLightRadius", lightRadius);
    }

    // Player, Monster, Goal 위치를 배열에 저장
    private int UpdateTargetPositions()
    {
        int count = 0;
        foreach (var obj in m_TargetObjects)
        {
            if (obj != null && count < MAX_LIGHT_SOURCES)
            {
                // World Position과 Radius를 Vector4에 담아 전달
                Vector3 pos = obj.transform.position;
                m_LightSourceData[count] = new Vector4(pos.x, pos.y, pos.z, lightRadius);
                count++;
            }
        }
        return count;
    }

    // 조준 위치 Raycast 처리 및 배열에 저장
    private int HandleAimLighting(int startIndex)
    {
        if (startIndex >= MAX_LIGHT_SOURCES) return 0;

        // 화면 중앙에서 Raycast를 쏨 (2D)
        Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
        Vector2 worldRayOrigin = m_MainCamera.ScreenToWorldPoint(screenCenter);

        // 2D Raycast 수행
        RaycastHit2D hit = Physics2D.Raycast(worldRayOrigin, m_MainCamera.transform.forward, 100f, raycastLayer);

        if (hit.collider != null)
        {
            Vector2 hitPoint = hit.point;
            float aimRadius = lightRadius * aimLightRadiusMultiplier;

            // 조준 위치를 LightSource 배열에 추가
            m_LightSourceData[startIndex] = new Vector4(hitPoint.x, hitPoint.y, 0f, aimRadius);
            return 1; // 1개의 광원 추가
        }

        // 충돌하지 않은 경우, 이 슬롯은 0으로 남겨두거나 비활성화 신호를 보낼 수 있습니다.
        // 여기서는 카운트를 늘리지 않고 끝냅니다.
        return 0;
    }
}