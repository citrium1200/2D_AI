using System.Collections;
using NUnit.Framework;
using UnityEngine;

public class enemyFollow : MonoBehaviour
{
    //basic vars
    public float Speed;
    public GameObject Enemy;
    public GameObject Target;
    
    //dash and tracking vars
    [SerializeField] float radius;
    [SerializeField] float dashSpeed;
    private bool hasDashed = true;
    
    //vfx vars
    [SerializeField] ParticleSystem tpVFX;
    

    void Start()
    {
        StartCoroutine(randWait());

    }

    void FixedUpdate()
    {
        Enemy.transform.position = Vector2.MoveTowards(Enemy.transform.position, Target.transform.position, Speed * Time.deltaTime);

        Vector3 randDir = Target.transform.position + Random.insideUnitSphere * radius;
        Debug.DrawLine(transform.position, randDir);

        if (hasDashed == false)
        {
            Vector3 startPosition = transform.position;
            transform.position = Vector3.Lerp(startPosition, randDir, dashSpeed * Time.deltaTime);
            hasDashed = true;
            StartCoroutine(randWait());
        }
    }

    IEnumerator randWait()
    {
        hasDashed = true;
        yield return new WaitForSeconds(Random.Range(5,10));
        hasDashed = false;
    }

    void Update()
    {
        

        if (!hasDashed)
        {
            Debug.Log(hasDashed);
            tpVFX.Play();
        }
    }
}
