using System.IO;
using UnityEngine;

namespace PROJECT_ACE_SIM{

    public class TargetingPodController : MonoBehaviour
    {

        #region Variables

        public Transform sensorHead;
        public Camera eosSensorCamera;
        public GameObject laserDesignator;
        public bool isEnabled = false;
        private float sensorHeadXRotation = 0f;
        private float sensorHeadYRotation = 0f;
        public float currentSensorXRotation = 0f;
        public float currentSensorYRotation = 0f;
        public float rotationIncrement = 0.5f;
        private bool returnState = false;
        private float rotationControlValue = 0f;
        public HOTAS hotasInterface;
        public BaseAirplaneInput baseAirplaneInput;
        
        #endregion


        #region Built-in Methods

        void Update()
        {
 
            try{
               if(isEnabled){
                    
                    if(baseAirplaneInput.isSidestickSensorSlewing){
                        ///////////////////////////// Sensor Head Slew Controls /////////////////////////////////
                        laserDesignator.SetActive(true);
                        if(hotasInterface.sideStickControlParameters[17].Equals("0")){
                            sensorHeadXRotation = 0;
                            sensorHeadXRotation += rotationIncrement;
                            if(currentSensorXRotation <= 90f){
                                currentSensorXRotation += rotationIncrement;
                                sensorHead.transform.Rotate(sensorHeadXRotation,0,0);
                            }
                        }

                        if(hotasInterface.sideStickControlParameters[14].Equals("0")){
                            sensorHeadXRotation = 0;
                            sensorHeadXRotation -= rotationIncrement;
                            if(currentSensorXRotation >= -90f){
                                currentSensorXRotation -= rotationIncrement;
                                sensorHead.transform.Rotate(sensorHeadXRotation,0,0);
                            }
                        }

                        if(hotasInterface.sideStickControlParameters[15].Equals("0")){
                            sensorHeadYRotation = 0;
                            sensorHeadYRotation += rotationIncrement;
                            if(currentSensorYRotation <= 90f){
                                currentSensorYRotation += rotationIncrement;
                                sensorHead.transform.Rotate(0, sensorHeadYRotation, 0);
                            }
                        }

                        if(hotasInterface.sideStickControlParameters[16].Equals("0")){
                            sensorHeadYRotation = 0;
                            sensorHeadYRotation -= rotationIncrement;
                            if(currentSensorYRotation >= -90f){
                                currentSensorYRotation -= rotationIncrement;
                                sensorHead.transform.Rotate(0,  sensorHeadYRotation, 0);
                            }
                        }

                        if(hotasInterface.sideStickControlParameters[9].Equals("0")){
                            centerZeroSensorHeadPosition();
                        }

                        rotationControlValue = float.Parse(hotasInterface.sideStickControlParameters[8]);
                        rotationIncrement = hotasInterface.mapValues(rotationControlValue, 0, 1023, 0, 10);
                        ///////////////////////////// Sensor Head Slew Controls /////////////////////////////////

                    }
                }else{
                    laserDesignator.SetActive(true); // Test Change
                }
                returnState = hotasInterface.sideStickControlParameters[5].Equals("1") ? enableEOSSensorCamera() : false;  
            }catch{}
        }

        #endregion


        #region Custom Methods
        
        private void centerZeroSensorHeadPosition(){
            sensorHeadXRotation = 0;
            sensorHeadYRotation = 0;
            currentSensorXRotation = 0;
            currentSensorYRotation = 0;
            sensorHead.transform.rotation = new Quaternion(0,0,0,0);   
        }

        private bool enableEOSSensorCamera(){
            if(isEnabled){
                isEnabled = false;
                return isEnabled;
            }else{
                isEnabled = true;
                return isEnabled;
            }
        }

        #endregion
    }

}