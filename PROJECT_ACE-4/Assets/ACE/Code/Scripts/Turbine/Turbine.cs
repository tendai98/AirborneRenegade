using UnityEngine;

public class Turbine : MonoBehaviour
{
    #region Variables
    #endregion


    #region Builtin Methods
    #endregion

    #region Custom Methods
    public void HandleTurbine(float currentRPM){
        float dps = (currentRPM * 360f / 60f) * Time.deltaTime;
        transform.Rotate(Vector3.up, dps);
    }
    #endregion
}
