using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Grid : MonoBehaviour
{
    public int colunms = 0;
    public int rows = 0;
    public GridBrick gridBrick;
    public float squareScale = 0.5f;

    [HideInInspector]
    public List<GridBrick> gridBricks = new List<GridBrick>();

    private void OnEnable()
    {
        GameEvents.checkBlockPlaced += CheckBlockPlaced;
    }

    private void OnDisable()
    {
        GameEvents.checkBlockPlaced -= CheckBlockPlaced;
    }

    private void Awake()
    {
    }

    public void Initialize(int columns, int rows, float brickScale)
    {
        this.colunms = columns;
        this.rows = rows;
        this.squareScale = brickScale;
        CreateGrid();
    }

    private void CreateGrid()
    {
        int brickIndex = 0; 

        for (int i = 0; i < rows * colunms; i++)
        {
            GridBrick square = Instantiate(gridBrick, this.transform);
            square.transform.localScale = new Vector3(squareScale, squareScale, squareScale);
            square.brickIndex = brickIndex;
            gridBricks.Add(square);

            brickIndex++;
        }
    }

    private void CheckBlockPlaced()
    {
        List<int> blockIndexes = new List<int>();

        for (int i = 0; i < gridBricks.Count; i++)
        {
            if (gridBricks[i].select && !gridBricks[i].brickOccupied)
            {
                blockIndexes.Add(gridBricks[i].brickIndex);
                gridBricks[i].select = false;
            }
        }

        BaseBlock currentSelectBlock = GameManager.Instance.blockStorage.GetCurrentSelectedBlock();
        if (currentSelectBlock == null) return;

        if(currentSelectBlock.totalBlockNumber == blockIndexes.Count)
        {
            foreach (var blockIndex in blockIndexes) 
            {
                gridBricks[blockIndex].GetComponent<GridBrick>().PlaceBlockOnBoard();

                GameManager.Instance.score.AddScore(1);
            }

            var blockLeft = 0;

            foreach(var block in GameManager.Instance.blockStorage.blocks)
            {
                if(block.IsOnStartPosition() && block.IsAnyOfBlockActive())
                {
                    blockLeft++;
                }
            }

            if (blockLeft == 0)
            {
                GameEvents.RequestNewBlocks();
            }
            else
            {
                GameEvents.SetBlockInative();
            }
        }
        else
        {
            GameEvents.MoveBlockToStartPosition();
        }
        

        CheckFullLines();
    }

    private void CheckFullLines()
    {
        for(int row = 0; row < rows; row++)
        {
            bool isRowFull = true;

            for(int col = 0; col < colunms; col++)
            {
                int index = row * colunms + col;

                if (!gridBricks[index].brickOccupied)
                {
                    isRowFull = false;
                    break;
                }
            }

            if (isRowFull) 
            {
                ClearRow(row);
            }
        }

        for (int col = 0; col < colunms; col++)
        {
            bool isColumnFull = true;

            for (int row = 0; row < rows; row++)
            {
                int index = row * colunms + col;
                if (!gridBricks[index].brickOccupied)
                {
                    isColumnFull = false;
                    break;
                }
            }

            if (isColumnFull)
            {
                ClearColumn(col);
            }
        }
    }

    private void ClearRow(int row)
    {
        for (int col = 0; col < colunms; col++)
        {
            int index = row * colunms + col;

            if (gridBricks[index].brickOccupied)
            {
                gridBricks[index].ClearBrick();
                GameManager.Instance.score.AddScore(1);
            }
        }
    }

    private void ClearColumn(int col)
    {
        for (int row = 0; row < rows; row++)
        {
            int index = row * colunms + col;
            if (gridBricks[index].brickOccupied)
            {
                gridBricks[index].ClearBrick();
                GameManager.Instance.score.AddScore(1);
            }
        }
    }

    public bool CheckIfBlockCanBePlacedOnGrid(BaseBlock currentBlock)
    {
        var currentBlockData = currentBlock.currentBlockData;
        var blockColumns = currentBlockData.colunms;
        var blockRows = currentBlockData.rows;

        List<int> blockList = new List<int>();

        int blockIndex = 0;

        for(int rowIndex = 0; rowIndex < blockRows; rowIndex++)
        {
            for(int columnIndex = 0; columnIndex < blockColumns; columnIndex++)
            {
                if (currentBlockData.board[rowIndex].colunms[columnIndex])
                {
                    blockList.Add(blockIndex);
                }

                blockIndex++;
            }
        }

        if(currentBlock.totalBlockNumber != blockList.Count)
            return false;


        for (int row = 0; row <= this.rows - blockRows; row++)
        {
            for (int column = 0; column <= this.colunms - blockColumns; column++)
            {
                bool canPlace = true;

                // Kiểm tra từng ô bên trong mảnh ghép
                foreach (var block in blockList)
                {
                    int targetRow = row + block / blockColumns;
                    int targetColumn = column + block % blockColumns;

                    // Nếu ô không hợp lệ hoặc đã bị chiếm, không thể đặt mảnh ghép
                    if (!IsCellEmpty(targetRow, targetColumn))
                    {
                        canPlace = false;
                        break;
                    }
                }

                // Nếu có ít nhất một vị trí đặt được, trả về true
                if (canPlace)
                    return true;
            }
        }

        // Nếu không có vị trí nào đặt được, trả về false
        return false;
    }

    private bool IsCellEmpty(int row, int column)
    {
        // Kiểm tra nếu chỉ số nằm ngoài phạm vi lưới
        if (row < 0 || row >= rows || column < 0 || column >= colunms)
            return false;

        int index = row * colunms + column;

        // Kiểm tra trạng thái của ô
        return !gridBricks[index].brickOccupied;
    }
}