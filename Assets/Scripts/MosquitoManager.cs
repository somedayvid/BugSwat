using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class MosquitoManager : MonoBehaviour
{
    [HideInInspector]
    public UnityEvent<MosquitoStates, GameObject> TriggerDialogue;
    public Transform liveMosParent;
    public Transform deadMosParent;
    public GameObject mosquitoPrefab;
    public GameManager gm;

    /// <summary>
    /// Spawns a mosquito at a random position within the space of the screen.
    /// </summary>
    public void SpawnMosquito(Vector3 spawnPos)
    {
        GameObject mos;
        if(deadMosParent.childCount > 0)
        {
            mos = deadMosParent.GetChild(0).gameObject;
            mos.transform.SetParent(liveMosParent);
            
        }
        else
        {
            if(spawnPos.z == 0)
            {
                mos = Instantiate(mosquitoPrefab, spawnPos, Quaternion.Euler(new Vector3(0,180,0)),liveMosParent);
            }
            else
            {
                mos = Instantiate(mosquitoPrefab, spawnPos, Quaternion.identity,liveMosParent);
            }

           MosquitoMovement mm = mos.GetComponentInChildren<MosquitoMovement>();
            mm.OnSquashed.AddListener(Squashed);
            mm.OnDrained.AddListener(InvokeMosquitoEvent);
        }

        mos.transform.position = spawnPos;
        mos.SetActive(true);
    }

    /// <summary>
    /// Is triggered when a mosquito is squashed, regardless of what state it was in.
    /// </summary>
    /// <param name="state">The current state that the mosquito is in when it triggers an event or an event is triggered against it</param>
    /// <param name="mosObj">The mosquito's gameobject</param>
    private void Squashed(MosquitoStates state, GameObject mosObj)
    {
        if(gm.canClick){
            mosObj.SetActive(false);
            mosObj.transform.SetParent(deadMosParent);
            InvokeMosquitoEvent(state, mosObj);
        }
    }

    /// <summary>
    /// Invokes event signal for GameManager event.
    /// </summary>
    /// <param name="state">The current state that the mosquito is in when it triggers an event or an event is triggered against it</param>
    /// <param name="mosObj">The mosquito's gameobject</param>
    private void InvokeMosquitoEvent(MosquitoStates state, GameObject mosObj = null)
    {
        TriggerDialogue.Invoke(state, mosObj);
    }
    
}
