using UnityEngine;

public class StageManager : MonoBehaviour
{
    public static StageManager Instance;

    public StageData[] stages; // 계층화된 데이터 구조
    private int currentStageIndex = 0;
    private int currentRoundIndex = 0;

    private void Awake() => Instance = this;

    private void Start()
    {
        StartStage(0); // 첫 스테이지 시작
    }

    public void StartStage(int index)
    {
        currentStageIndex = index;
        currentRoundIndex = 0;
        LoadCurrentRound();
    }

    public void LoadNextRound()
    {
        currentRoundIndex++;

        // 현재 스테이지의 라운드를 다 깼는지 체크
        if (currentRoundIndex >= stages[currentStageIndex].rounds.Length)
        {
            StartNextStage();
        }
        else
        {
            LoadCurrentRound();
        }
    }

    private void StartNextStage()
    {
        currentStageIndex++;
        if (currentStageIndex >= stages.Length)
        {
            Debug.Log("모든 스테이지 클리어!");
            GameManager.Instance.OnWin();
        }
        else
        {
            currentRoundIndex = 0;
            LoadCurrentRound();
        }
    }

    private void LoadCurrentRound()
    {
        // 데이터만 꺼내서 RoundManager에게 "이거 그려줘"라고 명령
        RoundData data = stages[currentStageIndex].rounds[currentRoundIndex];
        RoundManager.Instance.LoadRound(data);
    }
}