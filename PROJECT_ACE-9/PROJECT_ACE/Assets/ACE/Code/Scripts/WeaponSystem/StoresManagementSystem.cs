using System.Collections;
using System.Threading;
using System.Net.Sockets;
using System.Text;
using System.Collections.Generic;
using UnityEngine;


namespace PROJECT_ACE_SIM{

    public class StoresManagementSystem : MonoBehaviour
    {

        public List<AGMissile> AGMS_STORES;
        public List<AGMissile> BOMB_STORES;
        public List<AAMissile> AAMS_STORES;
        public List<HARMissile> HARM_STORES;
        public int AGMS_STORE_COUNT = 0;
        public int AAMS_STORE_COUNT = 0;
        public int HARM_STORE_COUNT = 0;

        private const string FLIGHT_COMPUTER_IP = "192.168.1.1";
        const int FLIGHT_COMPUTER_PORT = 4444;
        private Thread smsInformationUpdateThread;
        private UdpClient dataClient;
        private byte [] smsStatusData;
        private string data;
        public bool isMasterArmEnabled = false; // Set to false for HOTAS Control
        private int masterArmMode = 0;
        public int machineGunRounds = 1000;
        public HOTAS hotasInterface;

        void Start()
        {
            dataClient = new UdpClient();
            smsInformationUpdateThread = new Thread(smsInformationUpdateThreadMethod);
            smsInformationUpdateThread.Start();
        }

        void Update()
        {

            AGMS_STORE_COUNT = AGMS_STORES.Count;
            AAMS_STORE_COUNT = AAMS_STORES.Count;
            HARM_STORE_COUNT = HARM_STORES.Count;
            // Enable Master Arm to acitvate stores management system
            try{
                if(hotasInterface.hotasStateInformationParameters[12].Equals("1")){            
                    isMasterArmEnabled = true;
                }else{            
                    isMasterArmEnabled = false;
                }
            }catch{}

        }

        private void smsInformationUpdateThreadMethod(){
            while(true){
                try{
                    if(isMasterArmEnabled){
                        data = string.Format("SMS,{0},{1},{2},{3},{4}", AGMS_STORES.Count, AAMS_STORES.Count, HARM_STORES.Count, machineGunRounds, masterArmMode);
                        smsStatusData = Encoding.ASCII.GetBytes(data);
                        dataClient.Send(smsStatusData, smsStatusData.Length, FLIGHT_COMPUTER_IP, FLIGHT_COMPUTER_PORT);
                    }
                }catch{}
                Thread.Sleep(100);
            }
        }
    }
}