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
        const string TARGETING_POD_IP = "192.168.1.8";
        const int TARGETING_POD_PORT = 1111;
        private TcpClient dataClient;
        private NetworkStream stream;
        private Thread dataTransmissionThread;
        private RenderTexture screenTexture;
        private Texture2D renderedTexture;
        private byte[] byteArray;
        private byte[] rotationDataArray;
        private byte[] endTransmissionFlag = new byte[] {0x54, 0x47, 0x50, 0x2d, 0x54, 0x58};
        public bool isEnabled = false;
        public int chunkSize = 1400;
        public int viewRatio = 2;
        private bool returnState = false;
        private bool isTransmitting  = false;

        #endregion

        #region Default Methods

        void Update()
        {
            returnState = isEnabled && !isTransmitting ? eosSensorCapture()  : false;
            returnState = Input.GetKeyDown(KeyCode.T) ? enableEOSSensorCamera() : false;   
        }
        #endregion


        #region Custom Methods

        private bool eosSensorCapture(){

            try{
                isTransmitting = true;
                screenTexture = new RenderTexture(Screen.width/viewRatio, Screen.height/viewRatio, 16);
                eosSensorCamera.targetTexture = screenTexture;
                RenderTexture.active = screenTexture;
                
                eosSensorCamera.Render();
                
                renderedTexture = new Texture2D(Screen.width/viewRatio, Screen.height/viewRatio);
                renderedTexture.ReadPixels(new Rect(0, 0, Screen.width / viewRatio, Screen.height / viewRatio), 0, 0);
                RenderTexture.active = null;
                byteArray = renderedTexture.EncodeToPNG();
                sendImageDataToTargetingPodComputer();
                //System.IO.File.WriteAllBytes(Application.dataPath + "/tpod.png", byteArray);
                return true;
            }catch{
                return false;
            }
        }

        private void dataTransmissionThreadMethod(){

            try{
                int fullChunkTransmissionCount = byteArray.Length / chunkSize;
                int remainderChunkSize = byteArray.Length % chunkSize;
                int dataChunkSeek = 0;
                string rotationDataString = string.Format("TGP-RT: {0}", tpodController.currentSensorYRotation);

                for(int count = 0; count < fullChunkTransmissionCount; count++){
                    dataClient = new TcpClient(TARGETING_POD_IP, TARGETING_POD_PORT);
                    stream = dataClient.GetStream();
                    stream.Write(byteArray, dataChunkSeek, chunkSize);
                    dataChunkSeek += chunkSize;
                }

                if(remainderChunkSize > 0){
                    dataClient = new TcpClient(TARGETING_POD_IP, TARGETING_POD_PORT);
                    stream = dataClient.GetStream();
                    stream.Write(byteArray, dataChunkSeek, remainderChunkSize);
                }


                rotationDataArray = Encoding.ASCII.GetBytes(rotationDataString);
                dataClient = new TcpClient(TARGETING_POD_IP, TARGETING_POD_PORT);
                stream = dataClient.GetStream();
                stream.Write(rotationDataArray, 0, rotationDataArray.Length);
                Debug.Log(rotationDataString);

                dataClient = new TcpClient(TARGETING_POD_IP, TARGETING_POD_PORT);
                stream = dataClient.GetStream();
                stream.Write(endTransmissionFlag, 0, endTransmissionFlag.Length);


                stream.Close();
                dataClient.Close();
                isTransmitting = false;

            }catch{
                isTransmitting = false;
            }
            
            byteArray = null;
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