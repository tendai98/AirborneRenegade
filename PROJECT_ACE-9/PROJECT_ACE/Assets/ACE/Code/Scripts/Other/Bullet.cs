using UnityEngine;

public class Bullet : MonoBehaviour
{

    public float forwardForce = 0f;
    public float timeOut = 7f;
    private Rigidbody rb;
    public GameObject explosionEffect;
    public GameObject bullet;

    void ExpireObject(){
        Destroy(bullet);
    }

    void Start(){
        rb = GetComponent<Rigidbody>();     
        Invoke("ExpireObject", timeOut); 
    }

    void Update()
    {
        if(rb){
            rb.AddForce((Vector3.right * forwardForce * Time.deltaTime), ForceMode.Acceleration);
        }
    }

    private void OnCollisionEnter(Collision collision) {
        //Instantiate(explosionEffect, transform.position, transform.rotation);   
    }
}
