using UnityEngine;

public class WeaponsControlSystem : MonoBehaviour
{
    public StoresManagementSystem storesManagementSystem;
    public bool isMasterArmEnabled = false;

    void Start()
    {
        // Enable Master Arm to acitvate weapons system

        if(isMasterArmEnabled){
            // Weapons System Functions
        }

        if(Input.GetKeyDown(KeyCode.M)){
            if(isMasterArmEnabled){
                isMasterArmEnabled = false;
            }else{
                isMasterArmEnabled = true;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
