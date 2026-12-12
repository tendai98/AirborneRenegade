using UnityEngine;
using UnityEngine.UI;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Text;

public class FlightSystem : MonoBehaviour
{

    public RWRSystem rwrInstance;
    public Text cmdsCounterText;
    public Texture blankTexture;

    public Transform radarHorizonIndicator;
    public Transform attitudeHorizonIndicator;
    public Transform navigationCompassRose;
    public Transform gyroIndicatorTransform;

    public Text sensorHeadingAngleText, headingAngleText, rollAngleText, pitchAngleText;
    public Text speedText, altitudeText, sensorSlewRate, sensorSOI, aircraftModeStatus;

    private int FLIGHT_DATA_PORT = 7777;
    private UdpClient flightDataServer;
    private IPEndPoint flightDataServerEndpoint;
    private Thread flightDataThread;
    private byte [] flightData;
    private string flightInformation;
    public string [] flightParameters;
    private bool isNewDataAvailable = false;

    private Vector3 artificialHorizonShiftVector = new Vector3(0.0094f, 0f, -51f);
    private Vector3 radarHorizonShiftVector = new Vector3(-0.005f, 0f, -10.7f);

    private const float ARTIFICIAL_HORIZON_SHIFT = 0.22f;
    private const float RADAR_HORIZON_SHIFT = 0.1f;

    void Start(){
        flightDataServer = new UdpClient(FLIGHT_DATA_PORT);
        flightDataServerEndpoint = new IPEndPoint(IPAddress.Any, FLIGHT_DATA_PORT);
        flightDataThread = new Thread(flightDataThreadMethod);
        flightDataThread.Start();
    }

    void Update()
    {
        if(isNewDataAvailable){
            altitudeText.text = string.Format("{0:000}", int.Parse(flightParameters[1]));
            speedText.text = string.Format("{0:000}", int.Parse(flightParameters[2]));
            sensorSlewRate.text = string.Format("{0:0.00}",float.Parse(flightParameters[8]));
            
            pitchAngleText.text = string.Format("{0:000}", int.Parse(flightParameters[3]));
            rollAngleText.text =  string.Format("{0:000}", int.Parse(flightParameters[4])); 
            sensorHeadingAngleText.text = headingAngleText.text = string.Format("{0:000}", int.Parse(flightParameters[5]));
            aircraftModeStatus.text = flightParameters[13];
            sensorSOI.text = string.Format("SOI:",flightParameters[14]);

            navigationCompassRose.transform.localRotation = Quaternion.Euler(0f, 0f, float.Parse(flightParameters[5]));
            radarHorizonIndicator.transform.localRotation = Quaternion.Euler(0f, 0f, float.Parse(flightParameters[4]));
            gyroIndicatorTransform.transform.localRotation = Quaternion.Euler(0, 0, 180f + float.Parse(flightParameters[4]));
            
            float pitchAngle = float.Parse(flightParameters[3]);

            // Artificial Horizon Indicator Mapping
            if(pitchAngle > 270f){
                artificialHorizonShiftVector.y = 5f * Mathf.Lerp(0f, ARTIFICIAL_HORIZON_SHIFT, (360f - pitchAngle) / 360f);
                artificialHorizonShiftVector.y  = Mathf.Clamp(artificialHorizonShiftVector.y, 0f, ARTIFICIAL_HORIZON_SHIFT);
            }else if(pitchAngle > 0f){
                artificialHorizonShiftVector.y = Mathf.Lerp(0f, ARTIFICIAL_HORIZON_SHIFT, pitchAngle / 360f) * -10f;
                artificialHorizonShiftVector.y  = Mathf.Clamp( artificialHorizonShiftVector.y, -ARTIFICIAL_HORIZON_SHIFT, 0f);
            }
            // Artificial Horizon Indicator Mapping

            attitudeHorizonIndicator.transform.localPosition = artificialHorizonShiftVector;
            radarHorizonShiftVector.y = artificialHorizonShiftVector.y / -2f;
            radarHorizonIndicator.transform.localPosition = radarHorizonShiftVector;

            RenderRadarStateInformation();
            RenderCMDSCounter();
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

    private  void RenderRadarStateInformation(){
        rwrInstance.RenderRadarLockStatus(flightParameters[9]);
        rwrInstance.RenderRadarScanMode(flightParameters[10]);
        rwrInstance.RenderRadarPivotPosition(flightParameters[11]);
    }

    private void RenderCMDSCounter(){
        cmdsCounterText.text = flightParameters[12];
    }
}
