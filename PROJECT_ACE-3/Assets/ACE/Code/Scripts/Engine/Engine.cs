using UnityEngine;

namespace PROJECT_ACE_SIM{

    public class Engine : MonoBehaviour
    {
        #region Variables
        [Header("Engine Properties")]
        public float maxForce = 200000f;
        public float maxRPM = 12000f;
        public AnimationCurve powerCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        #endregion

        [Header("Turbine")]
        public Turbine turbine;
        #region Builtin Methods

        #endregion

        #region Custom Methods
        public Vector3 CalculateForce(float throttle){

            // Calculate Power
            float finalThrottle = Mathf.Clamp01(throttle);
            finalThrottle = powerCurve.Evaluate(finalThrottle);

            // Calculate RPM
            float currentRPM = finalThrottle * maxRPM;
            if(turbine){
                turbine.HandleTurbine(currentRPM);
            }
            float finalPower = finalThrottle * maxForce;
            Vector3 finalForce = transform.forward * finalPower;
            return finalForce;
        }
        #endregion

    }

}