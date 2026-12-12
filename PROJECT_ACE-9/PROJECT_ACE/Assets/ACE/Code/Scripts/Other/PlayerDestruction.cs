using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PROJECT_ACE_SIM {

    public class PlayerDestruction : MonoBehaviour
    {

        public List<AudioSource> audioSources;
        public List<string> colliderTags;
        public bool isPlayerGamerOverEnabled = false;
        public Engine engine;
        public Text missionStatus;
        public GameObject ExplosionEffect;

        private void PauseGame(){
            
            if(ExplosionEffect){
                Instantiate(ExplosionEffect, transform.position, transform.rotation);
            }

            Destroy(gameObject);

            if(isPlayerGamerOverEnabled){
                Time.timeScale = 0;
            }
        }

        public void DestroyObject(){
            missionStatus.text = "MISSION FAILED";
            engine.isAuxSoundEnabled = false;
            Invoke("PauseGame", 0.01f);
           
            foreach (AudioSource audioSource in audioSources)
            {
                audioSource.Stop();
            }
        }

        private void OnTriggerEnter(Collider collider) {
            foreach(string tagId in colliderTags){
                if(tagId.Equals(collider.tag)){  
                    DestroyObject();
                }
            }
        }
    }
}