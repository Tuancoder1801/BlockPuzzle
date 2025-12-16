using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Score : MonoBehaviour
{   
    public Text scoreText;
    public Text bestScoreText;

    public AudioClip countScoreSound;

    private int currentScore;
    private int bestScore;
    private int displayScore;
    private int displayBestScore;

    private bool isAnimatingScore = false;
    private bool isAnimatingBestScore = false;

    private void Awake()
    {   
        bestScore = PlayerPrefs.GetInt(StaticValue.KEY_SAVE_BEST_SCORE, 0);
        currentScore = 0; 
        displayScore = 0;
        displayBestScore = bestScore;

        scoreText.text = displayScore.ToString();
        bestScoreText.text = displayBestScore.ToString();
    }

    public void AddScore(int score)
    {
        currentScore += score;
        StartCoroutine(IncrementScore());
        CheckBestScore();
    }

    private IEnumerator IncrementScore()
    {
        if (isAnimatingScore) yield break;
        isAnimatingScore = true;

        SoundManager.Instance.audioSfx.PlayOneShot(countScoreSound);

        while (displayScore < currentScore)
        {
            displayScore++;
            scoreText.text = displayScore.ToString();

            yield return new WaitForSeconds(0.1f);
        }

        isAnimatingScore = false;
    }

    private void CheckBestScore()
    {
        if(currentScore > bestScore)
        {
            bestScore = currentScore;
            bestScoreText.text = bestScore.ToString();
            StartCoroutine(IncrementBestScore());
            PlayerPrefs.SetInt(StaticValue.KEY_SAVE_BEST_SCORE, bestScore);
            PlayerPrefs.Save();
        }
    }

    private IEnumerator IncrementBestScore()
    {
        if (isAnimatingBestScore) yield break;
        isAnimatingBestScore = true;

        SoundManager.Instance.audioSfx.PlayOneShot(countScoreSound);

        while (displayBestScore < bestScore)
        {
            displayBestScore++;
            bestScoreText.text = displayBestScore.ToString();
            yield return new WaitForSeconds(0.1f);
        }

        isAnimatingBestScore = false;
    }
}
