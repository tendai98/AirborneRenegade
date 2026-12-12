using UnityEngine;

namespace PROJECT_ACE_SIM {

    public class CRAMRadar : MonoBehaviour
    {
        private string currentTarget;
        private Transform targetLocation;
        public Transform ZGunSwivel;
        public Transform YGunSwivel;
        public Transform RadarGimbal;
        public Transform Turret;
        public float TurretRotationSpeed;

        private GameObject target;
        private Vector3 MainGimbalRotation, ZGimbal, YGimbal;
        private Vector3 TurretRotation;
        private float Gx;
        private bool isTurretEnabled = false;

        public string mainTarget = "F16-RENEGADE";

        private void Update(){
            if(isTurretEnabled){
                TurretTrackTarget();
                RotateGunTurret();
            }

        }

        private void TurretTrackTarget(){

            target = GameObject.FindGameObjectWithTag(mainTarget);

            if(target){
                targetLocation = target.transform;
                RadarGimbal.LookAt(targetLocation.position);
                MainGimbalRotation = RadarGimbal.rotation.eulerAngles;

                YGimbal = MainGimbalRotation;
                ZGimbal = MainGimbalRotation;

                YGimbal.y += 90f;
                YGimbal.x = YGimbal.z = 0f;

                Gx = ZGimbal.x;
                ZGimbal.x = ZGunSwivel.rotation.eulerAngles.x;
                ZGimbal.y = ZGunSwivel.rotation.eulerAngles.y;
                ZGimbal.z += Gx;

                ZGunSwivel.rotation = Quaternion.Euler(ZGimbal);
                YGunSwivel.rotation = Quaternion.Euler(YGimbal);
            }
           
        }

        private void RotateGunTurret(){
            
            Turret.Rotate(TurretRotationSpeed, 0f, 0f, Space.Self);
        }

        private void OnTriggerEnter(Collider collider) {
            if(collider.tag.Equals(mainTarget) && !isTurretEnabled){
                isTurretEnabled = true;
            }
        }

    }

}