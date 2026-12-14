using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Bgm_Manager : MonoBehaviour
{
    [Header("배경 음악 목록")]
    public List<AudioClip> bgmList = new List<AudioClip>();

    [Header("볼륨 조절 (0 ~ 100)")]
    [Range(0f, 1f)]
    public float volume = 0.3f;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.playOnAwake = true;
        audioSource.volume = volume;
    }

    private void Start()
    {
        PlayRandomBGM();
    }

    private void Update()
    {
        audioSource.volume = volume;

        if (!audioSource.isPlaying && bgmList.Count > 0)
        {
            PlayRandomBGM();
        }
    }

    public void PlayRandomBGM()
    {
        if (bgmList.Count == 0) return;

        int index = Random.Range(0, bgmList.Count);
        audioSource.clip = bgmList[index];
        audioSource.Play();
    }
}