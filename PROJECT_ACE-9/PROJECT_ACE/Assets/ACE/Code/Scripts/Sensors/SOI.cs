using UnityEngine;

namespace PROJECT_ACE_SIM {
    public class SOI : MonoBehaviour
    {
        public HOTAS hotasInterface;
        public const string RADAR_SOI_MODE = "RADAR";
        public const string EOS_SOI_MODE = "EOS";

        public Radar radar;
        public LaserDesignator targetingPod;
        public string currentSOI;

        private void Start() {
            currentSOI = EOS_SOI_MODE;  
            radar.SetRadarSOI(false);  
        }

        private void Update(){

            if(Input.GetKeyDown("z")){
                currentSOI = RADAR_SOI_MODE;
                radar.SetRadarSOI(true);
            }

            if(Input.GetKeyDown("x")){
                currentSOI = EOS_SOI_MODE;
                radar.SetRadarSOI(false);
            }

        }

    }
}
