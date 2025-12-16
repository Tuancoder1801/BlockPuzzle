using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

public class BaseBlock : MonoBehaviour, IPointerClickHandler, IPointerUpHandler, IBeginDragHandler,
    IDragHandler, IEndDragHandler, IPointerDownHandler
{
    public BlockSquare blockImage;
    public Vector3 blockSelectedScale;
    public Vector2 offset = new Vector2(0f, 700f);

    [HideInInspector]
    public BlockData currentBlockData;

    public int totalBlockNumber { get; set; }

    public AudioClip pickBlockSound;
    public AudioClip blockBack;

    private List<BlockSquare> currentBlocks = new List<BlockSquare>();
    private Vector3 blockStartScale;
    private RectTransform rectTransform;
    private bool blockDragable = true;
    private Canvas blockCanvas;
    private Vector3 startPosition;
    private bool blockActive = true;
    private Transform originParent;

    private void Awake()
    {   
        blockStartScale = this.GetComponent<RectTransform>().localScale;
        rectTransform = this.GetComponent<RectTransform>();
        blockCanvas = GetComponentInParent<Canvas>();
        blockDragable = true;

        startPosition = rectTransform.localPosition;
        blockActive = true;
    }

    private void OnEnable()
    {
        GameEvents.MoveBlockToStartPosition += MoveBlockToStartPosition;
        GameEvents.SetBlockInative += SetBlockInative;
    }

    private void OnDisable()
    {
        GameEvents.MoveBlockToStartPosition -= MoveBlockToStartPosition;
        GameEvents.SetBlockInative -= SetBlockInative;
    }

    public bool IsOnStartPosition()
    {
        return rectTransform.localPosition == startPosition;
    }

    public bool IsAnyOfBlockActive()
    {
        for (int i = 0; i < currentBlocks.Count; i++)
        {
            if (currentBlocks[i].gameObject.activeSelf)
                return true;
        }

        return false;
    }

    public void DeactivateBlock()
    {
        if(blockActive)
        {
            for(int i = 0; i < currentBlocks.Count; i++)
            {
                currentBlocks[i]?.DeactivateBlock();
            }
        }

        blockActive = false;
    }

    private void SetBlockInative()
    {
        if(IsOnStartPosition() == false && IsAnyOfBlockActive())
        {
            for(int i = 0; i < currentBlocks.Count; i++)
            {
                currentBlocks[i].gameObject.SetActive(false);
            }
        }
    }

    public void ActivateBlock()
    {
        if(!blockActive)
        {
            for (int i = 0; i < currentBlocks.Count; i++)
            {
                currentBlocks[i].ActivateBlock();
            }
        }

        blockActive= true;
    }

    public void RequestNewBlock(BlockData block)
    {
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);

        rectTransform.localPosition = startPosition;
        CreateBlock(block);
    }

    #region Create Blocks

    public void CreateBlock(BlockData block)
    {   
        currentBlockData = block;

        totalBlockNumber = GetNumberOfBlocks(block);

        while (currentBlocks.Count < totalBlockNumber)
        {
            currentBlocks.Add(Instantiate(blockImage, transform));
        }

        for (int i = 0; i < currentBlocks.Count; i++)
        {
            currentBlocks[i].gameObject.transform.position = Vector3.zero;
            currentBlocks[i].gameObject.SetActive(false);
        }

        RectTransform squareRect = blockImage.GetComponent<RectTransform>();
        Vector2 moveDistance = new Vector2(squareRect.rect.width * squareRect.localScale.x,
            squareRect.rect.height * squareRect.localScale.y);

        int currentIndexInList = 0;

        for (var row = 0; row < block.rows; row++)
        {
            for (var colunm = 0; colunm < block.colunms; colunm++)
            {
                if (block.board[row].colunms[colunm])
                {
                    currentBlocks[currentIndexInList].gameObject.SetActive(true);
                    currentBlocks[currentIndexInList].GetComponent<RectTransform>().localPosition =
                        new Vector2(GetXPositionForBlock(block, colunm, moveDistance),
                        GetYPositionForBlock(block, row, moveDistance));

                    currentIndexInList++;
                }
            }
        }
    }

    private float GetYPositionForBlock(BlockData block, int row, Vector2 moveDistance)
    {
        // Tính vị trí Y từ giữa để đảm bảo sự cân đối
        float centerOffset = (block.rows - 1) * 0.5f;
        return (centerOffset - row) * moveDistance.y;
    }

    private float GetXPositionForBlock(BlockData block, int column, Vector2 moveDistance)
    {
        // Tính vị trí X từ giữa để đảm bảo sự cân đối
        float centerOffset = (block.colunms - 1) * 0.5f;
        return (column - centerOffset) * moveDistance.x;
    }

    private int GetNumberOfBlocks(BlockData block)
    {
        int number = 0;

        foreach (var rowData in currentBlockData.board)
        {
            foreach (var active in rowData.colunms)
            {
                if (active)
                {
                    number++;
                }
            }
        }

        return number;
    }

    #endregion

    public void OnPointerClick(PointerEventData eventData)
    {

    }

    public void OnPointerUp(PointerEventData eventData)
    {

    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (GameManager.Instance.isPauseGame)
        {
            return;
        }

        SoundManager.Instance.audioSfx.PlayOneShot(pickBlockSound);

        originParent = transform.parent;

        this.transform.SetParent(GameManager.Instance.layer.transform);

        this.GetComponent<RectTransform>().localScale = blockSelectedScale;

        for (int i = 0; i < currentBlocks.Count; i++)
        {
            currentBlocks[i].SetHighlight();
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (GameManager.Instance.isPauseGame)
        {
            return;
        }

        rectTransform.anchorMin = Vector3.zero;
        rectTransform.anchorMax = Vector3.zero;
        rectTransform.pivot = Vector3.zero;

        Vector2 pos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(blockCanvas.transform as RectTransform,
            eventData.position, Camera.main, out pos);

        rectTransform.localPosition = pos + offset;

        for (int i = 0; i < currentBlocks.Count; i++)
        {
            currentBlocks[i].SetHighlight();
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        this.GetComponent<RectTransform>().localScale = blockStartScale;

        GameEvents.checkBlockPlaced();

        this.transform.SetParent(originParent);
        this.transform.localPosition = Vector3.zero;

        for (int i = 0; i < currentBlocks.Count; i++ )
        {
            currentBlocks[i].UnSetHighlight();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        /*RectTransformUtility.ScreenPointToLocalPointInRectangle(
        blockCanvas.transform as RectTransform,
        eventData.position, Camera.main, out Vector2 localPointerPos
    );

        // Lưu khoảng cách từ con trỏ đến vị trí hiện tại của block
        offset = rectTransform.localPosition - (Vector3)localPointerPos;*/
    }

    private void MoveBlockToStartPosition()
    {
        if (originParent != null)
        {
            transform.SetParent(originParent);
        }

        SoundManager.Instance.audioSfx.PlayOneShot(blockBack);

        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);

        rectTransform.localPosition = startPosition;
    }
}
