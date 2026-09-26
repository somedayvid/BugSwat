using UnityEngine;
using System.Collections.Generic;
using System;
using TMPro;
using System.Collections;
using UnityEngine.Events;
using JetBrains.Annotations;
using UnityEngine.UI;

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

public class SceneManager : MonoBehaviour
{
    [HideInInspector]
    public UnityEvent<bool> PanelSwitch;
    public GameObject panel;
    public LetterManager lm;

    public float sceneTime = 1.5f;

    public DialogueContainer preemptiveList;
    public DialogueContainer drainedList;

    Dictionary<DialogueType, List<string>> dtStringDict;

    /// <summary>
    /// Start is called on the frame when a script is enabled just before
    /// any of the Update methods is called the first time.
    /// </summary>
    void Start()
    {
        dtStringDict = new Dictionary<DialogueType, List<string>>();
        dtStringDict.Add(DialogueType.Preemptive, preemptiveList.GetList() );
        dtStringDict.Add(DialogueType.Drained, drainedList.GetList() );
    }

    public void TriggerScene(DialogueType dt)
    {
        if(dt == DialogueType.Squashed) { return; }
        int dictIndex = UnityEngine.Random.Range(0, dtStringDict[dt].Count);
        string grabbedSentence = dtStringDict[dt][dictIndex];
        StartCoroutine(PanelAction(grabbedSentence));
    }

    private IEnumerator PanelAction(string sentenceToDisplay)
    {
        lm.UpdateLetters(sentenceToDisplay);
        PanelSwitch.Invoke(false);
        panel.SetActive(true);
        yield return new WaitForSeconds(sceneTime);
        lm.StopAnimation();
        PanelSwitch.Invoke(true);
        panel.SetActive(false);
    }

    public IEnumerator Credits()
    {
        lm.StopAnimation();
        panel.GetComponent<Image>().color = Color.black;
        panel.SetActive(true);
        lm.UpdateLetters("THANK YOU FOR PLAYING");
        yield return new WaitForSeconds(10.0f);
        lm.UpdateLetters("GAME MADE POSSIBLE BY DIVI AND DAY");
    }
}