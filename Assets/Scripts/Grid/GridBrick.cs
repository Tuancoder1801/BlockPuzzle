using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GridBrick : MonoBehaviour
{
    public Image iconBrick;
    public Image hooverImage;
    public Image activeImage;
    public Image lostImage;

    public bool select;
    public int brickIndex;
    public bool brickOccupied;

    public ParticleSystem explosionPrefab;

    public AudioClip putBlockSound;
    public AudioClip ClearBrickSound;

    private void Awake()
    {
        select = false;
        brickOccupied = false;
    }

    public bool UseThisBrick()
    {
        return hooverImage.gameObject.activeSelf;
    }

    public void PlaceBlockOnBoard()
    {
        SoundManager.Instance.audioSfx.PlayOneShot(putBlockSound);

        hooverImage.gameObject.SetActive(false);
        activeImage.gameObject.SetActive(true);
        select = true;
        brickOccupied = true;
    }

    public void ClearBrick()
    {   
        activeImage.gameObject.SetActive(false); 
        iconBrick.gameObject.SetActive(true);  
        select = false;
        brickOccupied = false;

        SoundManager.Instance.audioSfx.PlayOneShot(ClearBrickSound);

        ParticleSystem explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        explosion.Play();

        // Hủy đối tượng hiệu ứng sau khi phát xong
        Destroy(explosion.gameObject, explosion.main.duration);
    }

    public void LostBrick()
    {
        activeImage.gameObject.SetActive(false);
        iconBrick.gameObject.SetActive(false);
        lostImage.gameObject.SetActive(true);
        select = true;
        brickOccupied = true;
    }

    /*private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!brickOccupied)
        {
            select = true;
            hooverImage.gameObject.SetActive(true);
        }
    }*/

    private void OnTriggerStay2D(Collider2D collision)
    {
        select = true;

        if (!brickOccupied)
        {
            hooverImage.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!brickOccupied)
        {
            select = false;
            hooverImage.gameObject.SetActive(false);
        }
    }
}
