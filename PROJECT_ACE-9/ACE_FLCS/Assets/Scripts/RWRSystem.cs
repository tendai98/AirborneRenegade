using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Text;
using UnityEngine.UI;

public class RWRSystem : MonoBehaviour
{

    public Texture RadarScanMode1;
    public Texture RadarScanMode2;
    public Texture RadarScanMode3;
    public Texture RadarScanMode4;
    public Texture RadarScanMode5;
    public Texture RadarScanMode6;
    public Renderer RadarScanModeIndicator;

    public Texture RadarPivotPosition1;
    public Texture RadarPivotPosition2;
    public Texture RadarPivotPosition3;
    public Texture RadarPivotPosition4;
    public Texture RadarPivotPosition5;
    public Renderer RadarPivotPositionIndicator;

    public Renderer MissileLaunchIndicator;
    public Renderer RadarLockIndicator;
    public Renderer TargetLockIndicator;
    public Texture MissileLaunchOn, MissileLaunchOff;
    public Texture RadarLockOn, RadarLockOff;
    public Texture TargetLockOn, TargetLockOff;

    public GameObject radarTargetCue;
    public Text RadarScanMode;
    public Text RadarElevation;
    public Text RWRStatus;

    private Thread rWRTargetDataThread;
    private UdpClient rwrClient;
    private int RWR_PORT = 8888;
    private IPEndPoint rwrEndPoint;
    private byte [] receivedRwrData;
    private string receivedRwrInformation;
    private string [] receivedRwrDataParameters;
    private string [] threatTrack;
    private string threatType;
    private bool isReadyToRender = false;

    void RefreshRWRState(){
        RWRStatus.text = "";
    }

    void Start()
    {
        rWRTargetDataThread = new Thread(RWRTrackIDDataHandler);
        rWRTargetDataThread.Start();
        rwrClient = new UdpClient(RWR_PORT);
        rwrEndPoint = new IPEndPoint(IPAddress.Any, RWR_PORT);
        InvokeRepeating("RefreshRWRState", 1f, 5f);
    }

    void Update(){
        try{
                if(receivedRwrInformation != null){
                        if(receivedRwrDataParameters.Length > 0){
                                threatTrack = threatType.Split(':');
                                RWRStatus.text = string.Format(
                                        "{0} : {1} : {2} : {3}",
                                        threatTrack[0], threatTrack[1], receivedRwrDataParameters[4], receivedRwrDataParameters[5]
                                );
                        }
                }
        }catch{}
    }

    private void RWRTrackIDDataHandler(){
        while(true){
            try{
            
                if(!isReadyToRender){
                    receivedRwrData = rwrClient.Receive(ref  rwrEndPoint);
                    receivedRwrInformation = Encoding.ASCII.GetString(receivedRwrData, 0, receivedRwrData.Length);
                    receivedRwrDataParameters = receivedRwrInformation.Split(',');
                    threatType = receivedRwrDataParameters[1];
                    isReadyToRender = true;
                }
                
            }catch{}
            Thread.Sleep(50);
        }
    }

    public void RenderRadarLockStatus(string radarStatus){
        switch(radarStatus){

                case "LOCK":    
                TargetLockIndicator.material.mainTexture = TargetLockOn;
                radarTargetCue.SetActive(true);
                break;

                case "CLEAR":    
                TargetLockIndicator.material.mainTexture = TargetLockOff;
                radarTargetCue.SetActive(false);
                break;
        }
    }

    public void RenderRadarScanMode(string radarScanMode){
        switch(radarScanMode){
                case "FULL-SCAN":
                        RadarScanModeIndicator.material.mainTexture = RadarScanMode1;
                        RadarScanMode.text = "FULL-SCAN";
                        break;

                case "3-4-SCAN":
                        RadarScanModeIndicator.material.mainTexture = RadarScanMode2;
                        RadarScanMode.text = "3-4-SCAN";
                        break;

                case "1-2-SCAN":
                        RadarScanModeIndicator.material.mainTexture = RadarScanMode3;
                        RadarScanMode.text = "1-2-SCAN";
                        break;

                case "1-4-V-SCAN":
                        RadarScanModeIndicator.material.mainTexture = RadarScanMode4;
                        RadarScanMode.text = "1-4-V-SCAN";
                        break;

                case "1-2-V-SCAN":
                        RadarScanModeIndicator.material.mainTexture = RadarScanMode5;
                        RadarScanMode.text = "1-2-V-SCAN";
                        break;

                case "3-4-H-SCAN":
                        RadarScanModeIndicator.material.mainTexture = RadarScanMode6;
                        RadarScanMode.text = "3-4-H-SCAN";
                        break;
        }
    }
    
    public void RenderRadarPivotPosition(string radarPivotPosition){
        switch(radarPivotPosition){
                case "CENTER":
                        RadarPivotPositionIndicator.material.mainTexture = RadarPivotPosition1;
                        RadarElevation.text = "CENTER";
                        break;  

                case "HZS-20":
                        RadarPivotPositionIndicator.material.mainTexture = RadarPivotPosition2;
                        RadarElevation.text = "HZS-20";
                        break;

                case "HZS20":
                        RadarPivotPositionIndicator.material.mainTexture = RadarPivotPosition3;
                        RadarElevation.text = "HZS20";
                        break;

                case "VTS-20":
                        RadarPivotPositionIndicator.material.mainTexture = RadarPivotPosition4;
                        RadarElevation.text = "VTS-20";
                        break;

                case "VTS20":
                        RadarPivotPositionIndicator.material.mainTexture = RadarPivotPosition5;
                        RadarElevation.text = "VTS20";
                        break;
        }
    }

    private void RenderSAMAlerts(){
        if(threatType.Split(':').Length > 1){
                switch(threatType.Split(':')[1]){
                        case "RADAR-LOCK":    
                        RadarLockIndicator.material.mainTexture = RadarLockOn;
                        MissileLaunchIndicator.material.mainTexture = MissileLaunchOff;
                        break;

                        case "FIRE-CONTROL":    
                        MissileLaunchIndicator.material.mainTexture = MissileLaunchOn;
                        RadarLockIndicator.material.mainTexture = RadarLockOff;
                        break;
                }
        }

        }
    

}
