using UnityEngine;

public class ObjectDestruction : MonoBehaviour
{

    public float SelfDestructTimeDelay = 2f;

    void Start(){
        Invoke("SelfDestruct", SelfDestructTimeDelay);
    }

    void SelfDestruct(){
        Destroy(gameObject);
    }
}
