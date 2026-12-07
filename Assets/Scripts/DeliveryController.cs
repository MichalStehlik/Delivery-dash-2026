using UnityEngine;

public class DeliveryController : MonoBehaviour
{
    bool hasPackage = false;
    [SerializeField] float delay = 1f;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Package") && !hasPackage)
        {
            hasPackage = true;
            Debug.Log("Package picked up");
            GetComponent<ParticleSystem>().Play();
            Destroy(collision.gameObject, delay);
        }

        if (collision.gameObject.CompareTag("Customer") && hasPackage)
        {
            hasPackage = false;
            GetComponent<ParticleSystem>().Stop();
            Debug.Log("Package delivered");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
