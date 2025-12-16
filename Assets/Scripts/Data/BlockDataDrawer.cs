using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(BlockData), false)]
[CanEditMultipleObjects]

public class BlockDataDrawer : Editor
{
    private BlockData blockDataInstance => target as BlockData;

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        ClearBoardButton();
        EditorGUILayout.Space();

        DrawColunmsInputFields();
        EditorGUILayout.Space();

        if(blockDataInstance.board != null && blockDataInstance.colunms > 0 && blockDataInstance.rows > 0)
        {
            DrawBoardTable();
        }

        if(GUI.changed)
        {
            EditorUtility.SetDirty(blockDataInstance);
        }
    }

    private void ClearBoardButton()
    {
        if(GUILayout.Button("Clear Board"))
        {
            blockDataInstance.Clear();
        }
    }

    private void DrawColunmsInputFields()
    {
        var colunmsTemp = blockDataInstance.colunms;
        var rowsTemp = blockDataInstance.rows;

        blockDataInstance.colunms = EditorGUILayout.IntField("Colunms", blockDataInstance.colunms);
        blockDataInstance.rows = EditorGUILayout.IntField("Rows", blockDataInstance.rows);

        if((blockDataInstance.colunms != colunmsTemp || blockDataInstance.rows != rowsTemp) &&
            blockDataInstance.colunms > 0 && blockDataInstance.rows > 0)
        {
            blockDataInstance.CreateNewBoard();
        }
    }

    private void DrawBoardTable()
    {
        var tableStyle = new GUIStyle("box");
        tableStyle.padding = new RectOffset(10, 10, 10, 10);
        tableStyle.margin.left = 32;

        var headerColunmStyle = new GUIStyle();
        headerColunmStyle.fixedWidth = 65;
        headerColunmStyle.alignment = TextAnchor.MiddleCenter;

        var rowStyle = new GUIStyle();
        rowStyle.fixedHeight = 25;
        rowStyle.alignment = TextAnchor.MiddleCenter;

        var dataFieldStyle = new GUIStyle(EditorStyles.miniButtonMid);
        dataFieldStyle.normal.background = Texture2D.grayTexture;
        dataFieldStyle.onNormal.background = Texture2D.whiteTexture;

        for(int i = 0; i < blockDataInstance.rows; i++)
        {
            EditorGUILayout.BeginHorizontal(headerColunmStyle);

            for(int j = 0; j < blockDataInstance.colunms; j++)
            {
                EditorGUILayout.BeginHorizontal(rowStyle);
                var data = EditorGUILayout.Toggle(blockDataInstance.board[i].colunms[j], dataFieldStyle);
                blockDataInstance.board[i].colunms[j] = data;
                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndHorizontal();
        }
    }
}
