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
        const string TARGETING_POD_IP = "192.168.1.17";
        const int TARGETING_POD_PORT = 1111;
        const int IMG_WIDTH = 400;
        const int IMG_HEIGHT = 400;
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
        public HOTAS hotasInterface;

        #endregion

        #region Default Methods

        void Update()
        {
            try{
                returnState = isEnabled && !isTransmitting ? eosSensorCapture()  : false;
                returnState = hotasInterface.sideStickControlParameters[5].Equals("1") ? enableEOSSensorCamera() : false;
            }catch{}   
        }
        #endregion


        #region Custom Methods

        private bool eosSensorCapture(){

            try{
                isTransmitting = true;
                screenTexture = new RenderTexture(IMG_WIDTH, IMG_HEIGHT, 16);
                eosSensorCamera.targetTexture = screenTexture;
                RenderTexture.active = screenTexture;
                
                eosSensorCamera.Render();
                
                renderedTexture = new Texture2D(IMG_WIDTH, IMG_HEIGHT);
                renderedTexture.ReadPixels(new Rect(0, 0, IMG_WIDTH, IMG_HEIGHT), 0, 0);
                RenderTexture.active = null;
                byteArray = renderedTexture.EncodeToPNG();
                sendImageDataToTargetingPodComputer();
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