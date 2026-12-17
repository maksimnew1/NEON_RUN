using UnityEngine;

public class VentLift : MonoBehaviour
{
    public float launch=16;
    void OnTriggerEnter(Collider other)
    {var motor=other.GetComponent<ParkourMotor>();if(motor!=null){motor.Launch(launch);NeonAudio.Instance?.Effect(1);}}
}
