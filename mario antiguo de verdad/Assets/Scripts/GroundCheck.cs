using UnityEngine;

public class GroundCheck : PlayerScript
{
    private PlayerScript player;

    private void Awake()
    {
        player = GetComponentInParent<PlayerScript>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Suelo"))
        {
            //player.SetGround(true);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Suelo"))
        {
            //player.SetGround(false);
        }
    }
}
