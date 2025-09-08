using UnityEngine;

public class TimeBomb : MonoBehaviour
{
    public float totalTime = 5;
    public float explosionForce = 400;
    public float explosionRadius = 5;
    public Transform myTransform;
    
    private float timer;


    private void Start()
    {
        timer = 0;
    }

    
    private void Update()
    {
        timer += Time.deltaTime; //timer = timer + Time.deltaTime;
        if (timer >= totalTime)
        {
            Collider[] cols = 
                Physics.OverlapSphere(myTransform.position, explosionRadius);

            for (int i = 0; i < cols.Length; i++)
            {
                Rigidbody rb = cols[i].GetComponent<Rigidbody>();
                if (rb)
                {
                    rb.AddExplosionForce(
                        explosionForce, 
                        myTransform.position, 
                        explosionRadius);
                }
            }
            Destroy(gameObject);
        }
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(myTransform.position, explosionRadius);
    }
    
}
