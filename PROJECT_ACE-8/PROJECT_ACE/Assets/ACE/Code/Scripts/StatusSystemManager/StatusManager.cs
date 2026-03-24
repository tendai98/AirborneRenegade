using System.Net.Sockets;
using System.Threading;
using System.Text;
using UnityEngine;

namespace PROJECT_ACE_SIM{

    public class StatusManager : MonoBehaviour
    {
        public Engine engine;
        public ControlSurfaces rudder;
        public ControlSurfaces elevators;
        public ControlSurfaces leftTrailingEdgeFlap;
        public ControlSurfaces rightTrailingEdgeFlap;
        
        private UdpClient statusInfoClient;    
        private Thread statusInformationTransmissionThread;
        private const string FLIGHT_COMPUTER_IP = "192.168.1.1";
        private const int FLIGHT_COMPUTER_PORT = 5555;
        private string statusInformationString;
        private byte [] statusData;

        void Start()
        {
            statusInfoClient = new UdpClient();
            statusInformationTransmissionThread = new Thread(statusInformationTransmissionThreadMethod);
            statusInformationTransmissionThread.Start();
        }

        // Update is called once per frame
        void Update()
        {
            statusInformationString = string.Format(
                "ASTS,{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}", 
                engine.currentFuelCapacity,engine.MAX_FUEL_CAPACITY, engine.epuPower,engine.MAX_EPU_POWER, 
                engine.currentRPM, engine.maxRPM, rudder.rudderYawValue,
                elevators.wantedAngle, leftTrailingEdgeFlap.wantedAngle, rightTrailingEdgeFlap.wantedAngle,
                engine.epuRunningState
            );

            statusData = Encoding.ASCII.GetBytes(statusInformationString);
        
        }

        private void statusInformationTransmissionThreadMethod(){
            while (true)
            {
                try{
                    statusInfoClient.Send(statusData, statusData.Length, FLIGHT_COMPUTER_IP, FLIGHT_COMPUTER_PORT);
                }catch{}
                Thread.Sleep(500);
            }
        }
    }
}