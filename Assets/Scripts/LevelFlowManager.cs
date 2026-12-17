using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class LevelFlowManager : MonoBehaviour
{
    public static LevelFlowManager Instance;
    public enum State { Briefing, Running, Paused, Respawning, Finished }
    public State CurrentState {get;private set;}
    public bool Playing=>CurrentState==State.Running;
    public bool Training=>ResultManager.Training;
    public LevelData Data{get;private set;}
    public int Index{get;private set;}
    public LevelTimer Timer{get;private set;}=new LevelTimer();
    public CheckpointManager Checkpoints{get;private set;}=new CheckpointManager();
    public int Falls{get;private set;}
    public int Tokens{get;private set;}
    public ParkourMotor Motor{get;private set;}
    bool[] collected=new bool[3];
    CameraFollow cameraFollow; HUDController hud; List<RouteInteract> interactions;
    RouteInteract closest;
    float lastGroundHeight;
    string notice;float noticeUntil;
    public string Notice=>Time.unscaledTime<noticeUntil?notice:"";
    public string Prompt=>closest==null?"":closest.Prompt;
    public void Init(int index,Camera cam)
    {
        Instance=this;Index=index;Data=LevelData.Get(index);
        var world=new GameObject("NEON-13 / "+Data.district).transform;
        var city=new CityBuilder(Data,index,world);city.Build();interactions=city.interactions;
        var g=new GameObject("Courier");g.layer=2;g.transform.SetPositionAndRotation(city.spawn,city.rotation);
        var cc=g.AddComponent<CharacterController>();cc.height=1.85f;cc.radius=.36f;cc.center=Vector3.up*.925f;cc.stepOffset=.32f;cc.slopeLimit=50;cc.skinWidth=.04f;
        Motor=g.AddComponent<ParkourMotor>();Motor.body=city.CreateCourier(Motor);
        cameraFollow=cam.gameObject.AddComponent<CameraFollow>();cameraFollow.target=g.transform;cameraFollow.Snap(city.rotation);
        var input=g.AddComponent<PlayerController>();input.motor=Motor;input.orbit=cameraFollow;input.flow=this;
        Checkpoints.Start(city.spawn,city.rotation);lastGroundHeight=city.spawn.y;
        gameObject.AddComponent<NeonAudio>().Init(index);
        hud=new GameObject("HUD",typeof(RectTransform)).AddComponent<HUDController>();hud.Init(this);
        CurrentState=State.Briefing;SetCursor(false);Time.timeScale=0;hud.Briefing();
    }
    void Update()
    {
        if(CurrentState==State.Running)
        {
            Timer.Tick(Time.deltaTime);
            if(PlayerController.Press("pause")){Pause();return;}
            if(Motor.transform.position.y<lastGroundHeight-6 || Motor.transform.position.y<-45){Respawn("Падение с маршрута",true);return;}
            if(Motor.Controller.isGrounded)lastGroundHeight=Motor.transform.position.y;
            closest=null;float best=3.1f;
            foreach(var item in interactions)
            {
                float distance=Vector3.Distance(Motor.transform.position+Vector3.up,item.transform.position);
                if(distance<best){closest=item;best=distance;}
            }
        }
        else if(CurrentState==State.Paused&&PlayerController.Press("pause"))Resume();
        if(CurrentState==State.Running||CurrentState==State.Respawning)hud.Refresh();
    }
    public void Begin()
    {CurrentState=State.Running;Time.timeScale=1;SetCursor(true);hud.Gameplay();Show("Следуй за бирюзовыми указателями",4);}
    public void Checkpoint(int n,Vector3 position,Quaternion rotation)
    {
        if(!Playing||!Checkpoints.Save(n,position,rotation))return;
        Show("Чекпоинт "+n+" / "+Data.checkpoints,3);NeonAudio.Instance?.Effect(2);
    }
    public void Token(int n)
    {
        if(!Playing||n<0||n>=collected.Length||collected[n])return;
        collected[n]=true;Tokens++;Show("Найден жетон "+Tokens+" / 3",2.5f);NeonAudio.Instance?.Effect(3);
    }
    public void Interact()
    {
        if(!Playing||closest==null)return;
        if(closest.kind==RouteInteract.Kind.Zip){Motor.ZipTo(closest.destination);NeonAudio.Instance?.Effect(1);return;}
        if(closest.kind==RouteInteract.Kind.Finish)
        {if(Checkpoints.Current<Data.checkpoints){Show("Пройди все контрольные точки",3);return;}Finish();}
        else Show("Терминал активирован",2);
    }
    public void Respawn(string reason,bool penalty)
    {
        if(CurrentState!=State.Running&&CurrentState!=State.Paused)return;
        if(CurrentState==State.Paused){Time.timeScale=1;SetCursor(true);hud.Gameplay();}
        CurrentState=State.Respawning;
        if(penalty){Falls++;if(!Training)Timer.AddPenalty();NeonAudio.Instance?.Effect(4);}
        StartCoroutine(RespawnRoutine(reason+(penalty&&!Training?"  +5 сек":"")));
    }
    IEnumerator RespawnRoutine(string message)
    {
        Show(message,2);hud.Fade(true);yield return new WaitForSecondsRealtime(.32f);
        Motor.Teleport(Checkpoints.Position,Checkpoints.Rotation);cameraFollow.Snap(Checkpoints.Rotation);
        lastGroundHeight=Checkpoints.Position.y;
        Timer.Tick(.32f);hud.Fade(false);CurrentState=State.Running;
    }
    public void Pause()
    {if(!Playing)return;CurrentState=State.Paused;Time.timeScale=0;SetCursor(false);hud.Pause();}
    public void Resume()
    {CurrentState=State.Running;Time.timeScale=1;SetCursor(true);hud.Gameplay();}
    void Finish()
    {
        CurrentState=State.Finished;ResultManager.Save(Index,Timer.Total,Tokens,Falls);NeonAudio.Instance?.Effect(5);
        Time.timeScale=0;SetCursor(false);hud.Result();
    }
    public void Next(){if(Index<3)Load(Index+1);else hud.Summary();}
    public void Retry(){Load(Index);}
    public static void Load(int i){Time.timeScale=1;SetCursor(false);SceneManager.LoadScene(i<0?"00_Menu":LevelData.Scenes[i]);}
    public void Menu(){Load(-1);}
    public static void SetCursor(bool play){Cursor.lockState=play?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!play;}
    void Show(string msg,float sec){notice=msg;noticeUntil=Time.unscaledTime+sec;}
    void OnDestroy(){if(Instance==this)Instance=null;Time.timeScale=1;}
}
