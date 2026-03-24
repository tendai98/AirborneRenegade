using UnityEngine;
using UnityEditor;

namespace PROJECT_ACE_SIM{

    public class AirplaneMenus{

        [MenuItem("Airplane Tools/Create New Airplane")]
        public static void CreateNewAirplane(){
            GameObject currentSelected = Selection.activeGameObject;

            if(currentSelected){
                AirplaneController currentController = currentSelected.AddComponent<AirplaneController>();
                GameObject currentCOG = new GameObject("COG");
                currentCOG.transform.SetParent(currentSelected.transform);
                currentController.centerOfGravity = currentCOG.transform;
            }
        }
    }

}