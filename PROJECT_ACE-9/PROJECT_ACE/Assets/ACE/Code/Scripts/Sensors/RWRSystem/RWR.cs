using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace PROJECT_ACE_SIM{

    public class RWR: MonoBehaviour
    {

        public AudioSource warningToneAudio;
        public AudioSource lockWarningAudio;
        public AudioClip contactTone;
        public AudioClip specialContactTone;
        public AudioClip radarLockTone;
        public AudioClip missileLockTone;
        public string threatDetectionMode = "";

        public Transform airplaneTransform;
        public Collider trackObjectCollider;
        private UdpClient udpClient;
        //private const string FLIGHT_COMPUTER_IP = "192.168.1.1";
        private const string FLIGHT_COMPUTER_IP = "127.0.0.1";
        private const int FLIGHT_COMPUTER_PORT = 8888;
        private byte [] rwrData;
        private string rwrDetectionInfo;
        private bool isEmergencyWarningTonesEnabled = false;
        private float timeoutStart = 0.1f;
        private float intervalTimer = 1f;
        
        void Start(){
            udpClient = new UdpClient();
            InvokeRepeating("DataBroadCastThreadMethod", timeoutStart, intervalTimer);
            InvokeRepeating("ScanRWR", timeoutStart, intervalTimer);
        }

        private void ScanRWR(){
            if(trackObjectCollider != null){
                string [] parameters = trackObjectCollider.tag.Split(':');
                if(parameters.Length == 2){
                    switch(parameters[1]){
                        case "RADAR-LOCK":
                        threatDetectionMode = "RADAR LOCK";
                        lockWarningAudio.clip = radarLockTone;
                        if(!isEmergencyWarningTonesEnabled){
                            lockWarningAudio.Play();
                            isEmergencyWarningTonesEnabled = true;
                            lockWarningAudio.loop = true;
                        }if(!lockWarningAudio.isPlaying){
                            lockWarningAudio.Play();
                        }
                        break;

                        case "FIRE-CONTROL":
                        threatDetectionMode = "MISSILE LOCK";
                        lockWarningAudio.clip = missileLockTone;
                        if(!isEmergencyWarningTonesEnabled){
                            lockWarningAudio.Play();
                            isEmergencyWarningTonesEnabled = true;
                            lockWarningAudio.loop = true;
                        }if(!warningToneAudio.isPlaying){
                            lockWarningAudio.Play();
                        }
                        break;
                        
                    }
                }
            }
        }

        private void OnTriggerEnter(Collider collider) {
            try{            
                string [] parameters = collider.tag.Split(':');
                string [] trackIds = collider.tag.Split('-');
                

                if(parameters.Length == 2){
                    switch(parameters[1]){
                        case "SEARCH-MODE":
                            trackObjectCollider = collider;
                            if(Random.Range(0, 20) > 12){
                                warningToneAudio.clip = contactTone;
                            }else{
                                warningToneAudio.clip = specialContactTone;
                            }
                            if(!isEmergencyWarningTonesEnabled){
                                warningToneAudio.Play();
                            }
                            break;
                    }

                    if(trackIds.Length > 1){
                        switch(trackIds[0]){
                            case "S300":
                            case "SU33":
                            case "M29":
                            case "T3A":
                                if(Random.Range(0, 2) == 1){
                                    warningToneAudio.clip = contactTone;
                                    warningToneAudio.Play();
                                }else{
                                    warningToneAudio.clip = specialContactTone;
                                    warningToneAudio.Play();
                                }
                                break;
                        }
                    }

                    rwrDetectionInfo = string.Format(
                        "RWR,{0},{1},{2},{3},{4}",
                        collider.tag, transform.position.x, transform.position.z,
                        collider.transform.position.x, collider.transform.position.z    
                    );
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
                            rwrDetectionInfo = string.Format(
                                "RWR,{0},{1},{2},{3},{4}",
                                collider.tag, transform.position.x, transform.position.z,
                                collider.transform.position.x, collider.transform.position.z    
                            );
                        break;
                    }
            }
            }catch{}

        }

        private void OnTriggerExit(Collider collider){
            try{            
                string [] parameters = collider.tag.Split(':');
             
                if(parameters.Length == 2){
                    switch(parameters[1]){

                        case "RADAR-LOCK":
                        case "FIRE-CONTROL":
                            threatDetectionMode = "";
                            lockWarningAudio.loop = false;
                            isEmergencyWarningTonesEnabled = false;
                            lockWarningAudio.Stop();
                        break;
                    }
            }
            }catch{}
        }

        private void DataBroadCastThreadMethod(){
            try{
                    rwrData = Encoding.ASCII.GetBytes(rwrDetectionInfo);
                    udpClient.Send(rwrData, rwrData.Length, FLIGHT_COMPUTER_IP, FLIGHT_COMPUTER_PORT);           
            }catch{}
        }
    }
}
