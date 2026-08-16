using System.Collections;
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
    public UnityEvent<MosquitoStates, GameObject> OnSquashed;
    public UnityEvent<MosquitoStates, GameObject> OnDrained;
    public Rigidbody2D rb;
    private Transform chaser;
    private Rigidbody2D chaserRB;

    private Vector3 movementVect;
    private float speed = 1f;
    private float seekLowerRange = 1.0f;
    private float seekUpperRange = 2.5f;
    private float maxRadius = 2.5f;
    private float timeToFull = 3.0f;
    private float timeSucked = 0.0f;

    private MosquitoStates currentMS;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentMS = MosquitoStates.Attract;
        chaserRB = chaser.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        FSM();
    }

    private IEnumerator SeekNewPosition()
    {
        if(currentMS != MosquitoStates.Suck || currentMS != MosquitoStates.Draining){
            float waitTime = Random.Range(seekLowerRange, seekUpperRange);
            yield return new WaitForSeconds(waitTime);
            Vector2 seekPos = Random.insideUnitCircle * maxRadius;
            chaserRB.MovePosition(seekPos);
            StartCoroutine(SeekNewPosition());
            //potentially have the mosquito manuever an invisible gameobejct with a collider around so that when it moves it into something it can collide with, then
            //it will move towards it and then shrink the search circle
        }
    }

    private void FSM()
    {
        switch (currentMS)
        {
            case MosquitoStates.Attract:
                Vector2 linVel = chaser.position + transform.position; 
                rb.linearVelocity = linVel.normalized * speed;
            break;
            case MosquitoStates.Scout:
            
            break;
            case MosquitoStates.SeekSpot:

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
        currentMS = MosquitoStates.Suck;
    }

    void OnMouseDown()
    {
        print("This bug is dead");
        OnSquashed.Invoke(currentMS, gameObject);
    }

    //we should look to a random point within the mosquito's range and then ahve it seek to it, but then have it recalculate the position it wants to get to after a random
    //amount of time. Also it should move very erractically so it's like jittering the entire time that it's flying around and stuff. The moment taht the mosquito detects a
    //position taht is within the player we should have it seek it, then narrow their search radius, then it will fly around on the surface, making sure that it's colliding 
    //with the body object the entire time before settling down adn sucking after some time.
}
