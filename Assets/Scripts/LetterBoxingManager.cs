using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LetterBoxingManager : MonoBehaviour
{

    float widthScaleLimit = 0.27f;
    float heightScaleLimit = 0.56f;

    float maxScale = 1.16f;
    Vector2 whToAdd = Vector2.zero;
    int timesToScale = 20;
    public Transform mask;
    //actually wait so maybe the area limit is 20 but the dialogue limit is 15 lol ok

    void Start()
    {
        whToAdd.x = (maxScale - widthScaleLimit)/timesToScale;
        whToAdd.y = (maxScale - heightScaleLimit)/timesToScale;
    }

    public void DecreaseSpace()
    {
        mask.transform.localScale = new Vector2(mask.transform.localScale.x - whToAdd.x, mask.transform.localScale.y - whToAdd.y);
    }
}