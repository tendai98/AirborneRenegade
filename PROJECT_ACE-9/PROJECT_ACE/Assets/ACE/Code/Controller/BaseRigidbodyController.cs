using UnityEngine;


namespace PROJECT_ACE_SIM
{

    [RequireComponent(typeof(Rigidbody))]
    public class BaseRigidbodyController : MonoBehaviour
    {

        #region Variables
        protected Rigidbody rigidBody;
        #endregion

        #region BuiltIn Methods
        // Start is called before the first frame update
        public virtual void Start()
        {
            rigidBody = GetComponent<Rigidbody>();
        }

        // Update is called once per frame
        void FixedUpdate()
        {
            if(rigidBody){
                HandlePhysics();
            }
        }
        #endregion

        #region  CustomMethods

        protected  virtual void HandlePhysics(){}

        #endregion

    }

}