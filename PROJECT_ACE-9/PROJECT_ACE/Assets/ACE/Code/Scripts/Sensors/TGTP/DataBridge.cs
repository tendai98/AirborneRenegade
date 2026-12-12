using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

namespace PROJECT_ACE_SIM{

    public class DataBridge : MonoBehaviour
    {
        #region Variables
    
        public Camera eosSensorCamera;
        public TargetingPodController tpodController;
        public LaserDesignator designator;
        const string TARGETING_POD_IP = "127.0.0.1";
        const int TARGETING_POD_PORT = 1111; 
        const int IMG_WIDTH = 400;
        const int IMG_HEIGHT = 400;
        
        const float MIN_CAMERA_FOV = 10f;
        const float MAX_CAMERA_FOV = 20f;
        public float currentFOV = 20f;

        private UdpClient frameDataClient;
        private Thread dataTransmissionThread;
        private RenderTexture screenTexture;
        private Texture2D renderedTexture;
        private byte[] frameData;
        private byte[] frameLengthParameterArray;
        private byte[] endTransmissionFlag = new byte[] {0x54, 0x47, 0x50, 0x2d, 0x54, 0x58};
        public bool isEnabled = false;
        public int viewRatio = 2;
        private bool returnState = false;
        public HOTAS hotasInterface;

        #endregion

        #region Default Methods
        void Start(){
            frameDataClient = new UdpClient();
        }

        void Update()
        {
            try{

                returnState = isEnabled ? eosSensorCapture() : false;
                returnState = hotasInterface.sideStickControlParameters[5].Equals("1") ? enableEOSSensorCamera() : false;

                HandleEOSCameraFOV();
                RunEOSFrameCapture();

            }catch{}   
        }
        #endregion


        #region Custom Methods

        private void HandleEOSCameraFOV(){
            if(Input.GetKeyDown("b") && currentFOV < MAX_CAMERA_FOV && currentFOV > 0f ){
                currentFOV++;
                eosSensorCamera.fieldOfView = currentFOV;
            }

            if(Input.GetKeyDown("n") && currentFOV > MIN_CAMERA_FOV){
                currentFOV--;
                eosSensorCamera.fieldOfView = currentFOV;
            }
        }

        private void RunEOSFrameCapture(){
            if(isEnabled){
                eosSensorCapture();
            }
        }

        private bool eosSensorCapture(){

            try{
                screenTexture = new RenderTexture(IMG_WIDTH, IMG_HEIGHT, 16);
                eosSensorCamera.targetTexture = screenTexture;
                RenderTexture.active = screenTexture;
                
                eosSensorCamera.Render();
                
                renderedTexture = new Texture2D(IMG_WIDTH, IMG_HEIGHT);
                renderedTexture.ReadPixels(new Rect(0, 0, IMG_WIDTH, IMG_HEIGHT), 0, 0);
                RenderTexture.active = null;
                frameData = renderedTexture.EncodeToPNG();
                sendImageDataToTargetingPodComputer();
                return true;
            }catch{
                return false;
            }
        }

        private void dataTransmissionThreadMethod(){

            try{
                string frameLengthParameterString = string.Format("TGP-STATUS:{0}", frameData.Length);

                frameLengthParameterArray = Encoding.ASCII.GetBytes(frameLengthParameterString);

                // TGP-POD Frame Transmission

                // Send Frame LEN Parameter
                frameDataClient.Send(frameLengthParameterArray, frameLengthParameterArray.Length, TARGETING_POD_IP, TARGETING_POD_PORT);
                // Send Frame Data
                frameDataClient.Send(frameData, frameData.Length, TARGETING_POD_IP, TARGETING_POD_PORT);
                // Send End of Transmission Marker
                frameDataClient.Send(endTransmissionFlag, endTransmissionFlag.Length, TARGETING_POD_IP, TARGETING_POD_PORT);
               
                // TGP-POD Frame Transmission

                screenTexture = null;
                renderedTexture = null;
                frameData = null;

                frameLengthParameterArray = null;
                frameLengthParameterString = null;
                
            }catch{}
            
            frameData = null;
        }

        private bool sendImageDataToTargetingPodComputer(){
            try{
                dataTransmissionThread = new Thread(dataTransmissionThreadMethod);
                dataTransmissionThread.Start();
                return true;
            }catch{

                return false;
            }
        }

        private bool enableEOSSensorCamera(){
            if(isEnabled){
                isEnabled = false;
                eosSensorCamera.enabled = isEnabled;
                return isEnabled;
            }else{
                isEnabled = true;
                eosSensorCamera.enabled = isEnabled;
                return isEnabled;
            }

        }

        #endregion
    }

}