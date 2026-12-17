using UnityEngine;

[DefaultExecutionOrder(-50)]
public class MovingPlatform : MonoBehaviour
{
    public Vector3 axis=Vector3.right; public float amplitude=3,period=4,phase;
    Vector3 start;
    void Start(){start=transform.position;}
    void Update(){transform.position=start+axis*(Mathf.Sin(Time.time*2*Mathf.PI/period+phase)*amplitude);}
}
