
using UnityEngine;

namespace PROJECT_ACE_SIM {

    public class DestructionLogic : MonoBehaviour
    {
        public GameObject missileFireEffect;
        public GameObject targetGameObject;
        public AudioClip destructionSFX;
        public float SelfDestructTimeDelay = 5f;
        private AudioSource destructionAudio;

        public void DestroyObject(){
            destructionAudio = gameObject.AddComponent<AudioSource>();
            destructionAudio.clip = destructionSFX;
            destructionAudio.volume = 0.6f;
            destructionAudio.Play();
            Instantiate(missileFireEffect, transform.position, transform.rotation);
            Invoke("SelfDestruct", SelfDestructTimeDelay);
        }

        private void SelfDestruct(){
            if(targetGameObject != null){
                Destroy(targetGameObject);
            }
            Destroy(gameObject);
        }
    }
}