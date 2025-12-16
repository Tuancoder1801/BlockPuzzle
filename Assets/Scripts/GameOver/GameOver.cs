using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOver : MonoBehaviour
{
    public Text score;

    public Button bt_playAgain;

    private void Start()
    {
        score.text = GameManager.Instance.score.scoreText.text;
        bt_playAgain.onClick.AddListener(PlayAgain);
    }

    private void PlayAgain()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
