using UnityEngine;
public class CourierVisual : MonoBehaviour
{
    public ParkourMotor motor;
    public Transform leftLeg,rightLeg,leftArm,rightArm;
    float phase;
    void Update()
    {
        float speed=motor.Velocity.magnitude;phase+=Time.deltaTime*speed*1.6f;
        float swing=motor.Controller.isGrounded?Mathf.Sin(phase)*Mathf.Min(37,speed*5):15;
        leftLeg.localRotation=Quaternion.Euler(swing,0,0);rightLeg.localRotation=Quaternion.Euler(-swing,0,0);
        leftArm.localRotation=Quaternion.Euler(-swing*.7f,0,8);rightArm.localRotation=Quaternion.Euler(swing*.7f,0,-8);
        NeonAudio.Instance?.Steps(speed,motor.Controller.isGrounded&&LevelFlowManager.Instance.Playing);
    }
}
