using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ParkourMotor : MonoBehaviour
{
    public float speed=8, acceleration=20, jumpHeight=2.2f, gravity=20;
    public float airControl=.65f, coyoteTime=.15f, jumpBuffer=.10f, wallDuration=2, wallJump=6;
    public float dashDistance=5, dashDuration=.18f, dashCooldown=1.5f, slideDuration=1.2f;
    public Transform body;
    public CharacterController Controller {get; private set;}
    public float DashReady => 1-Mathf.Clamp01(cooldown/dashCooldown);
    public bool Sliding => Controller.height < 1.2f;
    public bool WallRunning {get; private set;}
    public Vector3 Velocity => planar;
    Vector3 planar, dashDirection, wallNormal;
    float vertical, coyote, buffer, slide, dash, cooldown, wallTime, wallLock;
    MovingPlatform riding;
    Vector3 ridePosition;
    Vector3 zipEnd;
    bool zipping;
    public bool Zipping => zipping;
    void Awake(){Controller=GetComponent<CharacterController>();}
    public void Tick(Vector2 input, Quaternion cameraYaw, bool jump, bool slidePressed, bool dashPressed)
    {
        float dt=Time.deltaTime;
        cooldown=Mathf.Max(0,cooldown-dt); wallLock=Mathf.Max(0,wallLock-dt);
        if(zipping)
        {
            Vector3 next=Vector3.MoveTowards(transform.position,zipEnd,15*dt);
            Controller.Move(next-transform.position);
            Face(zipEnd-transform.position,dt);
            if(Vector3.Distance(transform.position,zipEnd)<.2f){zipping=false;vertical=-2;}
            return;
        }
        if(riding!=null && Controller.isGrounded) Controller.Move(riding.transform.position-ridePosition);
        bool ground=Controller.isGrounded;
        if(ground){coyote=coyoteTime;wallTime=0;if(vertical<0)vertical=-2;}
        else coyote-=dt;
        buffer=jump?jumpBuffer:buffer-dt;
        Vector3 wish=cameraYaw*new Vector3(input.x,0,input.y);
        if(wish.sqrMagnitude>.01f) Face(wish,dt);
        if(slidePressed && ground && !Sliding)
        {
            slide=slideDuration;SetHeight(.85f);
            if(planar.magnitude<5)planar=(wish.sqrMagnitude>.01f?wish.normalized:transform.forward)*8;
        }
        slide-=dt;
        if(Sliding && (slide<=0 || buffer>0) && CanStand())SetHeight(1.85f);
        if(dashPressed && cooldown<=0)
        {
            dash=dashDuration;cooldown=dashCooldown;dashDirection=wish.sqrMagnitude>.01f?wish.normalized:transform.forward;
            NeonAudio.Instance?.Effect(1);
        }
        WallRunning=false;
        if(!ground && wallLock<=0 && wallTime<wallDuration && wish.sqrMagnitude>.1f && FindWall(out wallNormal))
        {
            Vector3 along=Vector3.Cross(Vector3.up,wallNormal);
            if(Vector3.Dot(along,wish)<0)along=-along;
            if(Vector3.Dot(along,wish.normalized)>.25f)
            {
                WallRunning=true;wallTime+=dt;planar=along*speed-wallNormal*.8f;vertical=Mathf.Max(vertical,-.7f);
            }
        }
        if(buffer>0 && !Sliding && (coyote>0 || WallRunning))
        {
            vertical=Mathf.Sqrt(2*gravity*jumpHeight);
            if(WallRunning){planar=wallNormal*wallJump+wish.normalized*4;wallLock=.45f;WallRunning=false;}
            coyote=0;buffer=0;NeonAudio.Instance?.Effect(0);
        }
        if(dash>0)
        {
            float step=Mathf.Min(dash,dt);dash-=step;
            Controller.Move((dashDirection*(dashDistance/dashDuration)+Vector3.up*Mathf.Max(vertical,0)*.35f)*step);
        }
        else
        {
            if(!WallRunning)
            {
                if(Sliding && slide>0)planar=Vector3.MoveTowards(planar,wish.sqrMagnitude>.01f?wish.normalized*9:planar.normalized*6,7*dt);
                else planar=Vector3.MoveTowards(planar,wish*speed,acceleration*dt*(ground?1:airControl));
                vertical-=gravity*dt;
            }
            var flags=Controller.Move((planar+Vector3.up*vertical)*dt);
            if((flags&CollisionFlags.Above)!=0 && vertical>0)vertical=0;
        }
        riding=null;
        if(Controller.isGrounded && Physics.Raycast(transform.position+Vector3.up*.2f,Vector3.down,out RaycastHit hit,.5f,~(1<<2),QueryTriggerInteraction.Ignore))
        {riding=hit.collider.GetComponentInParent<MovingPlatform>();if(riding!=null)ridePosition=riding.transform.position;}
        if(body!=null)body.localScale=Vector3.Lerp(body.localScale,new Vector3(1,Sliding? .48f:1,1),dt*14);
    }
    bool FindWall(out Vector3 normal)
    {
        Vector3 origin=transform.position+Vector3.up;
        foreach(var direction in new[]{transform.right,-transform.right})
            if(Physics.Raycast(origin,direction,out RaycastHit hit,1.05f,~(1<<2),QueryTriggerInteraction.Ignore)&&hit.collider.GetComponent<WallSurface>()!=null)
            {normal=hit.normal;return true;}
        normal=Vector3.zero;return false;
    }
    bool CanStand(){return !Physics.CheckCapsule(transform.position+Vector3.up*1.1f,transform.position+Vector3.up*1.48f,.33f,~(1<<2),QueryTriggerInteraction.Ignore);}
    void SetHeight(float h){Controller.height=h;Controller.center=Vector3.up*h*.5f;}
    void Face(Vector3 dir,float dt){dir.y=0;if(dir.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(dir),dt*14);}
    public void Teleport(Vector3 p,Quaternion rot)
    {Controller.enabled=false;transform.SetPositionAndRotation(p,rot);SetHeight(1.85f);Controller.enabled=true;planar=Vector3.zero;vertical=-2;slide=dash=cooldown=wallTime=wallLock=buffer=coyote=0;zipping=false;riding=null;}
    public void Launch(float velocity){vertical=velocity;coyote=0;}
    public void ZipTo(Vector3 end){zipEnd=end;zipping=true;planar=Vector3.zero;vertical=0;}
}
