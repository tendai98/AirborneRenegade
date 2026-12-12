using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class FLCSCore : MonoBehaviour
{

	#region TPOD Variables
    public Renderer TARGETING_POD_DISPLAY;
	public Texture blankTexture;
	public GameObject TargettingPodDisplayRenderer;
	public Text sensorZoomIndicator;
	public FlightSystem flightSystemBus;

	const string TARGETING_POD_IP = "192.168.1.2";
	private string TPOD_DATA_ENDPOINT;
	const int TPOD_IMG_DATA_PORT = 2222;
	const int CHUNK_SIZE = 1400;
	private int currentZoomLevel = 0;

	private WebClient frameDataClient;
	private Thread TPOD_DATA_RECV_THREAD;
	private NetworkStream imageDataStream;
	private Texture2D TARGETING_POD_DISPLAY_TEXTURE;
	private byte [] TPOD_IMG_DATA;
	private bool isRunning = false;
	private bool isRenderImageReady = false;
	private bool isTargetingPodEnabled = false;
	private bool blinkState = true;

	public HOTAS hotasInterface;

	private string sensorZoom;
	private bool laserDesignatorStatus, gimbalLockStatus, noLockStatus;

	public GameObject noLockIndicator, laserIndicator, gimbalLockIndicator, targetReticle, normalReticle, soiIndicator;

	#endregion

	#region Default Methods

    void Start()
    {
		TARGETING_POD_DISPLAY.material.mainTexture = blankTexture;
		TARGETING_POD_DISPLAY_TEXTURE = new Texture2D(2, 2);
		TPOD_DATA_ENDPOINT = string.Format("http://{0}:{1}", TARGETING_POD_IP, TPOD_IMG_DATA_PORT);
		frameDataClient = new WebClient();

		ResetIndicators();
		InvokeRepeating("HandleLaserIndicator", 1f, 0.1f);
	}

    void Update()
    { 
		try{
			if(hotasInterface.sideStickControlParameters[5].Equals("1")){ //Test Change
				isTargetingPodEnabled = true;				
				TargettingPodDisplayRenderer.SetActive(true);
				soiIndicator.SetActive(true);

			}else{
				isTargetingPodEnabled = false;				
				TargettingPodDisplayRenderer.SetActive(false);
				soiIndicator.SetActive(false);
			}
		
			if(isTargetingPodEnabled){
				HandleEOSFrameReception();
				RenderEOSFrame();
				HandleEOSSensorState();
			}else{
				ResetIndicators();
			}

		}catch{}
    }
	#endregion


	#region TargetingPod Functions

	void HandleEOSSensorState(){
		try{
			currentZoomLevel = (20 - int.Parse(flightSystemBus.flightParameters[15]));
			sensorZoomIndicator.text = string.Format("ZOOM:{0:00}",currentZoomLevel);
			laserDesignatorStatus = bool.Parse(flightSystemBus.flightParameters[16]);
			gimbalLockIndicator.SetActive(bool.Parse(flightSystemBus.flightParameters[17]));
			noLockIndicator.SetActive(bool.Parse(flightSystemBus.flightParameters[18]));
		}catch{}
	}
	
	void ResetIndicators(){
		normalReticle.SetActive(true);
		TargettingPodDisplayRenderer.SetActive(false);
		soiIndicator.SetActive(false);
		targetReticle.SetActive(false);
		noLockIndicator.SetActive(false);
		laserIndicator.SetActive(false);
		gimbalLockIndicator.SetActive(false);
	}

	private void HandleLaserIndicator(){
		if(laserDesignatorStatus){
			if(blinkState){
				blinkState = false;
			}else{
				blinkState  = true;
			}

			laserIndicator.SetActive(blinkState);
		}else{
			laserIndicator.SetActive(laserDesignatorStatus);
		}
	}

	private void HandleEOSFrameReception(){
		if(!isRunning){
			TPOD_DATA_RECV_THREAD = new Thread(ReceiveEOSFrameDataMethod);
			TPOD_DATA_RECV_THREAD.Start();     
		}			
	}

	private void RenderEOSFrame(){
		if(isRenderImageReady && TPOD_IMG_DATA.Length > 0){
			TARGETING_POD_DISPLAY_TEXTURE.LoadImage(TPOD_IMG_DATA);
			TARGETING_POD_DISPLAY.material.mainTexture = TARGETING_POD_DISPLAY_TEXTURE;				
			isRenderImageReady = false;
		}
		isRunning = false;
	}

	private void ReceiveEOSFrameDataMethod(){
		try{
			isRunning = true;
			TPOD_IMG_DATA = frameDataClient.DownloadData(TPOD_DATA_ENDPOINT);
			isRenderImageReady = true;
		}catch{}
	}
	#endregion
}
