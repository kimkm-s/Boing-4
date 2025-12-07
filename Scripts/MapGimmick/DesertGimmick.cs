using System.Collections;
using UnityEngine;

public class DesertGimmick : MonoBehaviour
{
    // ⭐ 플레이어 상태 정의
    private enum PlayerState
    {
        IDLE,
        ENTERING,
        SUNK,
        EXITING
    }

    [Header("사막 기믹 설정")]
    public float animationDuration = 2.98f;   // ⭐ 179 프레임 / 60 FPS = 2.98초
    public float positionTolerance = 0.01f;

    [Header("바닥 접촉 설정")]
    public LayerMask desertGroundLayer;

    [Header("바닥 감지 설정")]
    public Transform groundCheckPoint;
    public float checkRadius = 0.1f;

    // --- Private 변수 ---
    private Rigidbody2D playerRb;
    private Collider2D playerCollider;
    private Coroutine initializationRoutine;
    private Vector2 previousPosition;
    private bool isGimmickReady = false;

    // ⭐ 플레이어 오브젝트를 저장할 변수 (파괴 시 사용)
    private GameObject playerObject;

    // 애니메이션 제어 변수
    private SpriteRenderer mainSpriteRenderer;
    private GameObject desertAnimVFXObject;
    private Animator desertVFXAnimator;

    private PlayerState playerCurrentState = PlayerState.IDLE;
    private Coroutine transitionRoutine;

    // 이름 상수 정의
    private const string DESERT_VFX_OBJECT_NAME = "Slime_desert_ani_0";
    private const string SINKING_CLIP_NAME = "DesertSink";

    // =========================================================
    // 1. 활성화 / 비활성화 
    // =========================================================

    private void OnEnable()
    {
        Debug.Log("Desert Gimmick: 작동 시작 준비.");
        initializationRoutine = StartCoroutine(InitializeGimmickDelayed());
    }

    private void OnDisable()
    {
        Debug.Log("Desert Gimmick: 작동 종료.");

        if (initializationRoutine != null) StopCoroutine(initializationRoutine);
        if (transitionRoutine != null) StopCoroutine(transitionRoutine);

        // 비활성화 시 알파값 복구 (만약 파괴되지 않았다면)
        if (mainSpriteRenderer != null) SetPlayerAlpha(1.0f);
        if (desertAnimVFXObject != null) desertAnimVFXObject.SetActive(false);

        isGimmickReady = false;
        playerCurrentState = PlayerState.IDLE;

        playerRb = null;
        playerCollider = null;
        mainSpriteRenderer = null;
        desertVFXAnimator = null;
        desertAnimVFXObject = null;
    }

    // =========================================================
    // 2. 초기화 (playerObject 할당)
    // =========================================================

    private IEnumerator InitializeGimmickDelayed()
    {
        Debug.Log("DEBUG: InitializeGimmickDelayed 시작. 'Player' 태그를 찾습니다.");
        while (playerObject == null)
        {
            playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject == null)
            {
                yield return new WaitForSeconds(0.2f);
            }
            yield return null;
        }
        Debug.Log("DEBUG: 'Player' 오브젝트 찾기 성공.");

        // 필수 컴포넌트 가져오기
        playerRb = playerObject.GetComponent<Rigidbody2D>();
        playerCollider = playerObject.GetComponent<Collider2D>();
        mainSpriteRenderer = playerObject.GetComponent<SpriteRenderer>();

        // 자식 오브젝트 찾기
        Transform groundCheckCandidate = playerObject.transform.Find("groundCheckPoint");
        Transform desertVFXT = playerObject.transform.Find(DESERT_VFX_OBJECT_NAME);

        // 최종 검사 (생략된 에러 로그는 작동한다고 가정)
        if (playerRb == null || playerCollider == null || mainSpriteRenderer == null || groundCheckCandidate == null || desertVFXT == null)
        {
            Debug.LogError("CRITICAL ERROR: 초기화 실패.");
            yield break;
        }

        groundCheckPoint = groundCheckCandidate;
        desertAnimVFXObject = desertVFXT.gameObject;
        desertVFXAnimator = desertAnimVFXObject.GetComponent<Animator>();

        if (desertVFXAnimator == null)
        {
            Debug.LogError($"ERROR: '{DESERT_VFX_OBJECT_NAME}'에 Animator 컴포넌트를 찾지 못했습니다.");
            yield break;
        }
        Debug.Log("DEBUG: 모든 컴포넌트 및 오브젝트 연결 성공.");

        // 초기 설정 완료
        desertAnimVFXObject.SetActive(false);
        previousPosition = playerRb.position;
        playerCurrentState = PlayerState.IDLE;
        isGimmickReady = true;
        Debug.Log("Desert Gimmick: 플레이어 연결 성공, 기믹 감지 시작.");
    }

    // =========================================================
    // 3. 바닥 접촉 확인 헬퍼 함수
    // =========================================================

    private bool IsOnDesertGround()
    {
        if (groundCheckPoint == null)
        {
            return playerCollider.IsTouchingLayers(desertGroundLayer);
        }

        Collider2D hit = Physics2D.OverlapCircle(groundCheckPoint.position, checkRadius, desertGroundLayer);
        return hit != null;
    }

    // ⭐⭐ 알파값 제어 헬퍼 함수 ⭐⭐
    private void SetPlayerAlpha(float alpha)
    {
        if (mainSpriteRenderer != null)
        {
            Color color = mainSpriteRenderer.color;
            color.a = alpha;
            mainSpriteRenderer.color = color;
        }
    }

    // =========================================================
    // 4. 메인 로직 (FixedUpdate: 상태 천이(Transition) 감지)
    // =========================================================

    private void FixedUpdate()
    {
        if (playerRb == null || !isGimmickReady) return;

        Vector2 currentPosition = playerRb.position;
        float distanceMoved = Vector2.Distance(currentPosition, previousPosition);

        bool isStillAndOnGround = distanceMoved < positionTolerance && IsOnDesertGround();

        // 1. 상태 천이 (Transition) 로직
        switch (playerCurrentState)
        {
            case PlayerState.IDLE:
                if (isStillAndOnGround)
                {
                    if (transitionRoutine == null)
                    {
                        transitionRoutine = StartCoroutine(HandleAnimationTransition(PlayerState.ENTERING));
                    }
                }
                break;

            case PlayerState.ENTERING:
            case PlayerState.EXITING:
                break;
        }

        previousPosition = currentPosition;
    }

    // =========================================================
    // 5. 애니메이션 처리 코루틴 (알파 제어 및 파괴)
    // =========================================================

    private IEnumerator HandleAnimationTransition(PlayerState targetState)
    {
        playerCurrentState = targetState;

        if (targetState == PlayerState.ENTERING)
        {
            // 1. 시각적 교체: ⭐⭐ 기존 스프라이트 알파값 0으로 설정 (투명하게 만들기) ⭐⭐
            SetPlayerAlpha(0f);

            // 2. VFX 활성화
            if (desertAnimVFXObject != null) desertAnimVFXObject.SetActive(true);

            // 3. 애니메이션 재생
            if (desertVFXAnimator != null)
            {
                desertVFXAnimator.Play(SINKING_CLIP_NAME);
                Debug.Log($">>> [ENTERING START] 가라앉는 애니메이션 재생 시작: {SINKING_CLIP_NAME}. {animationDuration}초 후 파괴 예정.");
            }

            // 4. 애니메이션 연출 시간만큼 지연 (2.98초 대기)
            yield return new WaitForSeconds(animationDuration);

            // 5. ⭐⭐ 파괴 직전 정리 및 파괴 실행 ⭐⭐

            // a. VFX 비활성화 (VFX 사라짐)
            if (desertAnimVFXObject != null)
            {
                desertAnimVFXObject.SetActive(false);
                Debug.Log("DESTRUCTION: VFX 애니메이션 비활성화 완료.");
            }

            // b. 기존 오브젝트 알파값 복구 (1로 설정, 이 시점에 깜빡임이 발생할 수 있으나 파괴와 동시에 진행)
            SetPlayerAlpha(1.0f);

            // c. 오브젝트 즉시 파괴 실행
            if (playerObject != null)
            {
                Debug.Log($"DESTRUCTION: {animationDuration}초 대기 완료. 플레이어 오브젝트를 파괴합니다.");
                Destroy(playerObject);
            }

            transitionRoutine = null;
            yield break;
        }
        else // EXITING 로직 (이제 사용되지 않음)
        {
            Debug.Log(">>> [EXITING START] 복귀 처리 시작.");

            if (desertAnimVFXObject != null)
            {
                desertAnimVFXObject.SetActive(false);
            }

            // 기존 오브젝트 알파값 복구
            SetPlayerAlpha(1.0f);

            playerCurrentState = PlayerState.IDLE;
            transitionRoutine = null;

            Debug.Log("Desert Gimmick: 복귀 완료. 최종 상태: IDLE!");
        }
    }
}