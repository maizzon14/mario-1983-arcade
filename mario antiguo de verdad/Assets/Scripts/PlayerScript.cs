using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    Rigidbody2D rb;
    public Vector2 move;
    public float speed = 10.0f;
    public float jumpForce = 75.0f;
    PlayerInput input;
    public bool IsGrounded = false;
    bool facingRight = true;

    public float minX = -8.4f;
    public float maxX = 8.4f;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        input = GetComponent<PlayerInput>();
    }

    void Update()
    {
        move = input.actions["Move"].ReadValue<Vector2>();

        if (move.x > 0.01f && !facingRight)
        {
            Flip();
        }
        else if (move.x < -0.01f && facingRight)
        {
            Flip();
        }
    }
    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;                  
        transform.localScale = scale;
    }
    private void FixedUpdate()
    {
        rb.linearVelocityX = move.x * speed;

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if(other.collider.CompareTag("Enemy") && other.transform.rotation.eulerAngles.z == 180f)
        {
            other.gameObject.SetActive(false);
        }
        else if(other.collider.CompareTag("Enemy"))
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Suelo"))
        {
            IsGrounded = true;
        }
    }

    public void Jump(InputAction.CallbackContext callbackcontext)
    {
        if (callbackcontext.performed && IsGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            IsGrounded = false;
        }
    }
}
