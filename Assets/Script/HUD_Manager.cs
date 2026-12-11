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


    // HP 킬 변수 초기화
    private int currentHp;
    private int maxHp;
    private int killCount;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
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
            killText.text = $"죽인 횟수 : {killCount}";
    }
}
