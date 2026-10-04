using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LetterBoxingManager : MonoBehaviour
{
    float widthScaleLimit = 0.10f;
    float heightScaleLimit = 0.30f;
    Vector2 whToAdd = Vector2.zero;
    float timesToScale = 20.00f;
    public Transform mask;

    void Start()
    {
        whToAdd.x = (mask.transform.localScale.x - widthScaleLimit)/timesToScale;
        whToAdd.y = (mask.transform.localScale.y - heightScaleLimit)/timesToScale;
    }

    public void DecreaseSpace()
    {
        mask.transform.localScale = new Vector2(
            mask.transform.localScale.x - whToAdd.x, 
            mask.transform.localScale.y - whToAdd.y);
        if(mask.transform.localScale.x < widthScaleLimit || mask.transform.localScale.y < heightScaleLimit)
        {
            mask.transform.localScale = new Vector3(widthScaleLimit, heightScaleLimit);
        }
    }
}