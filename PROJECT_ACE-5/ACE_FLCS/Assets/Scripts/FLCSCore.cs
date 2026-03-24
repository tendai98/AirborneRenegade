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
	public Transform TPOD_DISPLAY_TRANSFORM;

	const string TARGETING_POD_IP = "192.168.1.7";
	const int TPOD_IMG_DATA_PORT = 2222;
	const int TPOD_ROT_DATA_PORT = 3333;
	const float TPOD_ROTATION_OFFSET = 180f;
	const int CHUNK_SIZE = 1400;
	private float tpodFrameRotation = 0f;

	private Thread TPOD_DATA_RECV_THREAD;
	private TcpClient TPOD_DATA_CLIENT;	// Image Frame Client
	private NetworkStream imageDataStream;
	private UdpClient TPOD_ROTD_CLIENT; // Rotation Data Client
	private Texture2D TARGETING_POD_DISPLAY_TEXTURE;
	public Text sensorAngleText;

	private byte [] TPOD_IMG_DATA;
	private byte [] TPOD_ROT_DATA_RQ = new byte[]{ 0x54, 0x57, 0x50};
	private byte [] TPOD_ROTATION_DATA;
	private bool isRunning = false;
	private bool isRenderImageReady = false;
	private bool isTargetingPodEnabled = false;

	#endregion

	#region Default Methods
    void Start()
    {
		TARGETING_POD_DISPLAY_TEXTURE = new Texture2D(2, 2);
		TPOD_ROTD_CLIENT = new UdpClient();		
	}

    void Update()
    {  
		 if(Input.GetKeyDown(KeyCode.T)){
            if(isTargetingPodEnabled){
                isTargetingPodEnabled = false;
                Debug.Log("TGP: OFF");
            }else{
                isTargetingPodEnabled = true;
                Debug.Log("TGP: ON");
            }
        }

		if(isTargetingPodEnabled){
			handleTPODSystem();
		}
    }
	#endregion


	#region TargetingPod Functions

	private void handleTPODSystem(){
		if(!isRunning){
			TPOD_DATA_RECV_THREAD = new Thread(tpodDataReceptionMethod);
			TPOD_DATA_RECV_THREAD.Start();     
		}

		if(isRenderImageReady){
			sensorAngleText.text = string.Format("{0:000}", ((int) tpodFrameRotation));
			TARGETING_POD_DISPLAY_TEXTURE.LoadImage(TPOD_IMG_DATA);
			TARGETING_POD_DISPLAY.material.mainTexture = TARGETING_POD_DISPLAY_TEXTURE;
			isRenderImageReady = false;			
			isRunning = false;
		} 
	}

	private void tpodDataReceptionMethod(){
		try{
			if(!isRunning){
				
				isRunning = true;
				
				TPOD_ROTD_CLIENT.Send(TPOD_ROT_DATA_RQ, TPOD_ROT_DATA_RQ.Length, TARGETING_POD_IP, TPOD_ROT_DATA_PORT);
				IPEndPoint TPOD_ENDPOINT = new IPEndPoint(IPAddress.Any, 0);
				TPOD_ROTATION_DATA = TPOD_ROTD_CLIENT.Receive(ref TPOD_ENDPOINT);
				
				string rotationInfo = Encoding.ASCII.GetString(TPOD_ROTATION_DATA);
				int dataOffset = 0;
				int maxFrameSize = int.Parse(rotationInfo.Split(',')[2]);
				int fullChunkCount = maxFrameSize / CHUNK_SIZE;
				int remainderChunkSize = maxFrameSize % CHUNK_SIZE;
				TPOD_IMG_DATA = new byte[maxFrameSize]; 
				tpodFrameRotation = float.Parse(rotationInfo.Split(',')[1]); 
				
				TPOD_DATA_CLIENT = new TcpClient(TARGETING_POD_IP, TPOD_IMG_DATA_PORT);
				imageDataStream = TPOD_DATA_CLIENT.GetStream();

				for(int count = 0; count < fullChunkCount; count++){
					dataOffset += imageDataStream.Read(TPOD_IMG_DATA, dataOffset, CHUNK_SIZE); 
					Thread.Sleep(20); // Thread Slow Down to prevent frame render errors
				}

				if(remainderChunkSize > 0){
					dataOffset += imageDataStream.Read(TPOD_IMG_DATA, dataOffset, remainderChunkSize);
				}
				
			
				if(dataOffset == maxFrameSize){				
					isRenderImageReady = true;
				}else{
					isRenderImageReady = false;
					isRunning = false;
				}
							
			}

		}catch{}
	}
	#endregion
}
