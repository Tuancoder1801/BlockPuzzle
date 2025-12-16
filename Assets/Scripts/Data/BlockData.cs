using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
[System.Serializable]

public class BlockData : ScriptableObject
{
    [System.Serializable]
    public class Row 
    {
        public bool[] colunms;
        private int size = 0;

        public Row() { }

        public Row(int size)
        {
            CreateRow(size);
        }

        public void CreateRow(int size)
        {
            this.size = size;
            colunms = new bool[this.size];
            ClearRow();
        }

        public void ClearRow()
        {
            for(int i = 0; i < size; i++)
            {
                colunms[i] = false;
            }
        }
    }

    public int colunms = 0;
    public int rows = 0;
    public Row[] board;

    public void Clear()
    {
        for(int i = 0; i < rows; i++)
        {
            board[i].ClearRow();
        }
    }

    public void CreateNewBoard()
    {
        board = new Row[rows];

        for(int i = 0; i < rows; i++)
        {
            board[i] = new Row(colunms);
        }    
    }
}
