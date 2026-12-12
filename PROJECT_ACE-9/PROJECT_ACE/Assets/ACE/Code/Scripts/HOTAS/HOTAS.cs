using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Text;
using UnityEngine;

namespace PROJECT_ACE_SIM{

    public class HOTAS : MonoBehaviour
    {
        private Thread hotasDataHandleThread;
        private Thread sideStickControlThread;
    
        private const string HOTAS_THROTTLE_MODULE = "http://192.168.4.1/inputs";
        private const string SIDESICK_IP_ADDRESS = "192.168.1.1";
        private const int SIDESTICK_PORT = 1400;
        private IPEndPoint sideStickReceptionEndpoint;
        private WebClient client;
        private UdpClient sideStickDataClient;
        public string hotasControlMessage;
        public string [] hotasStateInformationParameters;
        private byte[] sideStickData;
        public string sideStickControlInformation;
        public string [] sideStickControlParameters;

        // Start is called before the first frame update
        void Start()
        {
            client = new WebClient();
            sideStickDataClient = new UdpClient();
            
            sideStickReceptionEndpoint = new IPEndPoint(IPAddress.Any, 0);
            hotasDataHandleThread = new Thread(hotasDataHandleThreadMethod);
            hotasDataHandleThread.Start();
            
            sideStickControlThread = new Thread(sideStickControlThreadMethod);
            sideStickControlThread.Start();
        }


        private void sideStickControlThreadMethod(){
            while(true){
                try{   
                    byte [] triggerPacket = new byte[] {0x11,0x22,0x33,0x44};
                    sideStickDataClient.Send(triggerPacket, triggerPacket.Length, SIDESICK_IP_ADDRESS, SIDESTICK_PORT);
                    sideStickData = sideStickDataClient.Receive(ref sideStickReceptionEndpoint);
                    sideStickControlInformation = Encoding.ASCII.GetString(sideStickData);      
                    sideStickControlParameters = sideStickControlInformation.Split(':');  
                }catch{
                }

                Thread.Sleep(100);
            }
        }

        private void hotasDataHandleThreadMethod(){
            while(true){
                try{
                    hotasControlMessage = client.DownloadString(HOTAS_THROTTLE_MODULE);
                    hotasStateInformationParameters = hotasControlMessage.Split(':');
                }catch{}
                Thread.Sleep(100);
            }
        }

        public float mapValues(float x, float in_min, float in_max, float out_min, float out_max){
            return (x - in_min) * (out_max - out_min) / (in_max - in_min) + out_min;
        }

        public float mapValues2(float x, float in_min, float in_max, float out_min, float out_max){
            return (x - in_min) * (out_max - out_min) / (in_max - in_min) * out_min;
        }
    }

}