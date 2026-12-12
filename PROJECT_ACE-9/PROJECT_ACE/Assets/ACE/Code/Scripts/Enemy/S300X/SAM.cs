using UnityEngine;

namespace PROJECT_ACE_SIM{

    public class SAM : MonoBehaviour
    {
        public Transform target;
        public GameObject gameObjectRef;
        private float accelerationTime = 12f;
        
        private float MISSLE_ARM_TIMER = 2f;
        private float MISSLE_SELF_DESTRUCT_TIMER = 30f;
        private float missileTimeoutTimer = 0f;
        private float missileTimer = 0f;

        private float accelerationActiveTime = 0f; 
        private float missileSpeed = 0f;
        private float acceleration = 40f;
        private float missileSpeedFactor = 5f;
        private float blastRadius = 10f;
        private float turnRate = 30f;
        private bool isAccelerating = false;
        private bool isMissledFired = false;
        private bool isMissleTracking = false;
        private bool isColliderActive = false;
        private bool isTargetDestroyed = false;
        private Quaternion guideRotation;
        private Rigidbody rb;

        public GameObject missileGameObject;
        public GameObject missileExplosionEffect;
        private BoxCollider missileCollider;
        public ParticleSystem rocketMotor, rocketFlame;
        public AudioClip explosionAudioClip;
        private AudioSource audioSFX;

        private void OnCollisionEnter(Collision collision) {
            if(isMissledFired){
                
                audioSFX = gameObject.AddComponent<AudioSource>();
                audioSFX.volume = 0.6f;
                audioSFX.clip = explosionAudioClip;
                audioSFX.Play();

                isTargetDestroyed = true;
                Instantiate(missileExplosionEffect, transform.position, transform.rotation);
                Collider [] colliders = Physics.OverlapSphere(transform.position, blastRadius);
           
                foreach (Collider targetObject in colliders)
                {
                    PlayerDestruction destruction = targetObject.GetComponent<PlayerDestruction>();

                    if(destruction != null){
                        destruction.DestroyObject();
                        break;
                    }   
                }
                
                Destroy(missileGameObject);
            }
        }

        private void Start(){
            gameObjectRef = gameObject;
            rb = GetComponent<Rigidbody>();
            rocketMotor.enableEmission = false;
            rocketFlame.enableEmission = false;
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
                    missileCollider.center = new Vector3(0.03f, -0.005f, 0.37f);
                    missileCollider.size =  new Vector3(5f, 5f, 2f);
                }
            }

            if(isMissledFired && !isTargetDestroyed){
                if((Time.time - missileTimeoutTimer) > MISSLE_SELF_DESTRUCT_TIMER){
                    Destroy(missileGameObject);
                }
            }
        }

        private void GuideMissle(){
            if(target != null){
                isMissleTracking = true;
                Vector3 relativePosition = target.position - transform.position;
                guideRotation = Quaternion.LookRotation(relativePosition, transform.up);
            }
        }

        private void ActivateMissle(){
            accelerationActiveTime  = Time.time;
            rb = missileGameObject.AddComponent<Rigidbody>();
            rb.mass = 1.0f;
            rb.drag = 0f;
            rb.angularDrag = 0.05f;
            rb.useGravity = true;
            rb.constraints = RigidbodyConstraints.None;
            rocketMotor.enableEmission = true;
            rocketFlame.enableEmission = true;
            missileTimer = Time.time;
            missileTimeoutTimer = Time.time;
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

        public void ArmMissile(string targetName){
            ActivateMissle();
            target = GameObject.FindGameObjectWithTag(targetName).transform;
            isMissledFired = true;
        }

        private float Since(float since){
            return Time.time - since;
        }
    }

}