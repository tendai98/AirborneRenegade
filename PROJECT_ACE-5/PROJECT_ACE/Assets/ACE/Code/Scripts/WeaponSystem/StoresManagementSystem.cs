using System.Collections;
using System.Threading;
using System.Net.Sockets;
using System.Text;
using System.Collections.Generic;
using UnityEngine;

public class StoresManagementSystem : MonoBehaviour
{

    public List<AGMissile> AGMS_STORES;
    public List<AAMissile> AAMS_STORES;
    public List<HARMissile> HARM_STORES;
    const string FLIGHT_COMPUTER_IP = "192.168.1.1";
    const int FLIGHT_COMPUTER_PORT = 4444;
    private Thread smsInformationUpdateThread;
    private UdpClient dataClient;
    private byte [] smsStatusData;
    private bool isTransmitting = false;
    private string data;
    public bool isMasterArmEnabled = false;

    public int machineGunRounds = 200000;

    void Start()
    {
        dataClient = new UdpClient();
    }

    void Update()
    {
        // Enable Master Arm to acitvate stores management system
        if(isMasterArmEnabled){
            if(!isTransmitting){
                smsInformationUpdateThread = new Thread(smsInformationUpdateThreadMethod);
                smsInformationUpdateThread.Start();
            }
        }

        if(Input.GetKeyDown(KeyCode.Q)){
            if(isMasterArmEnabled){
                isMasterArmEnabled = false;
                Debug.Log("MASTER ARM: OFF");
            }else{
                isMasterArmEnabled = true;
                Debug.Log("MASTER ARM: ON");
            }
        }

    }

    private void smsInformationUpdateThreadMethod(){
       try{
            isTransmitting = true;
            data = string.Format("SMS,{0},{1},{2},{3}", AGMS_STORES.Count, AAMS_STORES.Count, HARM_STORES.Count, machineGunRounds);
            smsStatusData = Encoding.ASCII.GetBytes(data);
            dataClient.Send(smsStatusData, smsStatusData.Length, FLIGHT_COMPUTER_IP, FLIGHT_COMPUTER_PORT);
            Thread.Sleep(200);
            isTransmitting = false;
        }catch{
            Debug.Log("ERROR");
        }
    }
}
