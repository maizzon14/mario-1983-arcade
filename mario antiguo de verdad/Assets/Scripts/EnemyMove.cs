using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    public float speed = 2f;
    public int direction = 1;

    Rigidbody2D rb;
    public bool isTurned = false;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if(!isTurned)
        {
            rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(isTurned && collision.collider.CompareTag("Suelo"))
        {
            rb.linearVelocity = new Vector2(0f, 0f);
        }
    }
}
