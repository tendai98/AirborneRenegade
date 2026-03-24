using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading;
using System.Net;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class SMSCore : MonoBehaviour
{
    public List<GameObject> AGMS_STORES_INDICATORS;
    public List<GameObject> AAMS_STORES_INDICATORS;
    public List<GameObject> HARM_STORES_INDICATORS;

    public Text AGMCounter;
    public Text AAMCounter;
    public Text HARMCounter;
    public Text CurrentModeText;
    public Text MachineGunRoundCountText;

    private Thread smsDataTransportThread;
    private UdpClient smsDataTransportSocket;
    private IPEndPoint smsDataTransportEndpoint;
    private byte [] smsRawData;
    private string smsInformation;
    private string [] smsInformationElements;
    private bool isProcessing = false;
    const int SMS_INFO_PORT = 4444;
    public bool isMasterArmEnabled = false;

    void Start()
    {

        // Enable Master Arm to acitvate Stores Management Portal
        
        disableAGMSIndicators();
        disableAAMSIndicators();
        disableHARMSIndicators();
        
        smsDataTransportSocket = new UdpClient(SMS_INFO_PORT);
        smsDataTransportEndpoint = new IPEndPoint(IPAddress.Any, SMS_INFO_PORT);
        smsDataTransportThread = new Thread(smsDataTransportThreadMethod);
        smsDataTransportThread.Start();


    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.M)){
            if(isMasterArmEnabled){
                isMasterArmEnabled = false;
                Debug.Log("MASTER ARM: OFF");
            }else{
                isMasterArmEnabled = true;
                Debug.Log("MASTER ARM: ON");
            }
        }
        displaySMSInformation();
    }

    private void displaySMSInformation(){
        if(isProcessing && isMasterArmEnabled){
            CurrentModeText.text = "***";
            AGMCounter.text = smsInformationElements[1];
            AAMCounter.text = smsInformationElements[2];
            HARMCounter.text = smsInformationElements[3];
            MachineGunRoundCountText.text = smsInformationElements[4];
            renderSMSInformation();
            isProcessing = false;
        }
    }

    private void renderSMSInformation(){
        
        disableAGMSIndicators();
        disableAAMSIndicators();
        disableHARMSIndicators();

        for(int index = 0; index < int.Parse(AGMCounter.text); index++){
            AGMS_STORES_INDICATORS[index].SetActive(true);
        }

        for(int index = 0; index < int.Parse(AAMCounter.text); index++){
            AAMS_STORES_INDICATORS[index].SetActive(true);
        }

        for(int index = 0; index < int.Parse(HARMCounter.text); index++){
            HARM_STORES_INDICATORS[index].SetActive(true);
        }
    }

    private void smsDataTransportThreadMethod(){
        while (true)
        {
            if(!isProcessing && isMasterArmEnabled){
                
                smsRawData = smsDataTransportSocket.Receive(ref smsDataTransportEndpoint);
                smsInformation = Encoding.ASCII.GetString(smsRawData, 0, smsRawData.Length);

                if(smsRawData.Length > 0){
                    smsInformationElements =  smsInformation.Split(',');
                    isProcessing = true;
                }
            }
            Thread.Sleep(250);    
        }
    }

    private void disableAGMSIndicators(){
        foreach (GameObject agm in AGMS_STORES_INDICATORS)
        {
            agm.SetActive(false);
        }
    }

    private void disableAAMSIndicators(){
        foreach (GameObject aam in AAMS_STORES_INDICATORS)
        {
            aam.SetActive(false);
        }
    }

    private void disableHARMSIndicators(){
        foreach (GameObject harm in HARM_STORES_INDICATORS)
        {
            harm.SetActive(false);
        }
    }
}
