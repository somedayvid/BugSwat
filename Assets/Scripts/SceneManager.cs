using UnityEngine;
using System.Collections.Generic;
using System;
using TMPro;
using System.Collections;
using UnityEngine.Events;
using JetBrains.Annotations;
using UnityEngine.UI;
using System.Linq;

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

    private float base_sceneTime = 1.5f;

    public DialogueContainer preemptiveList;
    public DialogueContainer drainedList;
    private Vector2 preempDrainedIndex = new Vector2(-1,-1);
    public bool gameOver = false;
    Dictionary<DialogueType, List<string>> dtStringDict;

    /// <summary>
    /// Start is called on the frame when a script is enabled just before
    /// any of the Update methods is called the first time.
    /// </summary>
    void Start()
    {
        dtStringDict = new Dictionary<DialogueType, List<string>>();

        dtStringDict.Add(DialogueType.Preemptive, FisherYates(preemptiveList.GetList()));
        dtStringDict.Add(DialogueType.Drained, FisherYates(drainedList.GetList()));

        StartCoroutine("Intro");
    }

    private IEnumerator Intro()
    {
        panel.SetActive(true);
        lm.UpdateLetters("YOU NEVER LISTEN");
        yield return new WaitForSeconds(3.0f);
        lm.StopAnimation();
        lm.UpdateLetters("WHAT ARE WE TO YOU");
        yield return new WaitForSeconds(4.0f);
        lm.StopAnimation();
        lm.UpdateLetters("AT LEAST LISTEN TO US FIRST");
        yield return new WaitForSeconds(5.0f);
        lm.StopAnimation();
        lm.UpdateLetters("BEFORE YOU SWAT ME AWAY");
        yield return new WaitForSeconds(6.0f);
        lm.StopAnimation();
        panel.SetActive(false);
    }

    public void TriggerScene(DialogueType dt)
    {
        int dictIndex = 0;
        switch (dt)
        {
            case DialogueType.Squashed: return;
            case DialogueType.Preemptive: dictIndex = (int)++preempDrainedIndex.x; break;
            case DialogueType.Drained: dictIndex = (int)++preempDrainedIndex.y; break;
        }
        if(preempDrainedIndex.x >= 20){ FisherYates(dtStringDict[DialogueType.Preemptive]); }
        if(preempDrainedIndex.y >= 20){ gameOver = true; return; }
        
        string grabbedSentence = dtStringDict[dt][dictIndex];
        StartCoroutine(PanelAction(grabbedSentence));
    }

    private IEnumerator PanelAction(string sentenceToDisplay)
    {
        lm.UpdateLetters(sentenceToDisplay);
        PanelSwitch.Invoke(false);
        panel.SetActive(true);
        yield return new WaitForSeconds(base_sceneTime + (preempDrainedIndex.x + preempDrainedIndex.y) * 0.05f);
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
        yield return new WaitForSeconds(7.0f);
        lm.StopAnimation();
        lm.UpdateLetters("GAME MADE POSSIBLE BY DIVI AND DAY");
    }

    private List<string> FisherYates(List<string> dia)
    {
        int n = dia.Count;
        while(n > 1)
        {
            n--;
            int k = UnityEngine.Random.Range(n, n + 1);
            string temp = dia[k];
            dia[k] = dia[n];
            dia[n] = temp;
        }
        return dia;
    }
}