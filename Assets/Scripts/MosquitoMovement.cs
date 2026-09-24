using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using Vector2 = UnityEngine.Vector2;
using Quaternion = UnityEngine.Quaternion;
using Random = UnityEngine.Random;

public enum MosquitoStates{
    FlyBy,//dives towards the target and flies back to check if it is worth pursuing
    Orbit,
    Suck,
    Draining
}

public class MosquitoMovement : MonoBehaviour
{
    [HideInInspector]
    public UnityEvent<MosquitoStates, GameObject> OnSquashed;
    [HideInInspector]
    public UnityEvent<MosquitoStates, GameObject> OnDrained;
    
    [Header("Drag in!")]
    public Rigidbody2D rb;
    public Transform chaser;
    public Animator anim;
    private Rigidbody2D chaserRB;
    private ChaserSignal cs;

    private Vector2 curChaserPos;

    private bool OnBody = false;

    [Header("Speed")]
    public float base_speed = 0.75f;
    public float range_speed = 2.25f;
    private float speed;

    private float maxRadius = 2.5f;

    [Header("Wait Time")]
    public float base_waitTime = 2.5f;
    public float range_waitTime = 1.5f;
    private float waitTime;

    [Header("Suck Time")]
    private float base_timeToFull = 2.5f;
    public float range_timeToFull = 0.5f;
    private float timeSucked = 0.0f;
    private float timeToFull;

    private MosquitoStates currentMS;

    private Quaternion[] leftRightArray;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        leftRightArray = new Quaternion[2] { Quaternion.Euler(0,0,0), Quaternion.Euler(0,180,0) };

        speed = Random.Range(base_speed, base_speed + range_speed);
        timeToFull = Random.Range(base_timeToFull, base_timeToFull + range_timeToFull);

        currentMS = MosquitoStates.FlyBy;
        chaserRB = chaser.GetComponent<Rigidbody2D>();
        cs = chaser.gameObject.GetComponent<ChaserSignal>();

        cs.InBody.AddListener(IsChaserOnBody);
        StartCoroutine("FSMAction");
    }

    // Update is called once per frame
    void Update()
    {
        FSM();
    }

    private void FSM()
    {
        switch (currentMS)
        {
            case MosquitoStates.FlyBy:
            case MosquitoStates.Orbit:
                Vector2 linVel = chaser.position - transform.position; 
                linVel.Normalize();
                float noise = Mathf.PerlinNoise(Time.time * 2f, 30f);
                float angle = (noise - 0.5f) * 2f * 90f;

                Vector2 jitteredDirection = Quaternion.Euler(0f, 0f, angle) * linVel;

                rb.linearVelocity = jitteredDirection * (speed/waitTime);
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
                curChaserPos = RecursiveCloserPosition();
                chaserRB.MovePosition(curChaserPos);
            break;
            case MosquitoStates.Orbit:
                chaserRB.MovePosition(curChaserPos);
                if(Vector2.Distance(transform.position, curChaserPos) < 0.25f)
                {
                    StartCoroutine(GiveTimeToSuck(Vector2.Distance(transform.position, curChaserPos)/speed));
                }
                else
                { 
                    currentMS = MosquitoStates.Suck;
                    StartCoroutine("FSMAction");
                }
            yield break;
            case MosquitoStates.Suck:
                anim.SetBool("Landed", true);
                print("THIS SHOUDL CHANGE THE FUCKING ANIMTAION");
            yield break;
        }

        waitTime = Random.Range(base_waitTime, base_waitTime + range_waitTime);
        RotateDirectionFacing(curChaserPos);

        yield return new WaitForSeconds(waitTime);
        StartCoroutine("FSMAction");
    }

    private IEnumerator GiveTimeToSuck(float time)
    {
        yield return new WaitForSeconds(time);
        currentMS = MosquitoStates.Suck;
        StartCoroutine("FSMAction");
        print("I am ENTERING SUCK");
    }

    private Vector2 RecursiveCloserPosition()
    {
        float prevDistance = Vector2.Distance(curChaserPos, Vector2.zero);
        for(int i = 0; i < 20; i++)
        {
            Vector2 newPos = new Vector2(transform.position.x, transform.position.y) + UnityEngine.Random.insideUnitCircle * maxRadius;
            if(Vector2.Distance(newPos, Vector2.zero) < prevDistance)
            {
                return newPos;
            }
        }
        return transform.position;
    }

    private void RotateDirectionFacing(Vector2 newLocation)
    {
        if(transform.position.x > newLocation.x){ transform.rotation = leftRightArray[0]; }
        else { transform.rotation = leftRightArray[1]; }
    }

    private void IsChaserOnBody(bool onBody)
    {
        OnBody = onBody;
        if(OnBody)
        {
            currentMS = MosquitoStates.Orbit;
        }
    }

    void OnMouseDown()
    {
        anim.SetBool("Landed", false);
        OnSquashed.Invoke(currentMS, gameObject.transform.parent.gameObject);
    }
}
