using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [Tooltip("ESC로 열고 닫을 대상 오브젝트 (비워두면 이 스크립트가 붙은 오브젝트 사용)")]
    [SerializeField] private GameObject targetObject;

    [Tooltip("게임 시작 시 숨김 상태로 시작할지 여부")]
    [SerializeField] private bool hideOnStart = true;

    private void Awake()
    {
        Time.timeScale = 1f;

        if (targetObject == null)
        {
            targetObject = gameObject;
        }

        if (hideOnStart)
        {
            targetObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool nextState = !targetObject.activeSelf;
            targetObject.SetActive(nextState);

            if (nextState == true)
            {
                Time.timeScale = 0f;
            }
            if (nextState == false)
            {
                Time.timeScale = 1f;
            }
        }
        
    }

    public void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public string titleSceneName = "TitleMenu";
    public void LoadGameScene()
    {
        SceneManager.LoadScene(titleSceneName);
    }

    public void Resume()
    {
        targetObject.SetActive(false);
        Time.timeScale = 1f;
    }

    public string Restarting = "Game";
    public void Restart()
    {
        SceneManager.LoadScene(Restarting);
    }

}
