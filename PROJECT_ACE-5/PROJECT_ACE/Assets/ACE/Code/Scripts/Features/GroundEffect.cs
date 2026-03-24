using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PROJECT_ACE_SIM{

    public class GroundEffect : MonoBehaviour
    {

        #region   Variables
        public float maxGroundDistance = 3f;
        public float liftForce = 2500f;
        private Rigidbody rigidBody;
        #endregion

        #region Builtin Methods
        // Start is called before the first frame update
        void Start()
        {
            rigidBody = GetComponent<Rigidbody>();
        }

        // Update is called once per frame
        void FixedUpdate()
        {
            if(rigidBody){
                HandleGroundEffect();
            }
        }
        #endregion

        #region Custom Methods
        protected virtual void HandleGroundEffect(){
            RaycastHit hit;
            if(Physics.Raycast(transform.position, Vector3.down, out hit)){
                if(hit.transform.tag == "ground" && hit.distance < maxGroundDistance){
                    float distance = maxGroundDistance - hit.distance;
                    float finalForce = liftForce *  distance;
                    rigidBody.AddForce(Vector3.up * finalForce);
               }
            }
        }
        #endregion
    }

}