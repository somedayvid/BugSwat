using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using Unity.VisualScripting;
using System;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;
using System.Net.Mail;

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
    public Transform leftOversContainer;
    private Dictionary<DialogueType, int> dialogueTypeThreshholds;
    public bool canClick = true;

    private float base_timeBetweenSpawns = 5.0f;
    private float timeBetweenSpawns;

    void Start()
    {
        dialogueTypeThreshholds = new Dictionary<DialogueType, int>();
        foreach(DialogueType dt in Enum.GetValues(typeof(DialogueType)))
        {
            dialogueTypeThreshholds.Add(dt, 0);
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
        timeBetweenSpawns = base_timeBetweenSpawns - leftOversContainer.childCount * 0.1f - dialogueTypeThreshholds[DialogueType.Preemptive] * 0.1f;
        if(timeBetweenSpawns <= 1.0f){ timeBetweenSpawns = 1.0f; }
        yield return new WaitForSeconds(timeBetweenSpawns);
        mosquitoManager.SpawnMosquito(RandomSpawnLocation());
        StartCoroutine("SpawnTimer");
    }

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
        if(!stop){ canClick = canPlayerClick; }
    }

    private void EvaluateTrigger(MosquitoStates ms, GameObject mosObj)
    {
        if(stop) { return; }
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
        dialogueTypeThreshholds[dt]++;

        if (sceneManager.gameOver)
        {
            canClick = false;
            stop = true;
            soundManager.StopMusic();
            StartCoroutine(sceneManager.Credits());
        }
        else
        {
            if(dt != DialogueType.Squashed)
            {
                // print(dt.ToString() + " " + dialogueTypeThreshholds[dt]);
                sceneManager.TriggerScene(dt);
                headManager.ActivateHead();
                letterBoxingManager.DecreaseSpace();
            }
        }
    }
    public bool stop = false;

    public int toLose = 1;

    private bool GameOverTest()
    {
        if(dialogueTypeThreshholds[DialogueType.Drained] >= toLose){ return true; }
        else { return false; }
    }

    public void PlaySound(string s)
    {
        soundManager.Play(s);
    }
}
