using System.Collections;
using System.Linq.Expressions;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject derechaPrefab;
    [SerializeField] private GameObject izquierdaPrefab;
    [SerializeField] private float izquierdaIntervalo = 5f;
    [SerializeField] private float derechaIntervalo = 7f;
    public GameObject posIzq;
    public GameObject posDer;

    public int MaxIzq = 3;
    public int MaxDer = 5;

    int contIzq = 0;
    int contDer = 0;

    private void Start()
    {
        StartCoroutine(spawnEnemyIzq(izquierdaIntervalo, izquierdaPrefab));
        StartCoroutine(spawnEnemyDer(derechaIntervalo, derechaPrefab));

    }

    private IEnumerator spawnEnemyIzq(float interval, GameObject enemy)
    {
        while (contIzq < MaxIzq)
        {
            yield return new WaitForSeconds(interval);
            GameObject newEnemy = Instantiate(enemy, posIzq.transform.position, posIzq.transform.rotation);
            StartCoroutine(spawnEnemyIzq(interval, enemy));
            contIzq++;
        }
        
    }
    private IEnumerator spawnEnemyDer(float interval, GameObject enemy)
    {
        while (contDer < MaxDer)
        {
            yield return new WaitForSeconds(interval);
            GameObject newEnemy = Instantiate(enemy, posDer.transform.position, posDer.transform.rotation);
            StartCoroutine(spawnEnemyDer(interval, enemy));
            contDer++;
        }
        

    }
}
