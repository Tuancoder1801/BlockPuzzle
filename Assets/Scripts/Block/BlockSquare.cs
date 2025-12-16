using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BlockSquare : MonoBehaviour
{   
    public Image highlightImage;

    private void Start()
    {
        highlightImage.gameObject.SetActive(false);
    }

    public void DeactivateBlock()
    {
        gameObject.GetComponent<BoxCollider2D>().enabled = false;
        gameObject.SetActive(false);
    }

    public void ActivateBlock()
    {
        gameObject.GetComponent<BoxCollider2D>().enabled = true;
        gameObject.SetActive(true);
    }

    public void SetHighlight()
    {
        highlightImage.gameObject.SetActive(true);
    }

    public void UnSetHighlight()
    {
        highlightImage.gameObject.SetActive(false);
    }
}
