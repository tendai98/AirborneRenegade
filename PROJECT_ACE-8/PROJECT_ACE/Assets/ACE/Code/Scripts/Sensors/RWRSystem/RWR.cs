using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Text;

namespace PROJECT_ACE_SIM{

    public class RWR: MonoBehaviour
    {

        public AudioSource warningToneAudio;
        public AudioClip contactTone;
        public AudioClip specialContactTone;
        public AudioClip radarLockTone;
        public AudioClip missileLockTone;

        public Transform airplaneTransform;
        public Collider trackObjectCollider;
        private UdpClient udpClient;
        private Thread dataBroadCastThread;
        private const string FLIGHT_COMPUTER_IP = "192.168.1.1";
        //private const string FLIGHT_COMPUTER_IP = "127.0.0.1";
        private const int FLIGHT_COMPUTER_PORT = 8888;
        private byte [] rwrData;
        private string rwrDetectionInfo;
        private bool isNewDataAvailable = false;
        private bool isEmergencyWarningTonesEnabled = false;
        private float angle = 0f;
        private const float TWOPI = (22f/7f) * 2f;
        private const float RAD2DEG = 57.29578f;
        private float timeoutStart = 0.1f;
        private float intervalTimer = 1f;
        
        void Start(){
            udpClient = new UdpClient();
            dataBroadCastThread = new Thread(dataBroadCastThreadMethod);
            dataBroadCastThread.Start();
            InvokeRepeating("ScanRWR", timeoutStart, intervalTimer);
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

        private void ScanRWR(){
            if(trackObjectCollider != null){
                string [] parameters = trackObjectCollider.tag.Split(':');
                if(parameters.Length == 2){
                    switch(parameters[1]){
                        case "RADAR-LOCK":
                        warningToneAudio.clip = radarLockTone;
                        if(!isEmergencyWarningTonesEnabled){
                            warningToneAudio.Play();
                            isEmergencyWarningTonesEnabled = true;
                            warningToneAudio.loop = true;
                        }if(!warningToneAudio.isPlaying){
                            warningToneAudio.Play();
                        }
                        break;

                        case "FIRE-CONTROL":
                        warningToneAudio.clip = missileLockTone;
                        if(!isEmergencyWarningTonesEnabled){
                            warningToneAudio.Play();
                            isEmergencyWarningTonesEnabled = true;
                            warningToneAudio.loop = true;
                        }if(!warningToneAudio.isPlaying){
                            warningToneAudio.Play();
                        }
                        break;
                        
                    }
                }
            }
        }

        private void OnTriggerEnter(Collider collider) {
            try{            
                string [] parameters = collider.tag.Split(':');

                if(parameters.Length == 2){
                    switch(parameters[1]){
                        case "SEARCH-MODE":
                            trackObjectCollider = collider;
                            if(Random.Range(0, 2) == 1){
                                warningToneAudio.clip = contactTone;
                            }else{
                                warningToneAudio.clip = specialContactTone;
                            }
                            if(!isEmergencyWarningTonesEnabled){
                                warningToneAudio.Play();
                            }
                        break;
                    }

                    angle = Bearing(transform.position.x, transform.position.z, collider.transform.position.x, collider.transform.position.z);
                    rwrDetectionInfo = string.Format("RWR,{0},{1}",collider.tag, angle);
                    isNewDataAvailable = true;
                }
            }catch{}

        }

        private void OnTriggerStay(Collider collider) {

            try{            
                string [] parameters = collider.tag.Split(':');
             
                if(parameters.Length == 2){
                    switch(parameters[1]){

                        case "RADAR-LOCK":
                        case "FIRE-CONTROL":
                            angle = Bearing(transform.position.x, transform.position.z, collider.transform.position.x, collider.transform.position.z);
                            rwrDetectionInfo = string.Format("RWR,{0},{1}",collider.tag, angle);
                            isNewDataAvailable = true;
                        break;
                    }
            }
            }catch{}

        }

        private void OnTriggerExit(Collider collider){
            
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