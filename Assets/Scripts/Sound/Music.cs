using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Music : MonoBehaviour
{   
    public AudioSource music;

    public void ToggleMusicSound()
    {
        music.mute = !music.mute;
    }
}
