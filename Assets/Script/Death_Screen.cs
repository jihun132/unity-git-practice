using UnityEngine;
using UnityEngine.SceneManagement;

public class Death_Screen : MonoBehaviour
{
    public static Death_Screen Instance { get; private set; }

    [Header("숨길/표시할 화면 루트 오브젝트")]
    [Tooltip("비워두면 이 스크립트가 붙은 오브젝트 자신을 제어합니다.")]
    public GameObject screenRoot;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (screenRoot == null)
        {
            screenRoot = gameObject;
        }

        Hide();
    }

    public void Hide()
    {
        screenRoot.SetActive(false);
    }

    public void Show()
    {
        screenRoot.SetActive(true);
        Time.timeScale = 0f;
        // Death_Screen 전용 연출이 있다면 여기에 추가
        // 예: 점수 갱신, 페이드 인 코루틴 시작, 커서 활성화 등
    }
}
