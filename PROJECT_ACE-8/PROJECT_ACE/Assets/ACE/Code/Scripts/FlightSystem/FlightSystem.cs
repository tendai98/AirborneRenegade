using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;
using System.Threading;

namespace PROJECT_ACE_SIM{

    public class FlightSystem : MonoBehaviour
    {
        public Transform aircraftTransform;
        public AirplaneCharacteristics airplaneCharacteristics;
        public BaseAirplaneInput baseAirplaneInput;
        public TargetingPodController targetingPodController;

        private string flightInformation, flightStatusInformation;
        private byte [] flightData, flightStatusData;
        private UdpClient flightDataClient;
        private WebClient webClient;
        private Thread flightDataThread;
        private string FLIGHT_COMPUTER_IP = "192.168.1.1";
        private int FLIGHT_COMPUTER_PORT = 7777;
        private string HUD_COMPUTER_IP = "192.168.4.4";
        private int HUD_COMPUTER_PORT = 9000;
        private bool isDataReady = false;

        private float pitchAngle = 0;
        private float rollAngle = 0;
        private float yawAngle = 0;

        void Start()
        {
            webClient = new WebClient();
            flightDataClient = new UdpClient();   
            flightDataThread = new Thread(flightDataThreadMethod);
            flightDataThread.Start();
        }
        
        void Update(){

            if(!isDataReady){

                pitchAngle = aircraftTransform.transform.localRotation.eulerAngles.x;
                rollAngle = aircraftTransform.transform.localRotation.eulerAngles.z;
                yawAngle = aircraftTransform.transform.localRotation.eulerAngles.y;

                flightInformation = string.Format("FLCS:{0}:{1}:{2}:{3}:{4}:{5}:{6}:{7}", 
                    (int) aircraftTransform.position.y, (int) airplaneCharacteristics.kph,
                    (int) pitchAngle, (int) rollAngle, (int) yawAngle, baseAirplaneInput.isSidestickSensorSlewing ? 1 : 0,
                    baseAirplaneInput.trimMode, targetingPodController.rotationIncrement
                );

                flightStatusInformation = string.Format("{0},{1},{2},{3},{4}", 
                    (int) aircraftTransform.position.y, (int) airplaneCharacteristics.kph,(int) (pitchAngle),(int) rollAngle, (int) yawAngle);

                isDataReady = true;
            }

        }

        private void flightDataThreadMethod(){
            while(true){
                try{
                    if(isDataReady){
                        flightData = Encoding.ASCII.GetBytes(flightInformation);
                        flightStatusData = Encoding.ASCII.GetBytes(flightStatusInformation);
                        flightDataClient.Send(flightData, flightData.Length, FLIGHT_COMPUTER_IP, FLIGHT_COMPUTER_PORT);
                        flightDataClient.Send(flightStatusData, flightStatusData.Length, HUD_COMPUTER_IP, HUD_COMPUTER_PORT);
                        isDataReady = false;
                    }
                }catch{}
                Thread.Sleep(10);
            }
        }

    }
}