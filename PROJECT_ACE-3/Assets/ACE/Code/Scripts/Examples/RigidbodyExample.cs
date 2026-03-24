using UnityEngine;

public class RigidbodyExample : MonoBehaviour
{

    #region Variables
    private Rigidbody rigidBody;
    #endregion

    // Start is called before the first frame update
    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(rigidBody){
            Vector3 wantedForce = transform.up * (rigidBody.mass * Physics.gravity.magnitude);
            rigidBody.AddForce(wantedForce);
            Debug.DrawRay(transform.position, wantedForce, Color.green);
        }
    }
}
