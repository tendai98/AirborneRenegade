using UnityEngine;

namespace PROJECT_ACE_SIM{

    public class AAMissile : MonoBehaviour
    {
        private Transform target;
        private AudioSource missileAudio;
        public AudioClip missileLaunchSFX;
        private float accelerationTime = 3f;
        private float accelerationActiveTime = 0f;
        
        private float MISSLE_ARM_TIMER = 4f;
        private float MISSLE_SELF_DESTRUCT_TIMER = 20f;
        private float missileTimeoutTimer = 0f;
        private float missileTimer = 0f;

        private float missileSpeed = 0f;
        private float acceleration = 30f;
        private float missileSpeedFactor = 3f;
        private float blastRadius = 10f;
        private float turnRate = 10f;
        private bool isAccelerating = false;
        private bool isMissledFired = false;
        private bool isMissleTracking = false;
        private bool isColliderActive = false;
        private bool isTargetDestroyed = false;

        private Quaternion guideRotation;
        public Rigidbody rb;

        public GameObject missileGameObject;
        public GameObject missileExplosionEffect;
        private BoxCollider missileCollider;
        public ParticleSystem rocketMotor;

        private void OnCollisionEnter(Collision collision) {
            if(isMissledFired){
                isTargetDestroyed = true;
                Instantiate(missileExplosionEffect, transform.position, transform.rotation);
                Collider [] colliders = Physics.OverlapSphere(transform.position, blastRadius);
               
                foreach (Collider targetObject in colliders)
                {
                    DestructionLogic destruction = targetObject.GetComponent<DestructionLogic>();

                    if(destruction != null){
                        destruction.DestroyObject();
                        break;
                    }    
                }
                
                Destroy(missileGameObject);
            }
        }

        private void Start(){
            rocketMotor.enableEmission = false;
        }

        private void FixedUpdate(){
            if(isMissledFired){
                FlyMissle();
                GuideMissle();
            }

            if(!isColliderActive){
                if(isMissledFired && (Time.time - missileTimer) > MISSLE_ARM_TIMER){
                    isColliderActive = true;
                    missileCollider = missileGameObject.AddComponent<BoxCollider>();
                    missileCollider.center = new Vector3(-0.015f, -0.01f, 0.2f);
                    missileCollider.size =  new Vector3(0.12f, 0.13f, 2.65f);
                    rb.useGravity = true;
                }
            }

            if(isMissledFired && !isTargetDestroyed){
                if((Time.time - missileTimeoutTimer) > MISSLE_SELF_DESTRUCT_TIMER){
                    Destroy(missileGameObject);
                }
            }
        }

        private void GuideMissle(){
            isMissleTracking = true;
            Vector3 relativePosition = target.position - transform.position;
            guideRotation = Quaternion.LookRotation(relativePosition, transform.up);
        }

        private void ActivateMissle(){
            accelerationActiveTime  = Time.time;
            rb = missileGameObject.AddComponent<Rigidbody>();
            rb.mass = 1.0f;
            rb.drag = 0f;
            rb.angularDrag = 0.05f;
            rb.constraints = RigidbodyConstraints.None;
            rocketMotor.enableEmission = true;
            missileTimer = Time.time;
            missileTimeoutTimer = Time.time;

            missileAudio = gameObject.AddComponent<AudioSource>();
            missileAudio.clip = missileLaunchSFX;
            missileAudio.volume = 1;
            missileAudio.Play();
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