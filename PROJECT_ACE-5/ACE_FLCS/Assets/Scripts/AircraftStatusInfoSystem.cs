using UnityEngine;
using UnityEngine.UI;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Text;

public class AircraftStatusInfoSystem : MonoBehaviour
{

    public Text fuelCounter;
    public Text enginePowerCounter;
    public Text epuPowerCounter;
    public Text leftHorizontalTailFinValue;
    public Text rightHorizontalTailFinValue;
    public Text leftTrailingEdgeFlapValue;
    public Text rightTrailingEdgeFlapValue;
    public Text rudderValue;

    private UdpClient statusInformationServer;
    private IPEndPoint statusInformationEndpoint;
    private Thread statusInformationReceptionThread;
    private int FLIGHT_COMPUTER_PORT = 5555;
    private byte[] receivedStatusData;
    private string receivedStatusInformation;
    private string [] receivedStatusInformationElements;
    private bool isProcessing = false;

    private float currentFuelCapacity = 0f;
    private float maxFuelCapacity = 0f;
    private float currentEPUPower = 0f;
    private float maxEPUPower = 0f;
    private float currentRPM = 0f;
    private float maxRPM = 0f;
    private float rudderDeflaction = 0f;
    private float elevatorsDeflaction = 0f;
    private float leftTrailingEdgeFlap = 0f;
    private float rightTrailingEdgeFlap = 0f;

    private int currentFuelPercentage = 0;
    private int currentEPUPowerPercentage = 0;
    private int currentEngineRPMPercentage = 0;

    void Start()
    {
        statusInformationServer = new UdpClient(FLIGHT_COMPUTER_PORT);
        statusInformationEndpoint = new IPEndPoint(IPAddress.Any, FLIGHT_COMPUTER_PORT);
        statusInformationReceptionThread = new Thread(statusInformationReceptionThreadMethod);
        statusInformationReceptionThread.Start();
    }

    void Update()
    {
        if(isProcessing){
            renderStatusInformation();
            isProcessing = false;
        }
    }

    private void statusInformationReceptionThreadMethod(){
        while(true){

            //try{
                if(!isProcessing){
                    receivedStatusData =  statusInformationServer.Receive(ref statusInformationEndpoint);
                    receivedStatusInformation = Encoding.ASCII.GetString(receivedStatusData, 0, receivedStatusData.Length);
        
                    if(receivedStatusData.Length > 0){
                    
                        receivedStatusInformationElements = receivedStatusInformation.Split(',');
                        currentFuelCapacity = float.Parse(receivedStatusInformationElements[1]);
                        maxFuelCapacity = float.Parse(receivedStatusInformationElements[2]);
                        currentEPUPower = float.Parse(receivedStatusInformationElements[3]);
                        maxEPUPower = float.Parse(receivedStatusInformationElements[4]);
                        currentRPM = float.Parse(receivedStatusInformationElements[5]);
                        maxRPM = float.Parse(receivedStatusInformationElements[6]);
                        rudderDeflaction = float.Parse(receivedStatusInformationElements[7]);
                        elevatorsDeflaction = float.Parse(receivedStatusInformationElements[8]);
                        leftTrailingEdgeFlap = float.Parse(receivedStatusInformationElements[9]);
                        //rightTrailingEdgeFlap = float.Parse(receivedStatusInformationElements[10]);
                        isProcessing = true;
                    }
                }
           // }catch{
           //     Debug.Log("ERROR");
           // }
            Thread.Sleep(500);
        }
    }

    private void renderStatusInformation(){
        currentFuelPercentage = (int) ((currentFuelCapacity * 100f) / maxFuelCapacity);
        currentEPUPowerPercentage = (int) ((currentEPUPower * 100f) / maxEPUPower);
        currentEngineRPMPercentage = (int) ((currentRPM * 100f) / maxRPM);


        fuelCounter.text = string.Format("{0:000}", currentFuelPercentage);
        epuPowerCounter.text = string.Format("{0:000}", currentEPUPowerPercentage);
        enginePowerCounter.text = string.Format("{0:000}", currentEngineRPMPercentage);   

        rudderValue.text = string.Format("{0:0.0}", rudderDeflaction);
        leftHorizontalTailFinValue.text = rightHorizontalTailFinValue.text = string.Format("{0:0.0}", elevatorsDeflaction);
        leftTrailingEdgeFlapValue.text = string.Format("{0:0.0}", leftTrailingEdgeFlap);
        rightTrailingEdgeFlapValue.text = string.Format("{0:0.0}", rightTrailingEdgeFlap);
    }
}
