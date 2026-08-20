using System;
using System.Collections;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Events;

public enum MosquitoStates{
    Attract,
    Scout,
    SeekSpot,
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


    private Vector3 movementVect;
    private float speed = 1f;
    private float seekLowerRange = 1.0f;
    private float seekUpperRange = 2.5f;
    private float maxRadius = 2.5f;
    private float base_maxRadius = 2.5f;
    private float timeToFull = 3.0f;
    private float timeSucked = 0.0f;
    private float timesToFlipScout;

    private MosquitoStates currentMS;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentMS = MosquitoStates.Attract;
        chaserRB = chaser.GetComponent<Rigidbody2D>();
        cs = chaser.gameObject.GetComponent<ChaserSignal>();

        timesToFlipScout = UnityEngine.Random.Range(5, 12);

        cs.InBody.AddListener(IsChaserOnBody);
        StartCoroutine(SeekNewPosition());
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

    private IEnumerator SeekNewPosition()
    {
        switch (currentMS)
        {
            case MosquitoStates.Attract:
                curChaserPos = RecursiveCloserPosition(AttractConditional);
            break;
            case MosquitoStates.Scout:
                // curChaserPos = RecursiveCloserPosition(ScoutConditional);
                scoutFlipper = !scoutFlipper;
            break;
            case MosquitoStates.SeekSpot:
                maxRadius -= 0.5f;
                curChaserPos = RecursiveCloserPosition(AttractConditional);
                if(maxRadius <= 0.5f && OnBody)
                {
                    currentMS = MosquitoStates.Suck;
                }
                else if(maxRadius <= 0)
                {
                    maxRadius = base_maxRadius;
                    currentMS = MosquitoStates.Attract;
                }
            break;
            case MosquitoStates.Suck:
                StopAllCoroutines();
            break;
        }
        if(currentMS != MosquitoStates.Suck){
            //inefficient but whatever for now
            previousDistance = Vector2.Distance(curChaserPos, Vector2.zero);
            waitTime = UnityEngine.Random.Range(seekLowerRange, seekUpperRange);
            yield return new WaitForSeconds(waitTime);
            StartCoroutine(SeekNewPosition());
        }
    }

    private bool OnBody = false;

    private void IsChaserOnBody(bool onBody)
    {
        OnBody = onBody;
    }

    private bool AttractConditional(Vector2 newPos)
    {
        return Vector2.Distance(newPos, Vector2.zero) >= previousDistance;
    }

    private bool ScoutConditional(Vector2 newPos)
    {
        return scoutFlipper != OnBody;
    }

    private Vector2 RecursiveCloserPosition(Func<Vector2, bool> conditional)
    {
        Vector2 newPos = new Vector2(transform.position.x, transform.position.y) + UnityEngine.Random.insideUnitCircle * maxRadius;
        if(conditional(newPos))
        {
            newPos *= -1;
            if(conditional(newPos))
            {
                newPos = RecursiveCloserPosition(conditional);
            }
        }
        scoutFlipper = !scoutFlipper;
        return newPos;
    }

    private void FSM()
    {
        switch (currentMS)
        {
            case MosquitoStates.Attract:
                chaserRB.MovePosition(curChaserPos);
                Vector2 linVel = chaser.position - transform.position; 
                linVel.Normalize();
                float noise = Mathf.PerlinNoise(Time.time * 2f, 30f);
                float angle = (noise - 0.5f) * 2f * 90f;

                Vector2 jitteredDirection = Quaternion.Euler(0f, 0f, angle) * linVel;

                rb.linearVelocity = jitteredDirection * speed/waitTime;
            break;
            case MosquitoStates.Scout:
                // chaserRB.MovePosition(curChaserPos);
                // linVel = chaser.position - transform.position; 
                // rb.linearVelocity = linVel.normalized * speed;

                // if (OnBody != scoutFlipper && OnBody)
                // {
                //     chaserRB.linearVelocity 
                // }
                // else
                // {
                    
                // }
                // chaserRB.linearVelocity = chaser.position.normalized * speed;

                // if (!OnBody){
                //     chaserRB.linearVelocity *= -1;
                // }

                // //instead of 
                // if(timesToFlipScout <= 0)
                // {
                //     currentMS = MosquitoStates.SeekSpot;
                // }

            break;
            case MosquitoStates.SeekSpot:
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
    

    void OnTriggerEnter2D(Collider2D collision)
    {
        // if(currentMS == MosquitoStates.Scout){
        //     timesToFlipScout--;
        // }
        // else { currentMS = MosquitoStates.Scout; }
        currentMS = MosquitoStates.SeekSpot;
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if(currentMS == MosquitoStates.Scout){
            timesToFlipScout--;
        }
    }

    void OnMouseDown()
    {
        print("This bug is dead");
        OnSquashed.Invoke(currentMS, gameObject.transform.parent.gameObject);
    }

    //we should look to a random point within the mosquito's range and then ahve it seek to it, but then have it recalculate the position it wants to get to after a random
    //amount of time. Also it should move very erractically so it's like jittering the entire time that it's flying around and stuff. The moment taht the mosquito detects a
    //position taht is within the player we should have it seek it, then narrow their search radius, then it will fly around on the surface, making sure that it's colliding 
    //with the body object the entire time before settling down adn sucking after some time.
    //
}
