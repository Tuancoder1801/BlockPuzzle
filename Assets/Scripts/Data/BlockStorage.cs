using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockStorage : MonoBehaviour
{
    public int BlockStorageNumber;
    public GameObject bg_block;
    public BaseBlock block;

    [HideInInspector]
    public List<BaseBlock> blocks = new List<BaseBlock>();


    private void OnEnable()
    {
        GameEvents.RequestNewBlocks += RequestNewBlock;
    }

    private void OnDisable()
    {
        GameEvents.RequestNewBlocks -= RequestNewBlock;
    }

    void Start()
    {
        CreateBlocksStorage();

        RandomNewBlock();
    }

    public void RandomNewBlock()
    {
        for (int i = 0; i < blocks.Count; i++)
        {
            int blockIndex = UnityEngine.Random.Range(0, GameManager.Instance.blockData.Count);
            blocks[i].CreateBlock(GameManager.Instance.blockData[blockIndex]);
        }
    }

    private void CreateBlocksStorage()
    {
        for(int i = 0; i < BlockStorageNumber; i++)
        {
            GameObject bgBlock = Instantiate(bg_block, this.transform);
            BaseBlock baseBlock = Instantiate(block, bgBlock.transform);

            blocks.Add(baseBlock);
        }
    }

    public BaseBlock GetCurrentSelectedBlock()
    {
        for (int i = 0; i < blocks.Count; i++)
        {
            if (blocks[i].IsOnStartPosition() == false && blocks[i].IsAnyOfBlockActive())
            {
                return blocks[i];
            }
        }

        Debug.LogError("there is no block selected!");
        return null;
    }

    private void RequestNewBlock()
    {
        for (int i = 0; i < blocks.Count; i++)
        {
            var blockIndex = UnityEngine.Random.Range(0, GameManager.Instance.blockData.Count);
            blocks[i].RequestNewBlock(GameManager.Instance.blockData[blockIndex]);
        }
    }
}
