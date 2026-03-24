
using UnityEngine;

namespace PROJECT_ACE_SIM {

    public class DestructionLogic : MonoBehaviour
    {
        public GameObject missileFireEffect;
        public AudioClip destructionSFX;
        private AudioSource destructionAudio;

        private void GameOver(){
            Debug.Log("GAME OVER");
        }


        public void DestroyObject(){
            destructionAudio = gameObject.AddComponent<AudioSource>();
            destructionAudio.clip = destructionSFX;
            destructionAudio.volume = 0.6f;
            destructionAudio.Play();
            Instantiate(missileFireEffect, transform.position, transform.rotation);

            if(gameObject.tag.Contains("F16-RENEGADE")){
                GameOver();
            }
        }
    }
}