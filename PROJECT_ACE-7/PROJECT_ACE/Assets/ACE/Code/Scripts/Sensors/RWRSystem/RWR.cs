using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Text;

namespace PROJECT_ACE_SIM{

    public class RWR: MonoBehaviour
    {

        public AudioSource contactDetectionAlert;
        public AudioSource specialContactAlert;
        public Transform airplaneTransform;
        private UdpClient udpClient;
        private Thread dataBroadCastThread;
        private const string FLIGHT_COMPUTER_IP = "192.168.1.1";
        //private const string FLIGHT_COMPUTER_IP = "127.0.0.1";
        private const int FLIGHT_COMPUTER_PORT = 8888;
        private byte [] rwrData;
        private string rwrDetectionInfo;
        private bool isNewDataAvailable = false;
        private float angle = 0f;
        private const float TWOPI = (22f/7f) * 2f;
        private const float RAD2DEG = 57.29578f;
        
        void Start(){
            udpClient = new UdpClient();
            dataBroadCastThread = new Thread(dataBroadCastThreadMethod);
            dataBroadCastThread.Start();
        }

        public float Bearing(float aX, float aY, float cX, float cY) {
            angle = Mathf.Atan2(cX - aX, aY - cY);
            if (angle < 0.0){
                angle += TWOPI;
            }
            return RAD2DEG * angle;
        }

        public static float AngleSigned(Vector3 v1, Vector3 v2, Vector3 n)
        {
            return Mathf.Atan2(Vector3.Dot(n, Vector3.Cross(v1, v2)),Vector3.Dot(v1, v2)) * Mathf.Rad2Deg;
        }

        private void OnTriggerEnter(Collider collider) {
            
            if(collider.tag.Contains("SAM")){                
                angle = Bearing(transform.position.x, transform.position.z, collider.transform.position.x, collider.transform.position.z);
                rwrDetectionInfo = string.Format("RWR,{0},{1}",collider.tag, angle);
                isNewDataAvailable = true;
                contactDetectionAlert.Play();

            }else if(!collider.tag.Contains("ground") && !collider.tag.Contains("Untagged")){
                angle = Bearing(transform.position.x, transform.position.z, collider.transform.position.x, collider.transform.position.z);
                rwrDetectionInfo = string.Format("RWR,{0},{1}",collider.tag, angle);
                
                if(Random.Range(0, 2) == 1){
                    specialContactAlert.Play();
                }else{
                    contactDetectionAlert.Play();
                }
                isNewDataAvailable = true;
            
            }

        }

        private void dataBroadCastThreadMethod(){
            while  (true){
                try{
                    if(isNewDataAvailable){
                        rwrData = Encoding.ASCII.GetBytes(rwrDetectionInfo);
                        rwrData = Encoding.ASCII.GetBytes(rwrDetectionInfo);
                        udpClient.Send(rwrData, rwrData.Length, FLIGHT_COMPUTER_IP, FLIGHT_COMPUTER_PORT);
                        isNewDataAvailable = false;
                    }
                }catch{}
                Thread.Sleep(1000);
            }
        }
    }

}