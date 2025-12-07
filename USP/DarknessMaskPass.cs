using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class DarknessMaskPass : ScriptableRenderPass
{
    private readonly string m_ProfilerTag = "Darkness Mask Pass";
    private Material m_DarknessMaterial;

    // 생성자
    public DarknessMaskPass(Material material)
    {
        m_DarknessMaterial = material;
        renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing;
    }

    // CommandBuffer 기반 실행 로직 (호환성 모드 활성화 시 사용)
    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        if (m_DarknessMaterial == null) return;

        ScriptableRenderer renderer = renderingData.cameraData.renderer;
        RTHandle cameraTarget = renderer.cameraColorTargetHandle;

        CommandBuffer cmd = CommandBufferPool.Get(m_ProfilerTag);

        // ⭐⭐⭐ 핵심 수정: 임시 RT 패턴으로 URP 키워드 충돌을 우회합니다. ⭐⭐⭐
        int tempTargetId = Shader.PropertyToID("_TempColorBuffer");
        cmd.GetTemporaryRT(tempTargetId, renderingData.cameraData.cameraTargetDescriptor, FilterMode.Bilinear);

        // 1. 원본 화면을 임시 RT에 복사
        cmd.Blit(cameraTarget, tempTargetId);

        // 2. 마스킹 셰이더를 임시 RT(소스)에서 최종 RT(cameraTarget)로 적용합니다.
        cmd.Blit(tempTargetId, cameraTarget, m_DarknessMaterial, 0);

        // 3. 임시 RT 해제
        cmd.ReleaseTemporaryRT(tempTargetId);

        context.ExecuteCommandBuffer(cmd);
        CommandBufferPool.Release(cmd);
    }

    // ⭐ RecordRenderGraph 관련 코드는 모두 삭제되어야 합니다.
}