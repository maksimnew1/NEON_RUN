using UnityEngine;

public class TokenCollector : MonoBehaviour
{
    public int index;
    void Update(){transform.Rotate(0,100*Time.deltaTime,0,Space.World);}
    void OnTriggerEnter(Collider other)
    {if(other.GetComponent<ParkourMotor>()!=null){LevelFlowManager.Instance?.Token(index);gameObject.SetActive(false);}}
}
