using UnityEngine;

namespace PROJECT_ACE_SIM{

    public class TargetHomingRadar : MonoBehaviour
    {
        public SAM missile;
        private GameObject newTarget;

        private void OnTriggerEnter(Collider detection){
            newTarget = GameObject.FindGameObjectWithTag(detection.tag);
            if(newTarget != null){
                missile.target = newTarget.transform;
            }
        }
    
    }

}