using UnityEngine;

public class Delivery : MonoBehaviour
{
    [SerializeField] float deliveryDelay = 0.5f;
    bool hasPackage;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Package") && !hasPackage)
        { 
            Debug.Log("Package picked up");
            hasPackage = true;
            GetComponent<ParticleSystem>().Play();
            Destroy(collision.gameObject, deliveryDelay);
        }

        if(collision.CompareTag("customer") && hasPackage)
        {
            GetComponent<ParticleSystem>().Stop();
            Debug.Log("Package delivered");
            hasPackage = false;
            Destroy(collision.gameObject, deliveryDelay);
        }
    }
}
