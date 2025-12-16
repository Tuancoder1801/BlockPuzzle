using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEvents : MonoBehaviour
{
    public static Action checkBlockPlaced;
    public static Action MoveBlockToStartPosition;
    public static Action RequestNewBlocks;
    public static Action SetBlockInative;
}
