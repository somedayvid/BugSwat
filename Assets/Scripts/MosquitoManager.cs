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
    public void SpawnMosquito(Vector2 spawnPos)
    {
        GameObject mos;
        if(deadMosParent.childCount > 0)
        {
            mos = deadMosParent.GetChild(0).gameObject;
            mos.transform.SetParent(liveMosParent);
            MosquitoMovement mm = mos.GetComponentInChildren<MosquitoMovement>();
            mos.SetActive(true);
            mm.Init();
        }
        else
        {
            mos = Instantiate(mosquitoPrefab, spawnPos, Quaternion.identity,liveMosParent);
            MosquitoMovement mm = mos.GetComponentInChildren<MosquitoMovement>();
            mm.OnSquashed.AddListener(Squashed);
            mm.OnDrained.AddListener(InvokeMosquitoEvent);
        }

        mos.transform.position = spawnPos;
    }

    /// <summary>
    /// Is triggered when a mosquito is squashed, regardless of what state it was in.
    /// </summary>
    /// <param name="state">The current state that the mosquito is in when it triggers an event or an event is triggered against it</param>
    /// <param name="mosObj">The mosquito's gameobject</param>
    private void Squashed(MosquitoMovement mm, GameObject mosObj, GameObject mark, GameObject bloodSplat)
    {
        if(gm.canClick || !gm.stop){
            mm.mosquitoAnim.SetBool("Landed", false);
            mm.splat.SetActive(true);
            mm.StopAllCoroutines();

            GameObject parent = mosObj.transform.parent.gameObject;

            if (mm.currentMS != MosquitoStates.FlyBy && mm.currentMS != MosquitoStates.Orbit)
            {
                GameObject tempMark = Instantiate(mark);
                tempMark.name = "Mark";
                tempMark.transform.SetParent(mosObj.transform);
                mm.markAnim = tempMark.GetComponent<Animator>();

                Transform movedMark = mosObj.transform.Find("Mark");
                movedMark.gameObject.SetActive(true);
                movedMark.SetParent(gm.leftOversContainer);

                Instantiate(bloodSplat, gm.leftOversContainer, true);
            }
            InvokeMosquitoEvent(mm.currentMS, mosObj);

            gm.PlaySound("Splat");

            parent.SetActive(false);
            parent.transform.SetParent(deadMosParent);
        }
    }

    public int LiveMosquitoCount()
    {
        return liveMosParent.childCount;
    }

    /// <summary>
    /// Invokes event signal for GameManager event.
    /// </summary>
    /// <param name="state">The current state that the mosquito is in when it triggers an event or an event is triggered against it</param>
    /// <param name="mosObj">The mosquito's gameobject</param>
    private void InvokeMosquitoEvent(MosquitoStates state, GameObject mosObj = null)
    {
        if(gm.stop){return;}
        TriggerDialogue.Invoke(state, mosObj);
    }
}