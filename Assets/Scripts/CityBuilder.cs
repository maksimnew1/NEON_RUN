using UnityEngine;
using System.Collections.Generic;

// Modular route. Each block uses local coordinates: +Z is the direction of travel.
public class CityBuilder
{
    readonly LevelData data; readonly int level; readonly System.Random random;
    readonly Transform world;
    Material floor,side,metal,cyan,accent,amber,red,glass,white,black;
    public readonly List<RouteInteract> interactions=new List<RouteInteract>();
    public Vector3 spawn; public Quaternion rotation;
    public CityBuilder(LevelData d,int index,Transform root)
    {data=d;level=index;world=root;random=new System.Random(d.seed);CreateMaterials();}
    Material Mat(string name,Color c,bool glow=false)
    {
        Shader shader=Shader.Find("NeonRun/City");
        if(shader==null)shader=Shader.Find("Standard");
        var m=new Material(shader){name=name};m.color=c;
        if(m.HasProperty("_Glow"))m.SetFloat("_Glow",glow?1.5f:0);
        if(m.HasProperty("_EmissionColor")){m.SetColor("_EmissionColor",glow?c*2:Color.black);if(glow)m.EnableKeyword("_EMISSION");}
        return m;
    }
    void CreateMaterials()
    {
        floor=Mat("Steel deck",new Color(.115f,.17f,.23f));side=Mat("Dark cladding",new Color(.048f,.07f,.11f));
        metal=Mat("Blue grey",new Color(.22f,.3f,.39f));black=Mat("Graphite",new Color(.025f,.035f,.055f));
        cyan=Mat("Route cyan",new Color(.035f,.95f,.84f),true);accent=Mat("District",data.accent,true);
        amber=Mat("Warning",new Color(1,.65f,.08f),true);red=Mat("Hazard",new Color(1,.045f,.15f),true);
        glass=Mat("Windows",new Color(.09f,.27f,.43f),true);white=Mat("White",new Color(.8f,.9f,.95f));
    }
    GameObject Cube(Transform p,string name,Vector3 position,Vector3 size,Material mat,bool solid=true)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(p,false);
        g.transform.localPosition=position;g.transform.localScale=size;g.GetComponent<Renderer>().sharedMaterial=mat;
        if(!solid)g.GetComponent<Collider>().enabled=false;return g;
    }
    Transform Group(Transform p,string name,Vector3 position,Quaternion rot)
    {var g=new GameObject(name).transform;g.SetParent(p,false);g.localPosition=position;g.localRotation=rot;return g;}
    GameObject Round(Transform p,string name,PrimitiveType type,Vector3 position,Vector3 size,Material mat,bool solid=false)
    {
        var g=GameObject.CreatePrimitive(type);g.name=name;g.transform.SetParent(p,false);g.transform.localPosition=position;
        g.transform.localScale=size;g.GetComponent<Renderer>().sharedMaterial=mat;if(!solid)g.GetComponent<Collider>().enabled=false;return g;
    }
    void Deck(Transform p,float from,float to,float width=10,float y=0,float x=0)
    {
        float mid=(from+to)/2,len=to-from;
        Cube(p,"Platform",new Vector3(x,y-.65f,mid),new Vector3(width,1.3f,len),floor);
        for(int s=-1;s<=1;s+=2)
            Cube(p,"Luminous edge",new Vector3(x+s*(width/2-.16f),y+.025f,mid),new Vector3(.13f,.06f,len-.1f),cyan,false);
        Cube(p,"Understructure",new Vector3(x,y-1.6f,mid),new Vector3(width*.7f,.7f,Mathf.Max(.2f,len-1)),side,false);
    }
    void Arrow(Transform p,float z,float y=0,float x=0)
    {
        var a=Group(p,"Direction chevron",new Vector3(x,y+.045f,z),Quaternion.identity);
        for(int s=-1;s<=1;s+=2){
            var b=Cube(a,"Chevron",new Vector3(s*.36f,0,0),new Vector3(.15f,.07f,1.12f),cyan,false);
            b.transform.localRotation=Quaternion.Euler(0,-s*43,0);
        }
    }
    void Sign(Transform p,string title,string hint,float z=4,float y=0)
    {
        var g=Group(p,"Route sign",new Vector3(-4.2f,y+2.55f,z),Quaternion.identity);
        Cube(g,"Panel",Vector3.zero,new Vector3(3.2f,1.35f,.2f),black,false);
        Cube(g,"Panel accent",new Vector3(0,.64f,-.12f),new Vector3(3.2f,.07f,.05f),accent,false);
        Label(g,title,new Vector3(0,.31f,-.12f),.19f,Color.white);
        Label(g,hint,new Vector3(0,-.17f,-.12f),.11f,new Color(.2f,1,.9f));
        Cube(g,"Stand",new Vector3(0,-1.65f,0),new Vector3(.12f,2,.12f),metal,false);
    }
    void Label(Transform p,string value,Vector3 pos,float size,Color color)
    {
        var t=new GameObject("Text").AddComponent<TextMesh>();t.transform.SetParent(p,false);t.transform.localPosition=pos;
        t.font=Resources.Load<Font>("NeonFont");if(t.font!=null)t.GetComponent<Renderer>().sharedMaterial=t.font.material;
        t.text=value;t.anchor=TextAnchor.MiddleCenter;t.alignment=TextAlignment.Center;
        t.fontSize=64;t.characterSize=size;t.color=color;
    }
    void Trigger(GameObject g)
    {
        g.GetComponent<Collider>().isTrigger=true;var rb=g.AddComponent<Rigidbody>();rb.isKinematic=true;rb.useGravity=false;
    }
    GameObject InvisibleTrigger(Transform p,string name,Vector3 pos,Vector3 size)
    {var g=Cube(p,name,pos,size,cyan);g.GetComponent<Renderer>().enabled=false;Trigger(g);return g;}
    void Checkpoint(Transform p,int number)
    {
        var g=InvisibleTrigger(p,"Checkpoint "+number,new Vector3(0,1.2f,3.8f),new Vector3(10,3,2.4f));
        var cp=g.AddComponent<CheckpointTrigger>();cp.number=number;cp.spawn=p.TransformPoint(new Vector3(0,.15f,3.8f));cp.direction=p.rotation;
        for(int s=-1;s<=1;s+=2)Cube(p,"Checkpoint pillar",new Vector3(s*4.5f,1.5f,3.8f),new Vector3(.26f,3,.26f),cyan,false);
        Cube(p,"Checkpoint gate",new Vector3(0,3.1f,3.8f),new Vector3(9.2f,.16f,.2f),cyan,false);
        Sign(p,"CHECKPOINT "+number,"Маршрут сохранён",7);
    }
    void Token(Transform p,int index)
    {
        float s=index%2==0?1:-1;
        Deck(p,4,10,3,0,s*6);
        Cube(p,"Secret indicator",new Vector3(s*6,.08f,8),new Vector3(1.7f,.13f,1.7f),amber,false);
        var g=Round(p,"Token "+(index+1),PrimitiveType.Sphere,new Vector3(s*6,1.2f,8),new Vector3(.6f,.6f,.6f),accent,true);
        Trigger(g);g.AddComponent<TokenCollector>().index=index;
    }
    void Beam(Transform p,float z)
    {
        for(int s=-1;s<=1;s+=2)Cube(p,"Beam support",new Vector3(s*4.8f,1.2f,z),new Vector3(.3f,2.4f,.55f),metal);
        Cube(p,"Slide gate",new Vector3(0,1.72f,z),new Vector3(9.5f,1.4f,1.6f),side);
        Cube(p,"Low gate stripe",new Vector3(0,1.08f,z-.82f),new Vector3(9.5f,.14f,.09f),amber,false);
    }
    void Gap(Transform p,float gap)
    {
        Deck(p,0,17);Deck(p,17+gap,42);
        Cube(p,"Jump marker",new Vector3(0,.07f,16.75f),new Vector3(9.7f,.12f,.25f),amber,false);
        Arrow(p,14);Arrow(p,31);
    }
    void WallRun(Transform p)
    {
        Gap(p,10);
        var wall=Cube(p,"Wall run surface",new Vector3(4.6f,1.75f,22),new Vector3(.45f,3.5f,16),metal);
        wall.AddComponent<WallSurface>();
        Cube(p,"Wall run marker",new Vector3(4.35f,1.35f,22),new Vector3(.06f,.19f,15.5f),cyan,false);
        // Lower, longer route around the chasm, accessible without advanced movement.
        Deck(p,15,29,2.5f,-.25f,-6.2f);
        Sign(p,"WALL-RUN","Справа стена • слева обход");
    }
    void Zip(Transform p)
    {
        Deck(p,0,14);Deck(p,28,42);
        var a=new Vector3(0,2.8f,10);var b=new Vector3(0,2.8f,31);
        var cable=Cube(p,"Zipline cable",(a+b)*.5f,new Vector3(.09f,.09f,(b-a).magnitude),cyan,false);
        cable.transform.localRotation=Quaternion.LookRotation(b-a);
        var g=Round(p,"Zipline station",PrimitiveType.Cylinder,new Vector3(0,.65f,10),new Vector3(.75f,.65f,.75f),accent,false);
        var inter=g.AddComponent<RouteInteract>();inter.kind=RouteInteract.Kind.Zip;inter.destination=p.TransformPoint(new Vector3(0,.2f,31));interactions.Add(inter);
        Sign(p,"ZIPLINE","Подойди к станции и нажми E");
        for(int s=-1;s<=1;s+=2){Cube(p,"Zip support",new Vector3(s*1.1f,1.4f,10),new Vector3(.15f,2.8f,.15f),metal,false);}
    }
    void Moving(Transform p)
    {
        Deck(p,0,13);Deck(p,29,42);
        var g=Group(p,"Moving deck",new Vector3(0,0,21),Quaternion.identity);
        Deck(g,-3,3,6);
        var movement=g.gameObject.AddComponent<MovingPlatform>();movement.axis=p.forward;movement.amplitude=5;movement.period=4.8f;movement.phase=(float)random.NextDouble()*6.28f;
        for(int s=-1;s<=1;s+=2)Cube(p,"Platform rails",new Vector3(s*3.4f,-.5f,21),new Vector3(.14f,.15f,17),amber,false);
        Sign(p,"ПОДВИЖНАЯ ПЛАТФОРМА","Дождись сближения • SPACE");
    }
    void Laser(Transform p,float z)
    {
        float y=1.48f;
        for(int s=-1;s<=1;s+=2)Cube(p,"Laser emitter",new Vector3(s*4.8f,1.2f,z),new Vector3(.38f,2.4f,.4f),metal);
        var g=Cube(p,"Timed laser",new Vector3(0,y,z),new Vector3(9.6f,.65f,.22f),red);Trigger(g);
        var hazard=g.AddComponent<HazardController>();hazard.timed=true;hazard.phase=(float)random.NextDouble()*4.5f;hazard.visual=g.GetComponent<Renderer>();
        Cube(p,"Warning line",new Vector3(0,.04f,z-2),new Vector3(9.2f,.08f,.18f),amber,false);
    }
    void Pendulum(Transform p)
    {
        Cube(p,"Swing frame",new Vector3(0,5.1f,21),new Vector3(10,.25f,.25f),metal,false);
        var pivot=Group(p,"Pendulum",new Vector3(0,5,21),Quaternion.identity);pivot.gameObject.AddComponent<SwingBeam>();
        Cube(pivot,"Arm",new Vector3(0,-1.9f,0),new Vector3(.14f,3.8f,.14f),metal,false);
        var g=Cube(pivot,"Hazard head",new Vector3(0,-3.8f,0),new Vector3(2.6f,1.65f,1.7f),red);Trigger(g);g.AddComponent<HazardController>();
        Sign(p,"МАЯТНИК","Выбери момент для прохода");
    }
    void Ramp(Transform p,float rise)
    {
        Deck(p,0,10);Deck(p,30,42,10,rise);
        var ramp=Cube(p,"Inclined deck",new Vector3(0,rise*.5f-.42f,20),new Vector3(10,.8f,Mathf.Sqrt(400+rise*rise)),floor);
        ramp.transform.localRotation=Quaternion.Euler(-Mathf.Atan2(rise,20)*Mathf.Rad2Deg,0,0);
        for(int s=-1;s<=1;s+=2){var rail=Cube(p,"Ramp edge",new Vector3(s*4.8f,rise*.5f+.06f,20),new Vector3(.13f,.09f,Mathf.Sqrt(400+rise*rise)),cyan,false);rail.transform.localRotation=ramp.transform.localRotation;}
        Arrow(p,34,rise);Sign(p,"ПОДЪЁМ","Следуй по световым линиям");
    }
    void Vent(Transform p,float rise)
    {
        Deck(p,0,18);Deck(p,23,42,10,rise);
        // Side ramp remains an accessible alternative to the air lift.
        var ramp=Cube(p,"Maintenance ramp",new Vector3(-4,rise*.5f-.4f,19.5f),new Vector3(2,.8f,Mathf.Sqrt(49+rise*rise)),metal);
        ramp.transform.localRotation=Quaternion.Euler(-Mathf.Atan2(rise,7)*Mathf.Rad2Deg,0,0);
        Round(p,"Vent ring",PrimitiveType.Cylinder,new Vector3(0,.08f,17),new Vector3(2.6f,.07f,2.6f),cyan,false);
        var v=InvisibleTrigger(p,"Air lift",new Vector3(0,.9f,17),new Vector3(3,2,2.4f));v.AddComponent<VentLift>().launch=17;
        for(int i=0;i<5;i++)Round(p,"Air stream",PrimitiveType.Cylinder,new Vector3(0,.7f+i*.65f,17),new Vector3(2.1f-i*.28f,.035f,2.1f-i*.28f),cyan,false);
        Sign(p,"ВЕНТИЛЯЦИЯ","Поток воздуха поднимет тебя");
    }
    void Obstacles(Transform p)
    {
        Deck(p,0,42);
        for(int i=0;i<3;i++){float x=(i%2==0?-1:1)*2.8f;
            Cube(p,"Cargo barrier",new Vector3(x,.66f,14+i*7),new Vector3(3.6f,1.32f,2.4f),metal);
            Cube(p,"Cargo edge",new Vector3(x,1.34f,14+i*7),new Vector3(3.4f,.08f,.16f),amber,false);}
        Sign(p,"КОНТЕЙНЕРЫ","Обойди или перепрыгни");
    }
    void TowerCore()
    {
        Cube(world,"Communication tower core",new Vector3(105,10,105),new Vector3(146,102,146),side,false);
        Cube(world,"Tower upper Crown",new Vector3(105,61,105),new Vector3(150,2,150),metal,false);
        for(int h=0;h<9;h++)
        {
            float y=-28+h*10;
            Cube(world,"West facade",new Vector3(31.85f,y,105),new Vector3(.3f,.6f,140),accent,false);
            Cube(world,"East facade",new Vector3(178.15f,y,105),new Vector3(.3f,.6f,140),accent,false);
            Cube(world,"North facade",new Vector3(105,y,178.15f),new Vector3(140,.6f,.3f),accent,false);
            Cube(world,"South facade",new Vector3(105,y,31.85f),new Vector3(140,.6f,.3f),accent,false);
        }
        for(int i=0;i<4;i++){float x=61+i*29;
            Cube(world,"Tower antenna",new Vector3(x,77,105),new Vector3(.8f,30,.8f),metal,false);
            Round(world,"Tower antenna signal",PrimitiveType.Sphere,new Vector3(x,92,105),Vector3.one*1.6f,accent);}
    }
    void Scenery(Transform p,int n)
    {
        if(level==3)
        {
            // External supports avoid obstructing upper/lower laps of the spiral.
            if(n%2==0)Cube(p,"Cantilever",new Vector3(15,-2,21),new Vector3(22,1.2f,1.8f),metal,false);
            Cube(p,"Exterior guide rail",new Vector3(-5.4f,-.5f,21),new Vector3(.2f,.19f,35),accent,false);
            return;
        }
        for(int s=-1;s<=1;s+=2)
        {
            float x=s*(16+random.Next(0,13));float height=random.Next(14,32);float z=12+random.Next(0,16);
            Cube(p,"City block",new Vector3(x,-height/2-2,z),new Vector3(10,height,18),side,false);
            Cube(p,"Roof cap",new Vector3(x,-2,z),new Vector3(10.5f,.4f,18.5f),metal,false);
            for(int j=0;j<4;j++)Cube(p,"Facade lights",new Vector3(x-s*5.03f,-4-j*3,z),new Vector3(.12f,.5f,14.3f),j%3==0?accent:glass,false);
            if(level==2)
            {
                var pipe=Round(p,"Industrial pipe",PrimitiveType.Cylinder,new Vector3(x-s*5.5f,1.5f,21),new Vector3(1.7f,17,1.7f),metal);
                pipe.transform.localRotation=Quaternion.Euler(90,0,0);
                if(n%3==0)Round(p,"Storage tank",PrimitiveType.Cylinder,new Vector3(x,1.1f,z),new Vector3(6,3,6),side);
            }
            else if(level==1)
            {
                Cube(p,"Rooftop HVAC",new Vector3(x,.3f,z),new Vector3(4.5f,3.8f,5.5f),metal,false);
                Cube(p,"HVAC grille",new Vector3(x-s*2.28f,.8f,z),new Vector3(.05f,1.2f,4.2f),glass,false);
            }
            else if(n%3==1)Cube(p,"Courtyard billboard",new Vector3(x-s*4.9f,2,z),new Vector3(.15f,3.4f,8),accent,false);
            if(n%3==0){Cube(p,"Antenna",new Vector3(x,1.5f,z),new Vector3(.25f,7,.25f),metal,false);Round(p,"Signal",PrimitiveType.Sphere,new Vector3(x,5,z),Vector3.one*.5f,accent);}
        }
    }
    public void Build()
    {
        Vector3 position=new Vector3(0,level==0?4:level==3?24:15,0);
        int heading=0,turn=0,cp=0,token=0;
        spawn=position+new Vector3(0,.16f,1.6f);rotation=Quaternion.identity;
        int n=data.modules;
        int turnInterval=level==3?5:7;
        if(level==3)TowerCore();
        int[] pattern=level==0?new[]{0,1,2,0,3,2,1,0,4}:level==1?new[]{2,5,3,0,6,2,5,4,1}:level==2?new[]{7,8,2,9,3,1,7,8,5,4}:new[]{10,5,11,8,7,3,10,9,6,2,1};
        for(int i=0;i<n;i++)
        {
            bool corner=i>0&&i%turnInterval==0;
            if(corner){if(level==3)heading=(heading+90)%360;else if(heading==0){heading=(turn++%2==0?90:-90);}else heading=0;}
            Quaternion rot=Quaternion.Euler(0,heading,0);
            Transform p=Group(world,$"{i+1:00} Module",position,rot);
            if(corner)
            {
                Cube(p,"Junction",new Vector3(0,-.67f,0),new Vector3(10,1.3f,10),floor);
                Arrow(p,1.2f);
                Sign(p,"ПОВОРОТ","Следуй за бирюзовым краем",6);
            }
            bool check=cp<data.checkpoints && i==Mathf.RoundToInt((cp+1)*n/(float)(data.checkpoints+1));
            bool secret=token<3 && i==Mathf.RoundToInt((token+1)*n/4f);
            int kind=(i==0||i==n-1||check||corner)?0:pattern[(i-1)%pattern.Length];
            float rise=0;
            switch(kind)
            {
                case 0:Deck(p,0,42);break;
                case 1:Deck(p,0,42);Beam(p,16);Sign(p,"СКОЛЬЖЕНИЕ","Left CTRL • до ворот");break;
                case 2:Gap(p,4);Sign(p,"ПРЫЖОК","SPACE • с края платформы");break;
                case 3:Gap(p,9);Sign(p,"РЫВОК","SPACE + Left SHIFT");break;
                case 4:Obstacles(p);break;
                case 5:WallRun(p);break;
                case 6:Zip(p);break;
                case 7:Moving(p);break;
                case 8:Deck(p,0,42);Laser(p,18);Laser(p,30);Sign(p,"ЛАЗЕРЫ","Подожди или проскользни");break;
                case 9:Deck(p,0,42);Pendulum(p);break;
                case 10:rise=4;Ramp(p,rise);break;
                case 11:rise=3.5f;Vent(p,rise);break;
            }
            Arrow(p,5);Arrow(p,37,rise);
            if(i%turnInterval==turnInterval-1 && i<n-1)Sign(p,"ПОВОРОТ ВПЕРЕДИ","На стыке платформ смени направление",34,rise);
            if(check)Checkpoint(p,++cp);
            if(secret)Token(p,token++);
            if(i==0){Sign(p,"NEON / "+(level+1),"WASD • SPACE • мышь",9);}
            if(kind==0 && i>0 && i<n-1 && !check && !corner && i%5==0)Terminal(p);
            if(i==n-1)Finish(p);
            Scenery(p,i);
            position+=rot*new Vector3(0,rise,42);
        }
    }
    void Terminal(Transform p)
    {
        var g=Cube(p,"Network terminal",new Vector3(3.9f,1,13),new Vector3(.8f,2,.7f),metal);
        Cube(p,"Terminal display",new Vector3(3.9f,1.4f,12.62f),new Vector3(.65f,.5f,.06f),cyan,false);
        var r=g.AddComponent<RouteInteract>();r.kind=RouteInteract.Kind.Terminal;interactions.Add(r);
    }
    void Finish(Transform p)
    {
        var basePos=new Vector3(0,.4f,36);
        Round(p,"Beacon base",PrimitiveType.Cylinder,basePos,new Vector3(3.2f,.4f,3.2f),metal,false);
        var g=Round(p,"Beacon",PrimitiveType.Cylinder,new Vector3(0,1.4f,36),new Vector3(.9f,1.2f,.9f),accent,false);
        Round(p,"Beacon light",PrimitiveType.Sphere,new Vector3(0,3.2f,36),Vector3.one*.85f,cyan,false);
        var r=g.AddComponent<RouteInteract>();r.kind=RouteInteract.Kind.Finish;interactions.Add(r);
        Sign(p,"МАЯК","E • завершить маршрут",29);
        for(int s=-1;s<=1;s+=2)Cube(p,"Beacon tower",new Vector3(s*4,4,39),new Vector3(.5f,8,.5f),accent,false);
    }
    public Transform CreateCourier(ParkourMotor motor)
    {
        var p=Group(motor.transform,"Courier model",Vector3.zero,Quaternion.identity);
        var cv=p.gameObject.AddComponent<CourierVisual>();cv.motor=motor;
        Cube(p,"Jacket",new Vector3(0,1.23f,0),new Vector3(.56f,.6f,.32f),black,false);
        Cube(p,"Chest armor",new Vector3(0,1.31f,.18f),new Vector3(.51f,.35f,.12f),metal,false);
        Cube(p,"Backpack",new Vector3(0,1.27f,-.24f),new Vector3(.42f,.48f,.23f),side,false);
        Cube(p,"Backpack light",new Vector3(0,1.27f,-.37f),new Vector3(.31f,.07f,.04f),cyan,false);
        Round(p,"Helmet",PrimitiveType.Sphere,new Vector3(0,1.75f,0),new Vector3(.47f,.46f,.43f),metal);
        Cube(p,"Visor",new Vector3(0,1.76f,.19f),new Vector3(.36f,.12f,.10f),cyan,false);
        cv.leftLeg=Limb(p,new Vector3(-.16f,.94f,0),false);
        cv.rightLeg=Limb(p,new Vector3(.16f,.94f,0),false);
        cv.leftArm=Limb(p,new Vector3(-.36f,1.5f,0),true);
        cv.rightArm=Limb(p,new Vector3(.36f,1.5f,0),true);
        return p;
    }
    Transform Limb(Transform p,Vector3 pos,bool arm)
    {
        var g=Group(p,arm?"Arm":"Leg",pos,Quaternion.identity);
        Cube(g,"Suit",new Vector3(0,arm?-.23f:-.38f,0),new Vector3(arm? .18f:.23f,arm? .48f:.72f,.22f),metal,false);
        Cube(g,"Trim",new Vector3(0,arm?-.35f:-.22f,-.12f),new Vector3(.13f,.07f,.03f),cyan,false);
        Cube(g,arm?"Glove":"Boot",new Vector3(0,arm?-.46f:-.84f,arm?0:.05f),new Vector3(.21f,.17f,arm? .23f:.34f),black,false);
        return g;
    }
}
