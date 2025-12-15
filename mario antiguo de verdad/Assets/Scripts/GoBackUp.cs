using UnityEngine;

public class GoBackUp : MonoBehaviour
{
    public float tiempoGirado = 2f;
    private bool estaGirandose = false;
    private Coroutine rutinaActual;
    private void Update()
    {
        bool estaBocaAbajo = Mathf.Abs(transform.rotation.eulerAngles.z - 180f) < 1f;


        if (estaBocaAbajo && !estaGirandose)
        {
            estaGirandose = true;
            rutinaActual = StartCoroutine(ResetGiro());
        }
    }
    private System.Collections.IEnumerator ResetGiro()
    {
        yield return new WaitForSeconds(tiempoGirado);

        bool sigueBocaAbajo = Mathf.Abs(transform.eulerAngles.z - 180f) < 1f;
        if (sigueBocaAbajo)
        {
            transform.Rotate(0f, 0f, 180f);
        }
        EnemyMove move = GetComponent<EnemyMove>();
        if (move != null)
        {
            move.isTurned = false;
        }

        estaGirandose = false;
        rutinaActual = null;
    }
}
