using UnityEngine;
using UnityEngine.UI;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Text;

public class FlightSystem : MonoBehaviour
{

    public Texture blankTexture;
    public Texture manualTrimIndicator;
    public Texture autoTrimIndicator;
    public Texture flightControlIndicator;
    public Texture sensorControlIndicator;
    
    public Renderer controlMode;
    public Renderer trimMode;

    public Transform gyroIndicatorTransform;
    public Transform horizontalLineTransform;

    public Text sensorHeadingAngleText, headingAngleText, rollAngleText, pitchAngleText;
    public Text speedText, altitudeText, sensorSlewRate;

    private int FLIGHT_DATA_PORT = 7777;
    private UdpClient flightDataServer;
    private IPEndPoint flightDataServerEndpoint;
    private Thread flightDataThread;
    private byte [] flightData;
    private string flightInformation;
    private string [] flightParameters;
    private bool isNewDataAvailable = false;
    private float horizonLineShift = 0f;
    private Vector3 horizonLineShiftVector = new Vector3(0.0094f, 0, -51f);

    void Start(){
        flightDataServer = new UdpClient(FLIGHT_DATA_PORT);
        flightDataServerEndpoint = new IPEndPoint(IPAddress.Any, FLIGHT_DATA_PORT);
        flightDataThread = new Thread(flightDataThreadMethod);
        flightDataThread.Start();
    }

    // Update is called once per frame
    void Update()
    {
        if(isNewDataAvailable){
            altitudeText.text = string.Format("{0:000}", int.Parse(flightParameters[1]));
            speedText.text = string.Format("{0:000}", int.Parse(flightParameters[2]));
            sensorSlewRate.text = string.Format("{0:0.00}",float.Parse(flightParameters[8]));
            controlMode.material.mainTexture = flightParameters[6].Equals("0") ? flightControlIndicator : sensorControlIndicator;
            trimMode.material.mainTexture = flightParameters[7].Equals("manualTrim") ? manualTrimIndicator : autoTrimIndicator;
            
            pitchAngleText.text = string.Format("{0:000}", int.Parse(flightParameters[3]));
            rollAngleText.text =  string.Format("{0:000}", int.Parse(flightParameters[4])); 
            sensorHeadingAngleText.text = headingAngleText.text = string.Format("{0:000}", int.Parse(flightParameters[5]));

            gyroIndicatorTransform.transform.localRotation = Quaternion.Euler(0, 0, 180 + float.Parse(flightParameters[4]));
            horizonLineShift = mapValues(360f - float.Parse(flightParameters[3]), 0f, 270f, -0.22f, 0.22f);
            horizonLineShiftVector.y = Mathf.Clamp(horizonLineShift, -0.22f, 0.22f);
            horizontalLineTransform.transform.localPosition = horizonLineShiftVector;
           
            isNewDataAvailable = false;
        }   
    }

    private void flightDataThreadMethod(){
        while (true){
            try{
                if(!isNewDataAvailable){
                    flightData = flightDataServer.Receive(ref flightDataServerEndpoint);
                    flightInformation = Encoding.ASCII.GetString(flightData, 0, flightData.Length);  
                    flightParameters = flightInformation.Split(':');
                    isNewDataAvailable = true;
                }
            }catch{
            }
            Thread.Sleep(5);
        }
    }

    public float mapValues(float x, float in_min, float in_max, float out_min, float out_max){
        return (x - in_min) * (out_max - out_min) / (in_max - in_min) * out_min;
    }
}
