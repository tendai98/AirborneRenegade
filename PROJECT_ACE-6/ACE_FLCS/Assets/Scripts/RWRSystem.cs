using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Text;

public class RWRSystem : MonoBehaviour
{
    public List<Renderer> markerList;
    public Texture a3FireIndicator;
    public Texture sa10Indicator;
    public Texture m29Indicator;
    public Texture f4Indicator;
    
    private Thread rWRTargetDataThread;
    private UdpClient rwrClient;
    private int RWR_PORT = 8888;
    private IPEndPoint rwrEndPoint;
    private byte [] receivedRwrData;
    private string receivedRwrInformation;
    private string [] receivedRwrDataParameters;
    private string threatType;
    private int bearing = 0;
    private bool isReadyToRender = false;
    private int markerIndex = 0;

    void Start()
    {
        rWRTargetDataThread = new Thread(rWRTargetDataThreadMethod);
        rWRTargetDataThread.Start();
        rwrClient = new UdpClient(RWR_PORT);
        rwrEndPoint = new IPEndPoint(IPAddress.Any, RWR_PORT);
        resetDisplay();
    }

    // Update is called once per frame
    void Update()
    {   
        if(isReadyToRender){
            
            resetDisplay();
            

            switch(threatType){

                case "SAM":
                    markerIndex = getMarkerIndex();
                    markerList[markerIndex].material.mainTexture = sa10Indicator;
                    markerList[markerIndex].enabled = true;
                    break;

                case "F4":    
                    markerIndex = getMarkerIndex();
                    markerList[markerIndex].material.mainTexture = f4Indicator;
                    markerList[markerIndex].enabled = true;
                    break;

                case "A3":    
                    markerIndex = getMarkerIndex();
                    markerList[markerIndex].material.mainTexture = a3FireIndicator;
                    markerList[markerIndex].enabled = true;
                    break;


                case "M29":    
                    markerIndex = getMarkerIndex();
                    markerList[markerIndex].material.mainTexture = m29Indicator;
                    markerList[markerIndex].enabled = true;
                    break;

                default:
                    break;
            }

            isReadyToRender = false;
        }
    }

    private int getMarkerIndex(){

            // Quadrant 1 Mark Logic
            if(bearing >= 160f && bearing < 180f){
                    return Random.Range(0, 3);          // M0 - M2 // M: Marker
            }else if(bearing > 120f && bearing < 150f){
                    return Random.Range(3, 5);          // M3 - M4
            }else if(bearing > 100f && bearing < 120f){
                    return Random.Range(5, 8);          // M5 - M7
            }else if(bearing > 80f && bearing < 100f){
                    return Random.Range(8, 11);         // M8 - M10
            }else if(bearing > 70f && bearing <= 90f){
                    return Random.Range(11, 13);        // M11 - M13
            }
            
            // Quadrant 2 Mark Logic
            else if(bearing > 40f && bearing <= 60f){
                    return Random.Range(13, 15);        // M13 - M15
            }else if(bearing > 30f && bearing <= 50f){
                    return Random.Range(15, 18);        // M15 - M18
            }else if(bearing > 15f && bearing <= 30f){
                    return Random.Range(18, 20);        // M18 - M20
            }else if(bearing > 0f && bearing <= 10f){
                    return Random.Range(20, 23);        // M20 - M23
            }

            // Quadrant 3 Mark Logic
            else if(bearing > 340f && bearing <= 360f){
                    return Random.Range(23, 25);        // M13 - M15
            }else if(bearing > 330f && bearing <= 350f){
                    return Random.Range(25, 28);        // M15 - M18
            }else if(bearing > 300f && bearing <= 330f){
                    return Random.Range(28, 30);        // M18 - M20
            }else if(bearing > 250f && bearing <= 310f){
                    return Random.Range(30, 33);        // M20 - M23
            }else if(bearing > 270f && bearing <= 275f){
                    return Random.Range(30, 33);        // M20 - M23
            }

            // Quadrant 4 Mark Logic
            else if(bearing > 240f && bearing <= 260f){
                    return Random.Range(33, 35);        // M13 - M15
            }else if(bearing > 220f && bearing <= 240f){
                    return Random.Range(35, 38);        // M15 - M18
            }else if(bearing > 190f && bearing <= 220f){
                    return Random.Range(38, 40);        // M18 - M20
            }

            else{
                    return 0;
            }
    }


    void resetDisplay(){
        foreach(Renderer marker in markerList){
            marker.enabled = false;
        }   
    }

    private void rWRTargetDataThreadMethod(){
        while(true){
            try{
            
                if(!isReadyToRender){
                    receivedRwrData = rwrClient.Receive(ref  rwrEndPoint);
                    receivedRwrInformation = Encoding.ASCII.GetString(receivedRwrData, 0, receivedRwrData.Length);
                    receivedRwrDataParameters = receivedRwrInformation.Split(',');
                    threatType = receivedRwrDataParameters[1];
                    bearing = (int) float.Parse(receivedRwrDataParameters[2]); 
                    isReadyToRender = true;
                }
                
            }catch{}
            Thread.Sleep(100);
        }
    }
}
