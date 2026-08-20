using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LetterBoxingManager : MonoBehaviour
{
    private float leftRightLength;
    private float topBottomLength;
    //top-right-bottom-left
    public List<Transform> boxList;
    public Transform left;
    public Transform right;
    public Transform top;
    public Transform bottom;

    Vector2 leftRightLimit = new Vector2(12.4f, 5.4f);
    Vector2 topBottomLimit = new Vector2(6.25f, 3.75f);

    void Start()
    {
        boxList.Add(top);
        boxList.Add(right);
        boxList.Add(bottom);
        boxList.Add(left);
    }

    public void DecreaseSpace()
    {
        top.position = new Vector2(top.position.x, top.position.y - (topBottomLimit[0] - topBottomLimit[1])/20);
        right.position = new Vector2(right.position.x - (leftRightLimit[0] - leftRightLimit[1])/20, right.position.y);
        bottom.position = new Vector2(bottom.position.x, bottom.position.y + (topBottomLimit[0] - topBottomLimit[1])/20);
        left.position = new Vector2(left.position.x + (leftRightLimit[0] - leftRightLimit[1])/20, left.position.y);
    }
}