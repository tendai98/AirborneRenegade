
using UnityEngine;
using UnityEditor;

namespace PROJECT_ACE_SIM{

    [CustomEditor(typeof(BaseAirplaneInput))]
    public class BaseAirplaneEditor : Editor
    {

        #region Variables
        private BaseAirplaneInput targetInput;
        #endregion


        #region Builtin Methods
        private void OnEnable() {
            targetInput = (BaseAirplaneInput) target;
        }

        public override void OnInspectorGUI(){
            base.OnInspectorGUI();
            string debugInfo = "";
            // Custom Editor Code

            debugInfo += "Pitch = "+ targetInput.Pitch + "\n";
            debugInfo += "Roll = "+ targetInput.Roll + "\n";
            debugInfo += "Yaw = "+ targetInput.Yaw + "\n";
            debugInfo += "Throttle = "+ targetInput.Throttle + "\n";
            debugInfo += "Wheel Brakes = "+ targetInput.WheelBrakes + "\n";
            debugInfo += "Air Brakes = "+ targetInput.AirBrakes + "\n";
            debugInfo += "Leading Edge Flaps = "+ targetInput.LeadingEdgeFlaps + "\n";
            debugInfo += "Trailing Edge Flaps = "+ targetInput.TrailingEdgeFlaps + "\n";

            GUILayout.Space(20);
            EditorGUILayout.TextArea(debugInfo, GUILayout.Height(200));
            GUILayout.Space(20);
            Repaint();
        }

        #endregion




    }

}