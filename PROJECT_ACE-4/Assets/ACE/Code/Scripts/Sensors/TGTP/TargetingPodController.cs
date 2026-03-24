using System.IO;
using UnityEngine;

namespace PROJECT_ACE_SIM{

    public class TargetingPodController : MonoBehaviour
    {

        #region Variables

        public Transform sensorHead;
        public Camera eosSensorCamera;
        public bool isEnabled = false;
        private float sensorHeadXRotation = 0f;
        private float sensorHeadYRotation = 0f;
        public float currentSensorXRotation = 0f;
        public float currentSensorYRotation = 0f;
        public float rotationIncrement = 0.5f;
        private bool returnState = false;

        #endregion


        #region Built-in Methods

        void Update()
        {

            if(isEnabled){
                ///////////////////////////// Sensor Head Slew Controls /////////////////////////////////

                if(Input.GetKey(KeyCode.M)){
                    sensorHeadXRotation = 0;
                    sensorHeadXRotation += rotationIncrement;
                    if(currentSensorXRotation <= 90f){
                        currentSensorXRotation += rotationIncrement;
                        sensorHead.transform.Rotate(sensorHeadXRotation,0,0);
                    }
                }

                if(Input.GetKey(KeyCode.N)){
                    sensorHeadXRotation = 0;
                    sensorHeadXRotation -= rotationIncrement;
                    if(currentSensorXRotation >= -90f){
                        currentSensorXRotation -= rotationIncrement;
                        sensorHead.transform.Rotate(sensorHeadXRotation,0,0);
                    }
                }

                if(Input.GetKey(KeyCode.B)){
                    sensorHeadYRotation = 0;
                    sensorHeadYRotation += rotationIncrement;
                    if(currentSensorYRotation <= 90f){
                        currentSensorYRotation += rotationIncrement;
                        sensorHead.transform.Rotate(0, 0, sensorHeadYRotation);
                    }
                }

                if(Input.GetKey(KeyCode.V)){
                    sensorHeadYRotation = 0;
                    sensorHeadYRotation -= rotationIncrement;
                    if(currentSensorYRotation >= -90f){
                        currentSensorYRotation -= rotationIncrement;
                        sensorHead.transform.Rotate(0, 0, sensorHeadYRotation);
                    }
                }

                if(Input.GetKey(KeyCode.P)){
                    centerZeroSensorHeadPosition();
                }
                
                ///////////////////////////// Sensor Head Slew Controls /////////////////////////////////
            }

            returnState = Input.GetKeyDown(KeyCode.T) ? enableEOSSensorCamera() : false;  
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