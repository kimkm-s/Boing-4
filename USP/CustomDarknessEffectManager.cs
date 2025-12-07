using UnityEngine;
using System.Linq;
// using [플레이어 컴포넌트 이름]; // 필요한 경우 추가

public class CustomDarknessEffectManager : MonoBehaviour
{
    [Header("조명 설정")]
    public Camera mainCamera;
    public LayerMask raycastLayer;
    public float lightRadius = 5.0f;

    [Header("광원 타겟 (씬 검색 전용)")]
    // 이 변수는 Inspector에 프리팹을 할당하지 마십시오.
    // 스크립트가 씬에서 직접 Player 인스턴스를 찾습니다.
    private GameObject playerInstance;

    // Shader에서 접근할 전역 변수 이름
    private const string LightSourcesProp = "_TargetLightSources";
    private const string LightCountProp = "_LightSourceCount";
    private const string AimLightProp = "_AimLightPosition";
    private const string LightRadiusProp = "_LightRadius";

    private const string CameraOrthoSizeProp = "_CameraOrthoSize";

    private const string CameraScaleXProp = "_CameraScaleX"; // ⭐ 새 상수 추가

    void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        // ⭐⭐⭐ 핵심 수정: 씬에 있는 'Player' 태그를 가진 인스턴스를 강제로 찾습니다. ⭐⭐⭐
        // Inspector에 할당하는 방식 대신, 스크립트가 씬 인스턴스를 직접 책임집니다.
        GameObject foundPlayer = GameObject.FindGameObjectWithTag("Player");
        if (foundPlayer != null)
        {
            playerInstance = foundPlayer;
        }
        else
        {
            Debug.LogError("CustomDarknessEffectManager: 씬에서 'Player' 태그를 가진 오브젝트를 찾을 수 없습니다. 태그를 확인하거나 오브젝트가 씬에 있는지 확인하세요.");
        }
        // ⭐⭐⭐ End of core fix ⭐⭐⭐

        // Ambient Light 강제 설정 로직 (이전 단계에서 최종 해결을 위해 남겨둠)
        RenderSettings.ambientLight = Color.white;
        RenderSettings.ambientIntensity = 1.0f;
    }

    void LateUpdate()
    {
        // ⭐⭐⭐ 수정: playerObject 대신 playerInstance를 사용합니다. ⭐⭐⭐
        if (playerInstance == null)
        {
            // 새로운 라운드에서 생성된 'Player' 태그를 가진 오브젝트를 찾습니다.
            playerInstance = GameObject.FindGameObjectWithTag("Player");

            if (playerInstance != null)
            {
                Debug.Log("새로운 플레이어 오브젝트를 찾아서 광원 효과를 다시 연결했습니다.");
            }
        }
        // ⭐⭐⭐ 핵심 로직 끝 ⭐⭐⭐

        // 1. 플레이어 광원 위치 수집 및 배열 생성
        Vector4[] lightSources = new Vector4[1];
        int actualCount = 0;

        // ⭐ 수정: playerInstance를 사용하여 위치를 가져옵니다.
        if (playerInstance != null && playerInstance.activeInHierarchy)
        {
            Vector3 pos = playerInstance.transform.position;
            lightSources[0] = new Vector4(pos.x, pos.y, 0f, lightRadius);
            actualCount = 1;
        }

        // 2. GPU에 광원 데이터 전달
        Shader.SetGlobalVectorArray(LightSourcesProp, lightSources);
        Shader.SetGlobalInt(LightCountProp, actualCount);

        // 3. 조준 위치 Raycast 및 전달
        if (mainCamera != null)
        {
            HandleAimLighting();
        }
        else
        {
            Shader.SetGlobalVector(AimLightProp, Vector4.zero);
        }

        // 4. 공통 반경 전달
        Shader.SetGlobalFloat(LightRadiusProp, lightRadius);

        if (mainCamera != null)
        {
            // ⭐⭐ 1. 카메라의 실제 뷰포트 비율을 사용하세요.
            float aspectRatio = (float)Screen.width / Screen.height;
            Shader.SetGlobalFloat(CameraScaleXProp, aspectRatio);
        }
    }

    void HandleAimLighting()
    {
        Vector3 screenCenter = new Vector3(0.5f, 0.5f, 0f);
        Vector2 rayOrigin = mainCamera.ViewportToWorldPoint(screenCenter);

        RaycastHit2D hit = Physics2D.Raycast(rayOrigin, mainCamera.transform.forward, 100f, raycastLayer);

        Vector4 aimLight;
        if (hit.collider != null)
        {
            Vector2 hitPoint = hit.point;
            aimLight = new Vector4(hitPoint.x, hitPoint.y, 0, lightRadius * 1.5f);
        }
        else
        {
            aimLight = Vector4.zero;
        }

        Shader.SetGlobalVector(AimLightProp, aimLight);
    }
}