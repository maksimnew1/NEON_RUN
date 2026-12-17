using UnityEngine;

public class HazardController : MonoBehaviour
{
    public bool timed; public float phase; public Renderer visual;
    public bool Active=>!timed||Mathf.Repeat(Time.time+phase,4.5f)<2.7f;
    void Update(){if(visual!=null)visual.enabled=Active;}
    void OnTriggerEnter(Collider other){Touch(other);}
    void OnTriggerStay(Collider other){Touch(other);}
    void Touch(Collider other){if(Active&&other.GetComponent<ParkourMotor>()!=null)LevelFlowManager.Instance?.Respawn("Опасная зона",true);}
}
