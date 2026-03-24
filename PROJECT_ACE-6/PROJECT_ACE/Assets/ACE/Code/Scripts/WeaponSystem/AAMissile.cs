using UnityEngine;

public class AAMissile : MonoBehaviour
{
    private Transform target;

    public void FireMissile(string targetName){
        target = GameObject.FindGameObjectWithTag(targetName).transform;
        Debug.Log(target);
    }
}
