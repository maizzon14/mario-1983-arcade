using UnityEngine;

public class TpIzq : MonoBehaviour
{
    [SerializeField] private Transform tpDer;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Enemy")) return;

        Rigidbody2D rb = collision.attachedRigidbody;
        if (rb != null) rb.position = tpDer.position;
        else collision.transform.position = tpDer.position;
    }
}
