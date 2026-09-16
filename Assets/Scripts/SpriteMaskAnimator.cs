using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class SpriteMaskAnimator : MonoBehaviour
{
    public SpriteMask sm;
    public Sprite frame1;
    public Sprite frame2;
    public float frameTime = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine("NextFrame");
    }

    private IEnumerator NextFrame()
    {
        if(sm.sprite == frame1)
        {
            sm.sprite = frame2;
        }
        else{ sm.sprite = frame1; }
        yield return new WaitForSeconds(frameTime);
        StartCoroutine("NextFrame");
    }
}
