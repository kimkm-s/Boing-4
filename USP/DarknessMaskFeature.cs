using UnityEngine.Rendering.Universal;
using UnityEngine;

public class DarknessMaskFeature : ScriptableRendererFeature
{
    // Inspector에서 설정할 포스트 프로세싱 셰이더의 Material
    public Material darknessMaskMaterial;
    private DarknessMaskPass m_ScriptablePass;

    public override void Create()
    {
        // 셰이더 재질이 연결되어 있는지 확인
        if (darknessMaskMaterial != null)
        {
            m_ScriptablePass = new DarknessMaskPass(darknessMaskMaterial);
        }
    }

    // 렌더러에 Pass를 삽입하는 함수
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (m_ScriptablePass != null)
        {
            // ⭐ 오류를 유발하는 SetSource 호출을 제거합니다.
            // m_ScriptablePass.SetSource(renderer.cameraColorTargetHandle); // 이 줄을 제거하세요.

            // Pass에 renderer를 전달합니다. (만약 필요하다면)
            // 여기서는 제거 후, Pass 내부에서 직접 타겟을 참조하도록 하겠습니다.

            renderer.EnqueuePass(m_ScriptablePass);
        }
    }
}