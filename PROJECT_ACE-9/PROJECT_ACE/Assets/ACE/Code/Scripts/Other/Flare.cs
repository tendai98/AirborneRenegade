using UnityEngine;

public class Flare : MonoBehaviour
{
    private Rigidbody rb;
    public float gravityDisabledTimeout = 0.1f;
    
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
        Invoke("DeactivateFlareGravity", gravityDisabledTimeout);
    }

    void DeactivateFlareGravity(){
        rb.useGravity = false;
    }
}
