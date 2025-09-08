using UnityEngine;

public class SphereControl : MonoBehaviour
{

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Brick"))
        {
            Debug.Log("Sphere OnCollsionEnter called");
        }
    }
    
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Brick"))
        {
            Debug.Log("Sphere OnCollsionExit called");
        }
    }
    
    
    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Brick"))
        {
            Debug.Log("Sphere OnCollsionStay called");
        }
    }
    
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Brick"))
        {
            Debug.Log("Sphere OnTriggerEnter called");
        }
    }
    
    private void OnTriggerExit(Collider collision)
    {
        if (collision.gameObject.CompareTag("Brick"))
        {
            Debug.Log("Sphere OnTriggerExit called");
        }
    }
    
    
    private void OnTriggerStay(Collider collision)
    {
        if (collision.gameObject.CompareTag("Brick"))
        {
            Debug.Log("Sphere OnTriggerStay called");
        }
    }
}
