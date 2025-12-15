using System.Runtime.Serialization;
using UnityEngine;

public class GirarEnemigo : TocarTecho
{
    public float fuerzaSalto = 5f;
    private void OnTriggerEnter2D(Collider2D enemigo)
    {
        if (!enemigo.gameObject.CompareTag("Enemy")) return;
        
        touchEnemy = true;

        var move = enemigo.GetComponent<EnemyMove>();
        var rb = enemigo.GetComponent<Rigidbody2D>();

        if (move == null || rb == null) return;

        bool estabaTumbado = move.isTurned;
        bool estabaBocaAbajo = Mathf.Abs(enemigo.transform.eulerAngles.z - 180f) < 1f;

        enemigo.transform.Rotate(0f, 0f, 180f);
        rb.AddForce(Vector2.up * fuerzaSalto, ForceMode2D.Impulse);

        if (estabaTumbado && estabaBocaAbajo)
        {
            move.isTurned = false;
        }
        else
        {
            move.isTurned = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        touchEnemy = false;
    }
}
