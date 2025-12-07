using UnityEngine;

// 이 어트리뷰트가 있어야 우클릭 메뉴에 나타납니다.
[CreateAssetMenu(fileName = "NewStageData", menuName = "Stage/Stage Data")]
public class StageData : ScriptableObject
{
    public string stageName;
    public RoundData[] rounds;
}