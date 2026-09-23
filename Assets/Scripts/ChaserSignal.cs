using UnityEngine;
using UnityEngine.Events;

public class ChaserSignal : MonoBehaviour
{
    public UnityEvent<bool> InBody;
    public bool overlappingBody = false;

    void OnTriggerEnter2D(Collider2D collision)
    {
        overlappingBody = true;
        InBody.Invoke(overlappingBody);
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        overlappingBody = false;
        InBody.Invoke(overlappingBody);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.aliceBlue;
        Gizmos.DrawWireSphere(transform.position, 0.25f);
    }
}
