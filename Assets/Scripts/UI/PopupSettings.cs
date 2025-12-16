using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PopupSettings : MonoBehaviour
{
    public Button bt_music;
    public Button bt_sfx;
    public Button bt_resume;
    public Button bt_retry;

    private void Awake()
    {
        bt_retry.onClick.AddListener(ReloadScene);
        bt_resume.onClick.AddListener(ResumeGamePlay);
        bt_music.onClick.AddListener(SoundManager.Instance.ToggleMusicSound);
        bt_sfx.onClick.AddListener(SoundManager.Instance.ToggleSfxSound);
    }

    private void ReloadScene()
    {
        SoundManager.Instance.TurnOnButtonSound();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void ResumeGamePlay()
    {
        gameObject.SetActive(false);
        SoundManager.Instance.TurnOnButtonSound();
        GameManager.Instance.isPauseGame = false;
    }
}
