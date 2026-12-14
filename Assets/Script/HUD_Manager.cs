using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance { get; private set; }

    //인스펙터 속성

    [Header("UI References")]
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text killText;
    [SerializeField] private TMP_Text ScoreText;
    [SerializeField] private TMP_Text SpecialText;


    // HP 킬 변수 초기화
    private int currentHp; // 현재 HP
    private int maxHp; // 최대 HP
    private int killCount; // 죽인 횟수 집계
    private int Score; // 점수 집계
    private int Special; // 궁극기 집계

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        UpdateScoreUi();
        UpdateSpecialUi();
    }

    // 누적 스코어 집계
    public void SetScore(int amount = 0)
    {
        Score += amount;
        UpdateScoreUi();
    }

    public void SetSpecial(int amount = 0)
    {
        Special = amount;
        UpdateSpecialUi();
    }

    // 체력 세팅 후 전송
    public void SetHealth(int current, int max)
    {
        // Mathf.Max는 (N, N) 둘중 더 큰 값을 고르는 명령어입니다.
        currentHp = Mathf.Max(0, current);
        maxHp = Mathf.Max(1, max);
        UpdateHpUi();
    }

    // 킬 갯수 추가
    public void AddKill(int amount = 1)
    {
        killCount += amount;
        UpdateKillUi();
    }

    // 스코어 업데이트
    private void UpdateScoreUi()
    {
        if (ScoreText != null)
            ScoreText.text = $"Score : {Score}";
    }

    // 궁극기 업데이트
    private void UpdateSpecialUi()
    {
        if (SpecialText != null)
            SpecialText.text = $"{Special}";
    }

    // HP 상태 업데이트
    private void UpdateHpUi()
    {
        if (hpText != null)
            hpText.text = $"체력 : {currentHp} / {maxHp}";
    }

    // 킬 업데이트
    private void UpdateKillUi()
    {
        if (killText != null)
            killText.text = $"{killCount}";
    }
}
