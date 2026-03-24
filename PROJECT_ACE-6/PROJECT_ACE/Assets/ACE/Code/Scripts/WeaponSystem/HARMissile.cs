using UnityEngine;

namespace PROJECT_ACE_SIM{

    public class HARMissile : MonoBehaviour
    {

        private Transform target;

        public void FireMissile(string targetName){
            target = GameObject.FindGameObjectWithTag(targetName).transform;
            Debug.Log(target);
        }
    }

}