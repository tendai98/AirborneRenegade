using UnityEngine;
using System.Collections.Generic;

public class Radar : MonoBehaviour {

    public List<string> airThreats;
    public List<string> groundThreats;
    public List<string> radarThreats;

	void Start () {
        airThreats = new List<string>();
	    groundThreats = new List<string>();
        radarThreats = new List<string>();
    }
	
	void Update () {
	
	}


    void OnTriggerEnter(Collider detection)
    {
        try{
            // signals include track[0] = object_id and track[1] = type of object
            string [] track = detection.tag.Split('-');
            if(track.Length == 2){
                switch(track[1]){
                    case "AIR":
                        airThreats.Add(detection.tag);
                        break;

                    case "GROUND":
                        groundThreats.Add(detection.tag);
                        break;

                    case "RADAR":
                        radarThreats.Add(detection.tag);
                        break;
                }
            }
        }catch{}
    }

    void OnTriggerStay(Collider detection)
    {
    }

    void OnTriggerExit(Collider detection)
    {
    }
}
