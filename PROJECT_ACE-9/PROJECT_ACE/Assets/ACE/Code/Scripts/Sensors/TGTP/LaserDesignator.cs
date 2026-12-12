using UnityEngine;


namespace PROJECT_ACE_SIM {

    public class LaserDesignator : MonoBehaviour
    {
        public string currentTarget = null;
        private string detectedTarget = null; 
        public bool isTargetDesignated = false;
        public bool isGimbalLocked = false;
        public bool isDesignationError = false;

        private Transform targetLocation;
        public Transform sensorGimbal;
        private float sensorGimbalXRotation = 0f;
        private float sensorGimbalYRotation = 0f;
        public const float MIN_GIMBAL_LOCK_ANGLE = 90f;
        public const float MAX_GIMBAL_LOCK_ANGLE = 270f;
        private Vector3 gimbalRotation;

        private void OnTriggerStay(Collider desginatedTarget) {
            if(!isTargetDesignated){
                if(desginatedTarget.tag != "ground" && desginatedTarget.tag != null && desginatedTarget.tag != "Untagged"){
                    detectedTarget = desginatedTarget.tag;
                }else{
                    detectedTarget = null;
                }
            }
        }

        private void ClearDesignationError(){
            isDesignationError = false;
        }

        public void LaserDesignateTarget(){
            if(!isTargetDesignated){
                if(detectedTarget  != null){
                    currentTarget = detectedTarget;
                    targetLocation = GameObject.FindGameObjectWithTag(currentTarget).transform;
                    isTargetDesignated = true;                    
                    Debug.Log("DESIGNATED");
                }else{currentTarget = null;
                    isDesignationError = true;
                    Invoke("ClearDesignationError", 2f);
                    Debug.Log("LOCK ERROR");
                }
            }else{
                currentTarget = null;
                isTargetDesignated = false;
                isGimbalLocked = false;
                Debug.Log("UNDESIGNATED");
            }
        }

        private void HandleSensorGimbals(){

            sensorGimbal.LookAt(targetLocation.position);

            gimbalRotation = sensorGimbal.rotation.eulerAngles;
            sensorGimbalXRotation = gimbalRotation.x;
            sensorGimbalYRotation = gimbalRotation.y;

            gimbalRotation.y = Mathf.Clamp(sensorGimbalYRotation, MIN_GIMBAL_LOCK_ANGLE, MAX_GIMBAL_LOCK_ANGLE);
            gimbalRotation.z = 0f;

            if(gimbalRotation.y == MIN_GIMBAL_LOCK_ANGLE || gimbalRotation.y == MAX_GIMBAL_LOCK_ANGLE){
                isGimbalLocked = true;
            }else{
                isGimbalLocked = false;
            }

            sensorGimbal.rotation = Quaternion.Euler(gimbalRotation);
        }

        private void Update(){
            if(Input.GetKeyDown("i")){
                LaserDesignateTarget();
            }

            if(isTargetDesignated){
                HandleSensorGimbals();
            }

        }

    }

}