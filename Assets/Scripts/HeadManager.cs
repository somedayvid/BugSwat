using System;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class HeadManager : MonoBehaviour
{
    List<GameObject> headObjects;
    int activeIndex;
    void Start()
    {
        activeIndex = -1;
        headObjects = new List<GameObject>();

        for(int i = 0; i < transform.childCount; i++)
        {
            headObjects.Add(transform.GetChild(i).gameObject);
        }
    }


    public void ActivateHead()
    {
        if(activeIndex == -1)
        {
            activeIndex = UnityEngine.Random.Range(0, headObjects.Count);
            headObjects[activeIndex].SetActive(true);
        }
        else
        {
            headObjects[activeIndex].SetActive(false);
            if(UnityEngine.Random.value > 0.5f)
            {
                activeIndex++;
                if(activeIndex >= headObjects.Count)
                {
                    activeIndex = 0;
                }
            }
            else
            {
                activeIndex--;
                if(activeIndex <= -1)
                {
                    activeIndex = headObjects.Count - 1;
                }
            }
            headObjects[activeIndex].SetActive(true);
        }
    }
}
