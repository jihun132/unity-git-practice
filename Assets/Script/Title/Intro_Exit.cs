using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class Intro_Exit : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private string nextSceneName = "TitleMenu";

    private void Awake()
    {
        if (videoPlayer == null)
        {
            videoPlayer = GetComponent<VideoPlayer>();
        }
    }

    private void OnEnable()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached += OnVideoFinished;
        }
    }

    private void OnDisable()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoFinished;
        }
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        // 루프가 켜져 있으면 loopPointReached가 발생해도 재생이 이어지므로 끄는 것이 안전합니다.
        vp.isLooping = false;
        SceneManager.LoadScene(nextSceneName);
    }
}
