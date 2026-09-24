using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using Unity.VisualScripting;
using System;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

public enum DialogueType
    {
        Squashed,
        Preemptive,
        Drained,
        Default,
    }
public class GameManager : MonoBehaviour
{
    public MosquitoManager mosquitoManager;
    public SceneManager sceneManager;
    public LetterBoxingManager letterBoxingManager;
    public HeadManager headManager;
    public SoundManager soundManager;
    private Dictionary<DialogueType, int[]> dialogueTypeThreshholds;
    public bool canClick = true;

    private float timeBetweenSpawns = 5.0f;

    void Start()
    {
        dialogueTypeThreshholds = new Dictionary<DialogueType, int[]>();
        foreach(DialogueType dt in Enum.GetValues(typeof(DialogueType)))
        {
            dialogueTypeThreshholds.Add(dt, new int[2] {0, 1});
        }
        mosquitoManager.TriggerDialogue.AddListener(EvaluateTrigger);

        canClick = true;

        StartCoroutine("SpawnTimer");

        headManager.ActivateHead();

        sceneManager.PanelSwitch.AddListener(OnPanel);
    }

    /// <sumosquitoManagerary>
    /// A timer whose time can change.
    /// </sumosquitoManagerary>
    /// <returns>new WaitForSeconds</returns>
    private IEnumerator SpawnTimer()
    {
        yield return new WaitForSeconds(timeBetweenSpawns);
        mosquitoManager.SpawnMosquito(RandomSpawnLocation());
        StartCoroutine("SpawnTimer");
    }

    float padding = 1f;

    private Vector2 RandomSpawnLocation()
    {
        Camera cam = Camera.main;

        float distance = -cam.transform.position.z;

        Vector3 bottomLeft = cam.ViewportToWorldPoint(new Vector3(0, 0, distance));
        Vector3 topRight = cam.ViewportToWorldPoint(new Vector3(1, 1, distance));

        float padding = 1f;

        Vector3 spawnPosition;

        int side = UnityEngine.Random.Range(0, 4);

        switch (side)
        {
            case 0: // Left
                spawnPosition = new Vector2(
                    bottomLeft.x - padding,
                    UnityEngine.Random.Range(bottomLeft.y, topRight.y)
                );
                break;

            case 1: // Right
                spawnPosition = new Vector2(
                    topRight.x + padding,
                    UnityEngine.Random.Range(bottomLeft.y, topRight.y)
                );
                break;

            case 2: // Bottom
                spawnPosition = new Vector2(
                    UnityEngine.Random.Range(bottomLeft.x, topRight.x),
                    bottomLeft.y - padding
                );
                break;

            default: // Top
                spawnPosition = new Vector2(
                    UnityEngine.Random.Range(bottomLeft.x, topRight.x),
                    topRight.y + padding
                );
                break;
        }
        
        return spawnPosition;
    }

    private void OnPanel(bool canPlayerClick)
    {
        canClick = canPlayerClick;
    }

    /// <sumosquitoManagerary>
    /// 
    /// </sumosquitoManagerary>
    /// <param name="ms"></param>
    /// <param name="mosObj"></param>
    private void EvaluateTrigger(MosquitoStates ms, GameObject mosObj)
    {
        //finds out which category of dialogue it should tick up
        DialogueType dt = DialogueType.Default;
        switch (ms)
        {
            case MosquitoStates.FlyBy:
            case MosquitoStates.Orbit:
                dt = DialogueType.Preemptive;
            break;
            case MosquitoStates.Suck:
                dt = DialogueType.Squashed;
            break;
            case MosquitoStates.Draining:
                if(mosObj == null){ dt = DialogueType.Drained; }
                else{ dt = DialogueType.Squashed; }
            break;
            default:
                print("Should not have been possible. This is an error");
            break;
        }

        //just in case
        if(dt == DialogueType.Default)
        {
            print("We somehow reached somewhere we did not think possible! EvaluateTrigger has an unaffected variable in its switch statement");
            return;
        }

        //iterates the selected dialogue type
        int[] typeDict = dialogueTypeThreshholds[dt];
        typeDict[0]++;
        //0 is the current count, 1 is the threshold
        if(typeDict[0] >= typeDict[1])
        {
            sceneManager.TriggerScene(dt);
            headManager.ActivateHead();
            if(dt == DialogueType.Drained || dt == DialogueType.Preemptive)
            {
                print("decrease!");
                letterBoxingManager.DecreaseSpace();
            }
            typeDict[0] = 0;
            //reconsider this 2x multiplier. the idea is that the pace of the game is sped up because of the increased spawn rate right? 
            //then every single time that a certain number of drains is performed on the player the letterboxing gets tighter, then
            //finally after its become too much the game ends.
            //so for the draining threshold, 2x is maybe plausible since the game gets harder as it progresses
            //but for things like the squashing and the preemptive they need to be different
            //i want to encourage the player to squash only when the mosquitos are already sucking and only then
            //whereas if they are preemptively squashed the letterboxign gets sceneManageraller too, so maybe the preemptive ones have a set amount of 3
            //the draining can multiply by 2
            //and then the squash can maybe be a random range that is unpredictable but it will not increase by large amounts
            //since preemptively squashing makes the letterbox tighter it also means that the game is made more difficult because the draining
            //itself is allowed to trigger less times to trigger a loss
            //also i should track what causes the loss, actually no wait, draining always causes the loss.
            //nevermind my previous point is moot, once draining passes the final threshold the game ends, it does not depend on teh letterboxd
            //the letterboxd just makes it more diffiuclt to predict and also more claustraphobi
            typeDict[1] *= 2;
            //then we have to do somethign with it we have to trigger the scene which also prevents player ability to play!!!
        }
    }

    public void PlaySound(string s)
    {
        soundManager.Play(s);
    }
}
