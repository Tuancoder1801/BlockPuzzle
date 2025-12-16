using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static Unity.Collections.AllocatorManager;

public class GameManager : Singleton<GameManager>
{
    public Grid gridPrefab;
    public RectTransform gridRect;
    public int columns;
    public int rows;
    public float scale;

    public GameObject layer;

    [Space]
    public List<BlockData> blockData;

    [Space]
    public BlockStorage blockStorage;

    [Space]
    public Score score;

    [Space]
    public Button bt_home;
    public Button bt_pause;
    public GameOver gameOver;
    public bool isPauseGame = false;

    public PopupSettings popupSettings;

    public AudioClip startGameSound;
    public AudioClip endGameSound;

    private Grid gridInstance;
    private bool isOverGame = false;

    private void Awake()
    {
        bt_home.onClick.AddListener(BackHome);
        bt_pause.onClick.AddListener(PauseGame);

        SoundManager.Instance.audioSfx.PlayOneShot(startGameSound);

        CreateGrid();
    }

    private void Update()
    {
        CheckIfPlayerLost();
    }

    public void CreateGrid()
    {
        gridInstance = Instantiate(gridPrefab, gridRect);
        gridInstance.transform.SetParent(gridRect);

        gridInstance.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        gridInstance.Initialize(columns, rows, scale);
    }

    private void BackHome()
    {
        SoundManager.Instance.TurnOnButtonSound();
        SceneManager.LoadScene(StaticValue.KEY_SCENE_HOME);
    }

    private void PauseGame()
    {
        isPauseGame = true;
        SoundManager.Instance.TurnOnButtonSound();
        popupSettings.gameObject.SetActive(true);
    }

    #region GameOver

    private void CheckIfPlayerLost()
    {   
        if(isOverGame)
        {
            return;
        }

        int validBlock = 0;

        for(int i = 0; i < blockStorage.blocks.Count; i++)
        {
            if (blockStorage.blocks[i].IsAnyOfBlockActive() && gridInstance.CheckIfBlockCanBePlacedOnGrid(blockStorage.blocks[i]))
            {
                validBlock++;
            }
        }

        if (validBlock == 0)
        {
            isPauseGame = true;
            isOverGame = true;
            StartCoroutine(GameOver());
        }
    }

    private IEnumerator GameOver()
    {
        yield return new WaitForSeconds(2f);

        for (int i = 0; i < gridInstance.gridBricks.Count; i++)
        {
            gridInstance.gridBricks[i].LostBrick();
        }

        yield return new WaitForSeconds(2f);

        SoundManager.Instance.audioMusic.Stop();
        SoundManager.Instance.audioSfx.PlayOneShot(endGameSound);
        gameOver.gameObject.SetActive(true);
    }

    #endregion
}
