using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace PROJECT_ACE_SIM{

    [RequireComponent(typeof(WheelCollider))]
    public class Wheels : MonoBehaviour
    {

        #region Variables
        [Header("Wheel Property")]
        public  Transform wheelGraphic;
        public bool isBraking = false;
        public bool isSteering = false;
        public float brakePower = 2f;

        private float finalSteerAngle;
        public float steerAngle = 10f;
        public float steerSmoothSpeed = 50f;
        private float finalBrakeForce;

        private WheelCollider WheelCol;
        private Vector3 worldPos;
        private Quaternion worldRot;
        #endregion

        #region Builtin Methods
        void Start(){
            WheelCol = GetComponent<WheelCollider>();
        }
        #endregion

        #region Custom Methods
        public void InitWheel(){
            if(WheelCol){
                WheelCol.motorTorque = 0.00000000000000001f;
            } 
        }

        public void HandleWheel(BaseAirplaneInput input){
            if(WheelCol){
                WheelCol.GetWorldPose(out worldPos, out worldRot);
                if(wheelGraphic){
                    wheelGraphic.rotation = worldRot;
                    wheelGraphic.position = worldPos;
                }

                if(isBraking){
                    if(input.WheelBrakes > 0.1f){
                        finalBrakeForce = Mathf.Lerp(finalBrakeForce, input.WheelBrakes * brakePower, Time.deltaTime);
                        WheelCol.brakeTorque = finalBrakeForce;
                    }else{
                        WheelCol.brakeTorque = 0f;
                        WheelCol.motorTorque = 0.00000000000000001f;
                    }
                }

                if(isSteering){
                    finalSteerAngle = Mathf.Lerp(finalSteerAngle, input.Yaw * steerAngle, Time.deltaTime *  steerSmoothSpeed);
                    WheelCol.steerAngle = input.Yaw * steerAngle;
                }
            }
        }
        #endregion
    }


}