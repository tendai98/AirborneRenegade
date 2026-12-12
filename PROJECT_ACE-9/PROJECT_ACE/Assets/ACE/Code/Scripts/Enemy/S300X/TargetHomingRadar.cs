using UnityEngine;

namespace PROJECT_ACE_SIM{

    public class TargetHomingRadar : MonoBehaviour
    {
        public SAM missile;
        private GameObject newTarget;
        private string targetMark = "F16";

        private void OnTriggerEnter(Collider detection){
            if(detection.tag.Contains(targetMark)){
                newTarget = GameObject.FindGameObjectWithTag(detection.tag);
                if(newTarget != null){
                    missile.target = newTarget.transform;
                }
            }
        }
    
    }

}