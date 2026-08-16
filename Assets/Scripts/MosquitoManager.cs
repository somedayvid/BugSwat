using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class MosquitoManager : MonoBehaviour
{
    public UnityEvent<MosquitoStates, GameObject> TriggerDialogue;
    public List<GameObject> liveMosList;
    public List<GameObject> deadMosList;

    private float timeBetweenSpawns = 10.0f;
    public GameObject mosquitoPrefab;

    /// <summary>
    /// A timer whose time can change.
    /// </summary>
    /// <returns>new WaitForSeconds</returns>
    private IEnumerator SpawnTimer()
    {
        yield return new WaitForSeconds(timeBetweenSpawns);
        SpawnMosquito();
        StartCoroutine(SpawnTimer());
    }

    /// <summary>
    /// Spawns a mosquito at a random position within the space of the screen.
    /// </summary>
    private void SpawnMosquito()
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

        MosquitoMovement mm = mos.GetComponent<MosquitoMovement>();
        mm.OnSquashed.AddListener(Squashed);
        mm.OnDrained.AddListener(InvokeMosquitoEvent);
        //also move it to a random new location here within the letterboxd space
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
