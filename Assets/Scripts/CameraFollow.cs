using UnityEngine;
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    float yaw,pitch=17;
    public Quaternion FlatRotation=>Quaternion.Euler(0,yaw,0);
    public void Look(Vector2 delta){yaw+=delta.x;pitch=Mathf.Clamp(pitch-delta.y,-12,65);}
    public void Snap(Quaternion rotation){yaw=rotation.eulerAngles.y;pitch=17;Place(true);}
    void LateUpdate(){if(target!=null)Place(false);}
    void Place(bool instant)
    {
        Quaternion rot=Quaternion.Euler(pitch,yaw,0);
        Vector3 focus=target.position+Vector3.up*1.45f;
        Vector3 offset=rot*new Vector3(.65f,.4f,-5.7f);
        if(Physics.SphereCast(focus,.22f,offset.normalized,out RaycastHit hit,offset.magnitude,~(1<<2),QueryTriggerInteraction.Ignore))
            offset=offset.normalized*Mathf.Max(.35f,hit.distance-.15f);
        Vector3 desired=focus+offset;
        transform.position=instant?desired:Vector3.Lerp(transform.position,desired,1-Mathf.Exp(-Time.unscaledDeltaTime*18));
        transform.rotation=Quaternion.LookRotation(focus+rot*Vector3.forward*3-transform.position);
    }
}
