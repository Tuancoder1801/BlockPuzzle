using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : Singleton<SoundManager>
{
    //public AudioSource soundAudio;
    public AudioSource audioMusic;
    public AudioSource audioSfx;

    public AudioSource audioButton;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // Xóa bản sao
            return;
        }

        DontDestroyOnLoad(gameObject);
    }

    public void ToggleMusicSound()
    {
        audioMusic.mute = !audioMusic.mute;
    }

    public void ToggleSfxSound()
    {
        audioSfx.mute = !audioSfx.mute;
        audioButton.mute = !audioSfx.mute;
    }

    public void TurnOnButtonSound()
    {
        audioButton.Play();
    }
}
