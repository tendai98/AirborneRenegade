using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace PROJECT_ACE_SIM{
    public class AirplaneCharacteristics : MonoBehaviour
    {
        #region Variables
        [Header("Characteristics")]
        private Rigidbody rigidBody;
        private float startDrag = 0f;
        private float startAngularDrag = 0f;
        public float forwardSpeed = 0f;
        public const float MAX_TAKEOFF_SPEED = 770f;
        public bool enableFlightDynamics = false;
        public float kph = 0f;
        public float maxKph = 2400f;
        public float rbLerpSpeed = 80f;

        [Header("Lift Properties")]
        public float maxLiftPower = 200000f;
        public AnimationCurve liftCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Header("Drag Properties")]
        public float dragFactor = 0.01f;
        public float flapDragFactor = 0.05f;

        [Header("Control Properties")]
        public float pitchSpeed = 50000f;
        public float rollSpeed = 30000f;
        public float yawSpeed = 2000f;
        public float bankSpeed = 2000f;

        [Header("Flight Controls Properties")]
        private float rollAngle = 0f;
        private float angleOfAttack = 0f;
        private float pitchAngle = 0f;


        private BaseAirplaneInput input;

        #region Constants
        private float normalizedKph;
        public float maxMps = 0f;
        const float mpsToKph = 26.0f; 
        #endregion

        #endregion

        #region Custom Methods
        public void InitCharacteristics(Rigidbody currentRigidBody, BaseAirplaneInput currentInput){
            rigidBody = currentRigidBody;
            startDrag = currentRigidBody.drag;
            startAngularDrag = currentRigidBody.angularDrag;
            maxMps = maxKph / mpsToKph;
            input = currentInput;
        }

        public void UpdateCharacteristics(){
            CalculateForwardSpeed();
            CalculateDownForce();
            CalculateAirbrakeForce();
            CalculateLift();

            HandlePitch();
            HandleRoll();

            HandleBanking();
            HandleYaw();
            HandleRigidBodyTransform();
        }

        void CalculateForwardSpeed(){
            Vector3 localVelocity = transform.InverseTransformDirection(rigidBody.velocity);
            forwardSpeed = Mathf.Max(0f, localVelocity.z);
            forwardSpeed = Mathf.Clamp(forwardSpeed, 0f, maxMps);

            kph = forwardSpeed * mpsToKph;
            kph = Mathf.Clamp(kph, 0f, maxKph);
            normalizedKph = Mathf.InverseLerp(0f, maxKph, kph);
        }

        void CalculateDownForce(){

            if(enableFlightDynamics){
                //rigidBody.AddForce(finalLiftForce);
            }
        }

        void CalculateAirbrakeForce(){

            if(enableFlightDynamics){
                //rigidBody.AddForce(finalLiftForce);
            }
        }

        void CalculateLift(){
            angleOfAttack = Vector3.Dot(rigidBody.velocity.normalized, transform.forward);
            angleOfAttack *= angleOfAttack;
            Vector3 liftDirection = transform.up;
            float liftPower = liftCurve.Evaluate(normalizedKph) * maxLiftPower;
            Vector3 finalLiftForce = liftDirection * liftPower  * angleOfAttack;
            
            if(enableFlightDynamics){
                rigidBody.AddForce(finalLiftForce);
            }
        }

        void HandleRigidBodyTransform(){
            if(rigidBody.velocity.magnitude > 112f){
                
                Vector3 updateVelocity = Vector3.Slerp(rigidBody.velocity, transform.forward * forwardSpeed, forwardSpeed * angleOfAttack * Time.deltaTime * rbLerpSpeed);
                rigidBody.velocity = updateVelocity;

                Quaternion updateRotation = Quaternion.Slerp(rigidBody.rotation, Quaternion.LookRotation(rigidBody.velocity.normalized, transform.up), Time.deltaTime * rbLerpSpeed);
                rigidBody.MoveRotation(updateRotation);
            }

        }

        void HandlePitch(){
            Vector3 flatForward = transform.forward;
            flatForward.y = 0f;
            flatForward = flatForward.normalized;
            pitchAngle = Vector3.Angle(transform.forward, flatForward);

            Vector3 pitchTorque = input.Pitch * pitchSpeed * transform.right;
            
            if(enableFlightDynamics){
                rigidBody.AddTorque(pitchTorque);
            }
        }

        void HandleRoll(){
            Vector3 flatRight = transform.right;
            flatRight.y = 0f;
            flatRight = flatRight.normalized;
            rollAngle = Vector3.Angle(transform.right, flatRight);

            Vector3 rollTorque = input.Roll *  rollSpeed * transform.forward;
            
            if(enableFlightDynamics){
                rigidBody.AddTorque(rollTorque);
            }
        }

        void HandleYaw(){
            Vector3 yawTorque = input.Yaw * yawSpeed * transform.up;
            if(kph > 30f){
                rigidBody.AddTorque(yawTorque);
            }
        }

        void HandleBanking(){
            float bankSide = Mathf.InverseLerp(-90f, 90, rollAngle);
            float bankAmount = Mathf.Lerp(-1f, 1f, bankSide);
            Vector3 bankTorque = bankAmount * bankSpeed * transform.up;
            if(enableFlightDynamics){
                rigidBody.AddTorque(bankTorque);
            }
        } 
        #endregion
    }
}