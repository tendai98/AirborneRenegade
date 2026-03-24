using UnityEngine;

namespace PROJECT_ACE_SIM{

    public class AAMissile : MonoBehaviour
    {
        private Transform target;
        private float accelerationTime = 7f;
        private float accelerationActiveTime = 0f; 
        private float missileSpeed = 0f;
        private float acceleration = 40f;
        private float blastRadius = 30f;
        private float blastForce = 700f;
        private float missileSpeedFactor = 10f;
        private float turnRate = 30f;
        private bool isAccelerating = false;
        private bool isMissledFired = false;
        private bool isMissleTracking = false;
        private Quaternion guideRotation;
        public Rigidbody rb;
        
        public GameObject missileGameObject;
        public GameObject missileExplosionEffect;
        public GameObject missileFireEffect;
        public ParticleSystem rocketMotor;

        private void OnCollisionEnter(Collision collision) {
            if(isMissledFired){
                Instantiate(missileExplosionEffect, transform.position, transform.rotation);
                Instantiate(missileFireEffect, transform.position, transform.rotation);
                Collider [] colliders = Physics.OverlapSphere(transform.position, blastRadius);
                
                foreach (Collider targetObject in colliders)
                {
                    Rigidbody r = targetObject.GetComponent<Rigidbody>();
                    if(r != null){
                        r.AddExplosionForce(blastForce, transform.position, blastRadius);
                    }   
                }
                
                Destroy(missileGameObject);
            }
        }

        private void Start(){
            rb = GetComponent<Rigidbody>();
            rocketMotor.enableEmission = false;
        }

        private void FixedUpdate(){
            if(isMissledFired){
                FlyMissle();
                GuideMissle();
            }
        }

        private void GuideMissle(){
            isMissleTracking = true;
            Vector3 relativePosition = target.position - transform.position;
            guideRotation = Quaternion.LookRotation(relativePosition, transform.up);
        }

        private void ActivateMissle(){
            accelerationActiveTime  = Time.time;
            rb.useGravity = true;
            rb.constraints = RigidbodyConstraints.None;
            rocketMotor.enableEmission = true;
        }

        private void FlyMissle(){
            if(Since(accelerationActiveTime) > accelerationTime){
                isAccelerating = false;
                
            }else{
                isAccelerating = true;
            }
                
            if(isAccelerating){
                missileSpeed += missileSpeedFactor * (acceleration * Time.deltaTime);
            }

            rb.velocity = transform.forward * missileSpeed;

            if(isMissleTracking){
                transform.rotation = Quaternion.RotateTowards(transform.rotation, guideRotation, turnRate * Time.deltaTime);
            }
        }

        public void FireMissile(string targetName){
            ActivateMissle();
            target = GameObject.FindGameObjectWithTag(targetName).transform;
            isMissledFired = true;
        }

        private float Since(float since){
            return Time.time - since;
        }
    }

}