using UnityEngine;
using System.Collections.Generic;
using System;
using TMPro;
using System.Collections;
using UnityEngine.Events;
using JetBrains.Annotations;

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
    public TextMeshProUGUI txt;
    public LetterManager lm;

    public string preempt_filepath;
    public string squashed_filepath;
    public string drained_filepath;
    public float sceneTime = 1.5f;

    public DialogueContainer preemptiveList;
    public DialogueContainer squashedList;
    public DialogueContainer drainedList;

    Dictionary<DialogueType, List<List<string>>> dtStringDict;

    /// <summary>
    /// Start is called on the frame when a script is enabled just before
    /// any of the Update methods is called the first time.
    /// </summary>
    void Start()
    {
        dtStringDict = new Dictionary<DialogueType, List<List<string>>>();
        dtStringDict.Add(DialogueType.Preemptive, new List<List<string>>() { preemptiveList.GetList() });
        dtStringDict.Add(DialogueType.Squashed, new List<List<string>>() { squashedList.GetList() });
        dtStringDict.Add(DialogueType.Drained, new List<List<string>>() { drainedList.GetList() });
    }

    public void TriggerScene(DialogueType dt)
    {
        // int dictIndex = UnityEngine.Random.Range(0, dtStringDict[dt].Count);
        // // string grabbedSentence = dtStringDict[dt][dictIndex];
        // StartCoroutine(PanelAction(grabbedSentence));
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
}
