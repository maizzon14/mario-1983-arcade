using UnityEngine;

public class TocarTecho : MonoBehaviour
{
    public bool touchCeiling = false;
    public bool touchEnemy = false;
    public GameObject tocarTecho;
    private LayerMask layerEnemigos;
    private void Awake()
    {
        tocarTecho.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Suelo"))
        {
            touchCeiling = true;

            if (touchCeiling)
            {
                tocarTecho.SetActive(true);
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        touchCeiling = false;
        tocarTecho.SetActive(false);
    }
}