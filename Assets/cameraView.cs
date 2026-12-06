using UnityEngine;

public class cameraView:MonoBehaviour
{
    public GameObject cameraTarget;
    private Transform t;


    void Start()
    {
        
    }
    void Update()
    {

        t = cameraTarget.transform;
        transform.position = new Vector3(t.position.x, t.position.y, transform.position.z);
        
    }

}
