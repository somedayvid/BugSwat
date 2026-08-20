using UnityEngine;
using System.Collections.Generic;
using System;
using TMPro;
using System.Collections;
using UnityEngine.Events;

public class DialogueBank
{
    public List<string> OG_PreemptiveList;
    public List<string> OG_SquashedList;
    public List<string> OG_DrainedList;
    //I want to prevent repeating dialogue but also if the game does somehow go on too long
    //because some person wants to continue squashing mosquitos over and over again.
    //then we should randomize the list of dialogue first, then gothrough it in order, and
    //then once we reach the end of the pieces of dialogue that are available we shuffle it again
    //or we have two lsits for each and one has less weight so its possible to get a repeat but not
    //likely at all, especially back to back
    //then once the main list has nothing we just create a new list for the used ones,
    //actually we can continue to create a new list each time that a piece of dialogue gets used and cycling thorugh them
    //with weights so every time a piece of dialogue is said it goes to a list with a lower weight in the random scale
    //thne whena list is empty we discard it and shift the weights over one.
}

public class SceneManager : MonoBehaviour
{
    [HideInInspector]
    public UnityEvent<bool> PanelSwitch;
    public GameObject panel;
    public TextMeshProUGUI txt;

    public void TriggerScene(DialogueType dt)
    {
        switch (dt)
        {
            case DialogueType.Squashed:
            //set the text here.
                print("Thi is a squashed dialogue");
            break;
            case DialogueType.Preemptive:
                print("This a preemptive dialouge");
            break;
            case DialogueType.Drained:
                print("This a drained dialoeu");
            break;
        }
        StartCoroutine("PanelAction");
    }

    private IEnumerator PanelAction()
    {
        print("HELLOW");
        PanelSwitch.Invoke(false);
        panel.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        PanelSwitch.Invoke(true);
        panel.SetActive(false);
    }
}
