using UnityEngine;

public class TpDer : MonoBehaviour
{
    [SerializeField] private Transform tpIzq;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Enemy")) return;

        Rigidbody2D rb = collision.attachedRigidbody;
        if (rb != null) rb.position = tpIzq.position;
        else collision.transform.position = tpIzq.position;
    }
}
