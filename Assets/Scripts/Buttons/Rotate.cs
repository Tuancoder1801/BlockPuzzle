using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Rotate : MonoBehaviour
{
    public Text numberRotate;
    public Button bt_rotate;
    public Image ic_rotate_off;

    private int currentNumberRotate;

    private void Awake()
    {
        bt_rotate.onClick.AddListener(RotateNewBlocks); 

        ic_rotate_off.gameObject.SetActive(false);
        currentNumberRotate = 6;
        numberRotate.text = currentNumberRotate.ToString();
    }

    private void Update()
    {
        if (currentNumberRotate <= 0)
        {
            ic_rotate_off.gameObject.SetActive(true);
            return;
        }
    }

    private void RotateNewBlocks()
    {
        currentNumberRotate--;
        numberRotate.text = currentNumberRotate.ToString();
        GameManager.Instance.blockStorage.RandomNewBlock();
    }
}
