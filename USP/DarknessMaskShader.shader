Shader "Custom/DarknessMaskShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _AmbientColor ("Ambient Color", Color) = (0.1, 0.1, 0.1, 1)
    }
    
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalRenderPipeline" "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            Name "DarknessMaskPass"
            ZWrite Off
            ZTest Always
            Cull Off
            
            // Multiply
            Blend DstColor Zero 
            
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/SpaceTransforms.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float4 _MainTex_TexelSize;
            
            CBUFFER_START(UnityPerMaterial)
                float4 _AmbientColor;
            CBUFFER_END
            
            // 전역 변수 (C#에서 셋팅)
            float4 _TargetLightSources[32]; // [x, y, z(미사용), radius]
            int _LightSourceCount;
            float4 _AimLightPosition; // [x, y, z(미사용), radius]
            float _LightRadius;
            float _CameraOrthoSize; 
            float _CameraScaleX; // (Screen.width / Screen.height) — 지금은 사용하지 않음 (보관용)
            int _DARKNESS_ACTIVE; 

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                
                #if UNITY_UV_STARTS_AT_TOP
                if(_MainTex_TexelSize.y < 0)
                    output.uv.y = 1.0 - output.uv.y;
                #endif
                
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                if (_DARKNESS_ACTIVE == 0)
                {
                    return float4(1.0, 1.0, 1.0, 1.0); 
                }
    
                // 1) 현재 픽셀의 월드 좌표 재구성 (orthographic 카메라 기준)
                float orthoSize = _CameraOrthoSize; 
                float aspect = _CameraScaleX; // C#에서 Screen.width/Screen.height 로 넣어주세요.
    
                // input.uv : 0..1
                float2 ndc = input.uv * 2.0 - 1.0; // -1..1

                // 화면의 절반 크기(월드 단위)
                float halfViewportHeight = orthoSize;
                float halfViewportWidth = orthoSize * aspect;

                // 현재 픽셀의 월드 좌표
                // _WorldSpaceCameraPos는 URP에서 제공되는 전역 변수
                float2 currentPos = _WorldSpaceCameraPos.xy + ndc * float2(halfViewportWidth, halfViewportHeight);
                
                // -------------------------------
                // IMPORTANT: 여기서부터는 **월드 좌표** 거리 계산
                // 따라서 절대적으로 aspect 보정(가로/세로 스케일링)을 넣지 않습니다.
                // -------------------------------
                float lightMask = 0.0;

                for (int i = 0; i < _LightSourceCount; i++)
                {
                    float2 lightPos = _TargetLightSources[i].xy;
                    float radius = _TargetLightSources[i].w;

                    // 월드 좌표 기준 offset (aspect 보정 제거!)
                    float2 offset = lightPos - currentPos; 
                    float dist_world = length(offset);

                    // radius: C#에서 전달된 radius가 월드 단위라면 그대로 사용
                    float effectiveRadius = (radius > 0.0001) ? radius : _LightRadius;

                    float lightIntensity = saturate(1.0 - (dist_world / effectiveRadius));
                    lightIntensity = lightIntensity * lightIntensity; // easing
                    lightMask = max(lightMask, lightIntensity);
                }

                // Aim light (raycast) - world coords
                if (_AimLightPosition.w > 0.0) 
                {
                    float2 aimPos = _AimLightPosition.xy;
                    float aimRadius = _AimLightPosition.w;
                    
                    float2 offset_aim = aimPos - currentPos;
                    float dist_aim = length(offset_aim);

                    float aimIntensity = saturate(1.0 - (dist_aim / aimRadius));
                    aimIntensity = aimIntensity * aimIntensity * aimIntensity;
                    lightMask = max(lightMask, aimIntensity);
                }

                // 3) 최종 마스크 색상
                float4 maskColor = lerp(_AmbientColor, float4(1.0,1.0,1.0,1.0), lightMask);
                return maskColor;
            }
            ENDHLSL
        }
    }
}