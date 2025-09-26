using UnityEngine;

public class Collectible : MonoBehaviour
{
    public float rotationSpeed;
    
    public GameObject onCollectEffect; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
       transform.Rotate(0,rotationSpeed,0);
    }


    private void OnTriggerEnter (Collider other)
    {
        //destuye el obejeto colleccionable
       if (other.CompareTag("Player")) 
    { 
    // Destruye el objeto coleccionable 
    Destroy(gameObject); 
    // instanciar el efecto de partículas 
    Instantiate(onCollectEffect, transform.position, transform.rotation); 
} 
    }
}
