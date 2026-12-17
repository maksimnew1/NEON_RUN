using UnityEngine;

public class CheckpointTrigger : MonoBehaviour
{
    public int number; public Vector3 spawn; public Quaternion direction;
    void OnTriggerEnter(Collider other)
    {if(other.GetComponent<ParkourMotor>()!=null)LevelFlowManager.Instance?.Checkpoint(number,spawn,direction);}
}
