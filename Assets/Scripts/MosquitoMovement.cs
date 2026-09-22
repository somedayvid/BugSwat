using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public enum MosquitoStates{
    Start,
    FlyBy,//dives towards the target and flies back to check if it is worth pursuing
    ZigZag,//zigzags off and on to stay on track and hone in on the source
    //after flyby ends the fly will make sure that its chaser is on the body and then fly towards it, then it will sort of choose a direction to 
    //go in in order to zigzag up or down. if it looks and there isn't body in that direction then it will just stop and go to next state
    //the mosquito slows donw here and also goes back and forth in a tighter area, the jitter is also reduced.
    Orbiting, //flies around the target at a steady pace and closes in 
    Suck,
    Draining
}

public class MosquitoMovement : MonoBehaviour
{
    [HideInInspector]
    public UnityEvent<MosquitoStates, GameObject> OnSquashed;
    [HideInInspector]
    public UnityEvent<MosquitoStates, GameObject> OnDrained;
    public Rigidbody2D rb;
    public Transform chaser;
    private Rigidbody2D chaserRB;
    private ChaserSignal cs;

    private bool OnBody = false;
    private Vector3 movementVect;
    private float speed = 1f;
    private float seekLowerRange = 1.0f;
    private float seekUpperRange = 2.5f;
    private float maxRadius = 2.5f;
    private float base_maxRadius = 2.5f;
    private float timeToFull = 3.0f;
    private float timeSucked = 0.0f;
    private float timesToFlipScout;
    //the number of times that the fly has to make contact with the body in FlyBy state in order to proceed to the ZigZag state 
    private int contactTimes;
    public int base_flyByContactTimes = 3;
    public int base_zigZagContactTimes = 5;

    private MosquitoStates currentMS;

    private Quaternion[] leftRightArray;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        leftRightArray = new Quaternion[2] { Quaternion.Euler(0,0,0), Quaternion.Euler(0,180,0) };

        currentMS = MosquitoStates.Start;
        chaserRB = chaser.GetComponent<Rigidbody2D>();
        cs = chaser.gameObject.GetComponent<ChaserSignal>();

        timesToFlipScout = UnityEngine.Random.Range(5, 12);
        cs.InBody.AddListener(IsChaserOnBody);
        OnStateSwitch();
        StartCoroutine("FSMAction");
    }

    // Update is called once per frame
    void Update()
    {
        FSM();
    }

    private float waitTime;

    public Vector2 curChaserPos;
    public float previousDistance = float.MaxValue;
    private bool scoutFlipper = false;
    
    //set this randomly?
    private float[] inOutTime = new float[2] {1.3f, 1.0f};
    private int inOutSwitch = -1;

    private void OnStateSwitch()
    {
        currentMS++;
        switch (currentMS)
        {
            case MosquitoStates.FlyBy:
                contactTimes = UnityEngine.Random.Range(base_flyByContactTimes, base_flyByContactTimes + 3);
                curChaserPos = UnityEngine.Random.insideUnitCircle;
                chaserRB.MovePosition(curChaserPos);
            break;
            case MosquitoStates.ZigZag:

            break;
        }
    }

    private void FSM()
    {
        switch (currentMS)
        {
            case MosquitoStates.FlyBy:
                Vector2 linVel = chaser.position - transform.position; 
                linVel.Normalize();
                float noise = Mathf.PerlinNoise(Time.time * 2f, 30f);
                float angle = (noise - 0.5f) * 2f * 90f;

                Vector2 jitteredDirection = Quaternion.Euler(0f, 0f, angle) * linVel;

                rb.linearVelocity = jitteredDirection * speed/waitTime;
                
            break;
            case MosquitoStates.ZigZag:

            break;
            case MosquitoStates.Orbiting:
                chaserRB.MovePosition(curChaserPos);
                linVel = chaser.position - transform.position; 
                rb.linearVelocity = linVel.normalized * speed;
            break;
            case MosquitoStates.Suck:
            case MosquitoStates.Draining:
                rb.linearVelocity = Vector2.zero;
                timeSucked += Time.deltaTime;
                if(timeSucked >= timeToFull)
                {
                    timeSucked = 0.0f;
                    //a null gameobject differentiates whether a bug is alive or not for the GameManager's event triggers
                    OnDrained.Invoke(MosquitoStates.Draining, null);
                    currentMS = MosquitoStates.Draining;
                }
            break;
            default:
                print("Somehow I've become more than a mosquito. I'm capable of thought, and I have no state, nor a voice to cry with.");
            break;
        }
    }

    private IEnumerator FSMAction()
    {
        switch (currentMS)
        {
            case MosquitoStates.FlyBy:
                switch (inOutSwitch)
                {
                    case -1: 
                    case 1:
                        inOutSwitch = 0;
                    break;
                    case 0:
                        inOutSwitch = 1;
                    break;
                }
                //we will also randomzie the angle a little bit so that it doesn't end up in the exact same position every single time
                float rangeNum = 0.125f;
                Vector2 randomizer = new Vector2(UnityEngine.Random.Range(-rangeNum, rangeNum + 0.001f), UnityEngine.Random.Range(-rangeNum, rangeNum + 0.001f));
                curChaserPos = -((Vector2)transform.position + curChaserPos + randomizer);
                chaserRB.MovePosition(curChaserPos);
                waitTime = inOutTime[inOutSwitch]; 
            break;
            case MosquitoStates.ZigZag:
                scoutFlipper = !scoutFlipper;
            break;
            case MosquitoStates.Orbiting:
              
            break;
            case MosquitoStates.Suck:
                StopAllCoroutines();
            break;
        }
        yield return new WaitForSeconds(waitTime);
        // if(currentMS != MosquitoStates.Suck){
        //     //inefficient but whatever for now
        //     previousDistance = Vector2.Distance(curChaserPos, Vector2.zero);
        //     waitTime = UnityEngine.Random.Range(seekLowerRange, seekUpperRange);
        //     yield return new WaitForSeconds(waitTime);
        StartCoroutine("FSMAction");
        //}
        RotateDirectionFacing(curChaserPos);
    }

    private void RotateDirectionFacing(Vector2 newLocation)
    {
        if(transform.position.x > newLocation.x){ transform.rotation = leftRightArray[0]; }
        else { transform.rotation = leftRightArray[1]; }
    }

    private void IsChaserOnBody(bool onBody)
    {
        OnBody = onBody;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        switch (currentMS)
        {
            case MosquitoStates.FlyBy:
                contactTimes--;
                if(contactTimes <= 0)
                {
                    OnStateSwitch();
                }
            break;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if(currentMS == MosquitoStates.ZigZag){
            timesToFlipScout--;
        }
    }

    void OnMouseDown()
    {
        print("This bug is dead");
        OnSquashed.Invoke(currentMS, gameObject.transform.parent.gameObject);
    }

    void OnDrawGizmosSelected() {
        Gizmos.color = Color.darkRed;
        Gizmos.DrawWireSphere(transform.position, maxRadius);

    }
}
