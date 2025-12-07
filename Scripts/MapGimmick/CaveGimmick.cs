using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;
using System.Linq;
using System.Reflection; // 이제 필요 없지만 일단 유지

public class CaveGimmick : MonoBehaviour
{
    // ⭐ 1. CustomDarknessEffectManager 참조 변수
    [Header("어둠 효과 매니저 연결")]
    public CustomDarknessEffectManager darknessManager;

    // URP Asset 변수 (이제 사용하지 않지만 Inspector 참조를 위해 유지)
    [Header("URP 설정 (사용 안함)")]
    public UniversalRenderPipelineAsset pipelineAsset;
    public string featureName = "Darkness Mask Feature";

    // ⭐⭐ 새로운 전역 셰이더 플래그 ⭐⭐
    private const string DarknessActiveProp = "_DARKNESS_ACTIVE";

    private void Awake()
    {
        if (darknessManager == null)
        {
            darknessManager = FindObjectOfType<CustomDarknessEffectManager>();
            if (darknessManager == null)
            {
                Debug.LogError("CustomDarknessEffectManager를 씬에서 찾을 수 없습니다.");
            }
        }

        // 시작 시 어둠 효과는 꺼짐 상태로 초기화합니다. (셰이더 플래그 제어)
        SetShaderDarknessActive(false);
        if (darknessManager != null) darknessManager.enabled = false;
    }

    // MapGimmickManager.SetActive(true)에 의해 호출됨
    void OnEnable()
    {
        // ⭐⭐ 이 부분이 무조건 필요합니다. ⭐⭐
        // 셰이더의 어둠 효과 플래그를 1(True)로 설정하여 활성화합니다.
        Shader.SetGlobalInt(DarknessActiveProp, 1);

        // 디버그 확인용 (필수)
        Debug.Log($"[CaveGimmick] Darkness Activated: {DarknessActiveProp} set to 1");

        // (선택) 만약 광원 계산 로직도 여기서 시작해야 한다면, 여기서 CustomDarknessEffectManager에 신호를 보냅니다.
    }

    // MapGimmickManager.SetActive(false)에 의해 호출됨
    void OnDisable()
    {
        // ⭐⭐ 게임이 끝났거나 다음 스테이지로 넘어갈 때 어둠 효과를 끕니다. ⭐⭐
        Shader.SetGlobalInt(DarknessActiveProp, 0);

        // 디버그 확인용
        Debug.Log($"[CaveGimmick] Darkness Deactivated: {DarknessActiveProp} set to 0");
    }

    // ⭐ 3. URP Render Feature 제어 로직을 셰이더 플래그 제어로 변경
    private void SetShaderDarknessActive(bool active)
    {
        // URP Asset을 직접 건드리는 모든 불안정한 Reflection 코드를 제거합니다.
        Shader.SetGlobalInt(DarknessActiveProp, active ? 1 : 0);
        Debug.Log($"Shader Flag '{DarknessActiveProp}' 활성화 상태: {active}");
    }
}