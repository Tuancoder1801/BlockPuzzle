using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HomeManager : MonoBehaviour
{
    public Button bt_play;
    public Button bt_rating;
    public Button bt_rotate;
    public Button bt_settings;

    private void Awake()
    {
        bt_play.onClick.AddListener(ClickPlayGame);
        bt_settings.onClick.AddListener(OpenSettings);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void ClickPlayGame()
    {
        SoundManager.Instance.TurnOnButtonSound();
        SceneManager.LoadScene(StaticValue.KEY_SCENE_PLAY);
    }

    private void OpenSettings()
    {
    }
}
