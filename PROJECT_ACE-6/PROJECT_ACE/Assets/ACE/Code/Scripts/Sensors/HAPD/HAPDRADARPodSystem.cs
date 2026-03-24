using UnityEngine;

namespace PROJECT_ACE_SIM{

    public class HAPDRADARPodSystem : MonoBehaviour
    {
        private void OnTriggerEnter(Collider collider) {
             if(collider.tag.Contains("SAM")){                
                Debug.Log("HAPD: "+collider.tag);
            }else if(!collider.tag.Contains("ground") && !collider.tag.Contains("Untagged")){
                Debug.Log("HAPD: "+collider.tag);
            }
        }
    }

}