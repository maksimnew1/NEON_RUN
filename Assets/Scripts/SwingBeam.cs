using UnityEngine;

public class SwingBeam : MonoBehaviour
{
    public float angle=62,period=3.5f;
    Quaternion start;
    void Start(){start=transform.localRotation;}
    void Update(){transform.localRotation=start*Quaternion.Euler(0,0,Mathf.Sin(Time.time*2*Mathf.PI/period)*angle);}
}
