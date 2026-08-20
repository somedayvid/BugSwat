using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class MosquitoManager : MonoBehaviour
{
    [HideInInspector]
    public UnityEvent<MosquitoStates, GameObject> TriggerDialogue;
    public List<GameObject> liveMosList;
    public List<GameObject> deadMosList;

    public GameObject mosquitoPrefab;

    /// <summary>
    /// Spawns a mosquito at a random position within the space of the screen.
    /// </summary>
    public void SpawnMosquito(Vector2 spawnPos)
    {
        GameObject mos;
        if(deadMosList.Count > 0)
        {
            mos = deadMosList[0];
            liveMosList.Add(deadMosList[0]);
            deadMosList.RemoveAt(0);
        }
        else
        {
            mos = Instantiate(mosquitoPrefab);
        }

        MosquitoMovement mm = mos.GetComponentInChildren<MosquitoMovement>();
        mm.OnSquashed.AddListener(Squashed);
        mm.OnDrained.AddListener(InvokeMosquitoEvent);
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
        mosObj.SetActive(false);
        InvokeMosquitoEvent(state, mosObj);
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
