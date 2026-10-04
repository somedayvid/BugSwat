using UnityEngine;
using System.Collections.Generic;
using System;
using TMPro;
using System.Collections;
using UnityEngine.Events;
using JetBrains.Annotations;
using UnityEngine.UI;
using System.Linq;

public class SceneManager : MonoBehaviour
{
    [HideInInspector]
    public UnityEvent<bool> PanelSwitch;
    public GameObject panel;
    public LetterManager lm;
    public SoundManager sm;

    private float base_sceneTime = 1.5f;

    public DialogueContainer preemptiveList;
    public DialogueContainer drainedList;
    private Vector2 preempDrainedIndex = new Vector2(-1,-1);
    private int preempCounter = 0;
    public bool gameOver = false;

    public GameObject blackBackground;
    public GameObject figure;
    public GameObject upper;
    public GameObject legs;
    public GameObject hands;

    private List<GameObject> drainedDisplays;

    Dictionary<DialogueType, List<string>> dtStringDict;

    /// <summary>
    /// Start is called on the frame when a script is enabled just before
    /// any of the Update methods is called the first time.
    /// </summary>
    void Start()
    {
        drainedDisplays = new List<GameObject> {upper, legs, hands};

        dtStringDict = new Dictionary<DialogueType, List<string>>();

        dtStringDict.Add(DialogueType.Preemptive, FisherYates(preemptiveList.GetList()));
        dtStringDict.Add(DialogueType.Drained, FisherYates(drainedList.GetList()));

        StartCoroutine("Intro");
    }

    private IEnumerator Intro()
    {
        blackBackground.SetActive(true);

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
        sm.ToMain();

        blackBackground.SetActive(false);
    }

    public void TriggerScene(DialogueType dt)
    {
        int dictIndex = 0;
        GameObject makeActiveObject = null;
        switch (dt)
        {
            case DialogueType.Squashed: return;
            case DialogueType.Preemptive: 
                dictIndex = (int)++preempDrainedIndex.x; 
                preempCounter++;
                makeActiveObject = figure;
                break;
            case DialogueType.Drained: 
                dictIndex = (int)++preempDrainedIndex.y;
                makeActiveObject = drainedDisplays[UnityEngine.Random.Range(0, drainedDisplays.Count)];
                makeActiveObject.transform.position = new Vector3(UnityEngine.Random.Range(-2.0f, 2.01f),
                    makeActiveObject.transform.position.y);
                break;
        }
        if(preempDrainedIndex.x >= 20){ 
            dtStringDict[DialogueType.Preemptive] = FisherYates(dtStringDict[DialogueType.Preemptive]); 
            preempDrainedIndex.x = 0;
            dictIndex = (int)preempDrainedIndex.x;
        }
        if(preempDrainedIndex.y >= 20){ gameOver = true; return; }
        
        string grabbedSentence = dtStringDict[dt][dictIndex];
        StartCoroutine(PanelAction(grabbedSentence, makeActiveObject));
    }

    private IEnumerator PanelAction(string sentenceToDisplay, GameObject makeActive)
    {
        blackBackground.SetActive(true);
        makeActive.SetActive(true);

        sm.ToAlt();
        lm.UpdateLetters(sentenceToDisplay);
        PanelSwitch.Invoke(false);
        panel.SetActive(true);
        yield return new WaitForSeconds(base_sceneTime + (preempCounter + preempDrainedIndex.y) * 0.05f);
        lm.StopAnimation();
        PanelSwitch.Invoke(true);
        panel.SetActive(false);
        sm.ToMain();

        blackBackground.SetActive(false);
        makeActive.SetActive(false);
    }

    public IEnumerator Credits()
    {
        lm.StopAnimation();
        panel.SetActive(true);
        lm.UpdateLetters("THANK YOU FOR PLAYING");
        yield return new WaitForSeconds(3.5f);
        panel.SetActive(true);
        yield return new WaitForSeconds(3.0f);
        lm.StopAnimation();
        Thanks();
    }

    private void Thanks()
    {
        panel.SetActive(true);
        lm.UpdateLetters("GAME MADE POSSIBLE BY DIVI AND DAY");
    }

    private List<string> FisherYates(List<string> dia)
    {
        int n = dia.Count;
        while(n > 1)
        {
            n--;
            int k = UnityEngine.Random.Range(0, n + 1);
            string temp = dia[k];
            dia[k] = dia[n];
            dia[n] = temp;
        }

        foreach(string thin in dia)
        {
            print(thin);
        }
        return dia;
    }
}