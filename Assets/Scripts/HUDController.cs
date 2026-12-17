using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class HUDController : MonoBehaviour
{
    LevelFlowManager flow; RectTransform root,screen,hud; Font font;
    Text time,rank,token,checkpoint,dashText,prompt,notice;
    Image dashBar,fade;
    Color ink=new Color(.025f,.045f,.075f,.96f),panel=new Color(.04f,.08f,.13f,.93f),
          cyan=new Color(.16f,1,.87f),muted=new Color(.57f,.69f,.8f);
    public void Init(LevelFlowManager f)
    {
        flow=f;font=Resources.Load<Font>("NeonFont");
        var canvas=gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
        gameObject.AddComponent<GraphicRaycaster>();root=GetComponent<RectTransform>();
        screen=Rect(root,"Screen",new Vector2(0,0),new Vector2(1,1),Vector2.zero,Vector2.zero);
        hud=Rect(root,"HUD",new Vector2(0,0),new Vector2(1,1),Vector2.zero,Vector2.zero);
        fade=Fill(root,"Respawn fade",new Color(0,0,0,.92f));fade.gameObject.SetActive(false);fade.raycastTarget=false;
    }
    RectTransform Rect(Transform p,string name,Vector2 amin,Vector2 amax,Vector2 pos,Vector2 size)
    {var g=new GameObject(name,typeof(RectTransform));var r=g.GetComponent<RectTransform>();r.SetParent(p,false);r.anchorMin=amin;r.anchorMax=amax;r.anchoredPosition=pos;r.sizeDelta=size;return r;}
    RectTransform Box(Transform p,string name,float x,float y,float w,float h)
    {return Rect(p,name,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(x,y),new Vector2(w,h));}
    Image Fill(Transform p,string name,Color c)
    {var r=Rect(p,name,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);var i=r.gameObject.AddComponent<Image>();i.color=c;return i;}
    Text TextAt(Transform p,string value,float x,float y,float w,float h,int size,Color color,TextAnchor anchor=TextAnchor.MiddleLeft)
    {
        var r=Box(p,"Text",x,y,w,h);var t=r.gameObject.AddComponent<Text>();t.font=font;t.text=value;t.fontSize=size;t.color=color;t.alignment=anchor;
        t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Overflow;t.raycastTarget=false;return t;
    }
    void Button(Transform p,string value,float x,float y,float w,float h,System.Action action,bool main=false)
    {
        var r=Box(p,"Button: "+value,x,y,w,h);var image=r.gameObject.AddComponent<Image>();image.color=main?cyan:new Color(.10f,.18f,.25f);
        var b=r.gameObject.AddComponent<Button>();b.targetGraphic=image;
        var colors=b.colors;colors.normalColor=Color.white;colors.highlightedColor=new Color(.76f,1,.95f);colors.pressedColor=new Color(.52f,.75f,.72f);b.colors=colors;
        TextAt(r,value,0,0,w-24,h,25,main?ink:Color.white,TextAnchor.MiddleCenter);
        b.onClick.AddListener(()=>action());
    }
    void Clear(RectTransform r)
    {foreach(Transform child in r){child.gameObject.SetActive(false);Destroy(child.gameObject);}}
    void Screen(bool opaque=true)
    {
        Clear(screen);screen.gameObject.SetActive(true);hud.gameObject.SetActive(false);
        Fill(screen,"Background",opaque?ink:new Color(.015f,.03f,.06f,.79f));
    }
    void Header(string title,string subtitle)
    {
        TextAt(screen,"NEON RUN  /  ПОСЛЕДНИЙ МАРШРУТ",-500,460,800,55,26,cyan);
        TextAt(screen,title,0,335,1500,100,58,Color.white,TextAnchor.MiddleCenter);
        TextAt(screen,subtitle,0,255,1400,65,25,muted,TextAnchor.MiddleCenter);
    }
    public void MainMenu()
    {
        LevelFlowManager.SetCursor(false);Screen();
        // Architectural motif rendered in the same restrained neon palette.
        for(int i=0;i<8;i++){var r=Box(screen,"City silhouette",605+i*45,-230+(i%3)*55,35,410+(i%4)*90);var img=r.gameObject.AddComponent<Image>();img.color=new Color(.045f,.12f,.18f);img.raycastTarget=false;}
        TextAt(screen,"НЕОН-13  /  АВАРИЙНЫЙ КАНАЛ",-520,436,800,54,24,cyan);
        TextAt(screen,"NEON RUN",-370,265,1050,150,108,Color.white);
        TextAt(screen,"ПОСЛЕДНИЙ МАРШРУТ",-370,168,1050,64,43,cyan);
        TextAt(screen,"Энергосеть отключена. Доставь сигнал\nна вершину башни связи.",-370,70,1050,105,30,muted);
        float x=-630;
        Button(screen,"НОВАЯ ИГРА",x,-75,530,74,()=>{ResultManager.Training=false;ResultManager.Begin();LevelFlowManager.Load(0);},true);
        Button(screen,"ВЫБОР УРОВНЯ",x,-165,530,74,()=>LevelSelect(false));
        Button(screen,"ТРЕНИРОВКА",x,-255,530,74,()=>LevelSelect(true));
        Button(screen,"ВЫХОД",x,-345,530,74,()=>Application.Quit());
        TextAt(screen,"4 района  •  12 секретных жетонов  •  цель: 20:00",-365,-462,1100,50,24,muted);
        for(int i=0;i<4;i++){var d=LevelData.Get(i);TextAt(screen,$"0{i+1}     {d.district}",565,210-i*112,620,50,29,Color.white);TextAt(screen,$"ЦЕЛЬ  {LevelTimer.Format(d.targetSeconds)}",565,170-i*112,620,45,20,d.accent);}
    }
    void LevelSelect(bool training)
    {
        Screen();Header(training?"Тренировка":"Выбор уровня",training?"Без штрафов времени • R — повтор чекпоинта":"Все районы доступны для повторного прохождения");
        for(int i=0;i<4;i++)
        {
            int idx=i;var d=LevelData.Get(i);float y=145-i*112;
            var back=Box(screen,"District card",0,y,1280,96);back.gameObject.AddComponent<Image>().color=panel;
            TextAt(back,$"0{i+1}  {d.district}",-415,13,390,45,25,Color.white);
            TextAt(back,"Цель "+LevelTimer.Format(d.targetSeconds),-415,-22,390,36,19,d.accent);
            string best=ResultManager.Best(i)>0?LevelTimer.Format(ResultManager.Best(i)):"—";
            TextAt(back,$"Рекорд {best}   •   Жетоны {ResultManager.BestTokens(i)}/3",135,0,620,55,23,muted);
            Button(back,"ИГРАТЬ",505,0,210,61,()=>{ResultManager.Training=training;ResultManager.Begin();ResultManager.Campaign=false;LevelFlowManager.Load(idx);},true);
        }
        Button(screen,"НАЗАД",0,-390,320,64,MainMenu);
    }
    public void Briefing()
    {
        Screen(false);Header(flow.Data.district,$"РАЙОН 0{flow.Index+1}  /  04     •     "+(flow.Training?"ТРЕНИРОВКА":"ОБЫЧНЫЙ РЕЖИМ"));
        TextAt(screen,flow.Data.briefing,0,110,1100,140,34,Color.white,TextAnchor.MiddleCenter);
        TextAt(screen,$"Цель  {LevelTimer.Format(flow.Data.targetSeconds)}    •    Чекпоинты  {flow.Data.checkpoints}    •    Жетоны  3",0,-15,1250,60,27,cyan,TextAnchor.MiddleCenter);
        TextAt(screen,"WASD — движение    SPACE — прыжок    CTRL — скольжение\nSHIFT — рывок    Мышь — камера    E — использование    ESC — пауза",0,-115,1300,95,24,muted,TextAnchor.MiddleCenter);
        Button(screen,"НА МАРШРУТ",0,-260,390,76,flow.Begin,true);Button(screen,"В МЕНЮ",0,-352,390,63,flow.Menu);
    }
    Text HudText(string value,Vector2 anchor,Vector2 pos,Vector2 size,int fontsize,Color color,TextAnchor align)
    {var r=Rect(hud,"HUD Label",anchor,anchor,pos,size);var t=r.gameObject.AddComponent<Text>();t.font=font;t.text=value;t.fontSize=fontsize;t.color=color;t.alignment=align;t.raycastTarget=false;return t;}
    public void Gameplay()
    {
        screen.gameObject.SetActive(false);hud.gameObject.SetActive(true);
        Clear(hud);
        time=HudText("",new Vector2(0,1),new Vector2(160,-72),new Vector2(270,80),48,Color.white,TextAnchor.MiddleLeft);
        rank=HudText("",new Vector2(0,1),new Vector2(260,-128),new Vector2(470,45),23,cyan,TextAnchor.MiddleLeft);
        HudText($"0{flow.Index+1} / {flow.Data.district}",new Vector2(1,1),new Vector2(-330,-64),new Vector2(610,60),30,Color.white,TextAnchor.MiddleRight);
        HudText("ESC — пауза",new Vector2(1,1),new Vector2(-160,-115),new Vector2(270,45),21,muted,TextAnchor.MiddleRight);
        token=HudText("",new Vector2(1,0),new Vector2(-235,105),new Vector2(420,60),32,Color.white,TextAnchor.MiddleRight);
        checkpoint=HudText("",new Vector2(1,0),new Vector2(-235,53),new Vector2(420,45),24,cyan,TextAnchor.MiddleRight);
        dashText=HudText("",new Vector2(0,0),new Vector2(210,104),new Vector2(370,50),25,Color.white,TextAnchor.MiddleLeft);
        var bg=Rect(hud,"Dash background",Vector2.zero,Vector2.zero,new Vector2(175,58),new Vector2(300,14));bg.gameObject.AddComponent<Image>().color=panel;
        dashBar=Fill(bg,"Charge",cyan);dashBar.type=Image.Type.Filled;dashBar.fillMethod=Image.FillMethod.Horizontal;dashBar.raycastTarget=false;
        HudText("·",new Vector2(.5f,.5f),Vector2.zero,new Vector2(45,45),44,Color.white,TextAnchor.MiddleCenter);
        prompt=HudText("",new Vector2(.5f,.5f),new Vector2(0,-95),new Vector2(900,65),30,cyan,TextAnchor.MiddleCenter);
        notice=HudText("",new Vector2(.5f,1),new Vector2(0,-100),new Vector2(1050,65),30,Color.white,TextAnchor.MiddleCenter);
        Refresh();
    }
    public void Refresh()
    {
        if(time==null)return;time.text=LevelTimer.Format(flow.Timer.Total);
        rank.text=$"РАНГ {LevelTimer.Rank(flow.Timer.Total,flow.Data.targetSeconds)}  /  ЦЕЛЬ {LevelTimer.Format(flow.Data.targetSeconds)}";
        token.text=$"ЖЕТОНЫ   {flow.Tokens} / 3";checkpoint.text=$"ЧЕКПОИНТ   {flow.Checkpoints.Current} / {flow.Data.checkpoints}";
        dashBar.fillAmount=flow.Motor.DashReady;dashText.text=flow.Motor.DashReady>.99f?"SHIFT  /  РЫВОК ГОТОВ":"SHIFT  /  ПЕРЕЗАРЯДКА";
        prompt.text=flow.Prompt;notice.text=flow.Notice;
    }
    public void Fade(bool visible){fade.gameObject.SetActive(visible);}
    public void Pause()
    {
        Screen(false);Header("Пауза","Маршрут приостановлен");
        Button(screen,"ПРОДОЛЖИТЬ",0,95,480,76,flow.Resume,true);
        Button(screen,"ПОВТОР ЧЕКПОИНТА",0,-0,480,76,()=>flow.Respawn("Повтор чекпоинта",!flow.Training));
        Button(screen,"НАЧАТЬ ЗАНОВО",0,-95,480,76,flow.Retry);
        Button(screen,"В МЕНЮ",0,-190,480,76,flow.Menu);
    }
    public void Result()
    {
        Screen(false);Header("Маршрут завершён",flow.Data.district+"  •  Маяк активирован");
        TextAt(screen,LevelTimer.Rank(flow.Timer.Total,flow.Data.targetSeconds),0,100,260,175,140,cyan,TextAnchor.MiddleCenter);
        TextAt(screen,$"Время   {LevelTimer.Format(flow.Timer.Total)}      Штраф   +{flow.Timer.Penalty} с",0,-30,1100,60,35,Color.white,TextAnchor.MiddleCenter);
        TextAt(screen,$"Жетоны {flow.Tokens}/3     Респауны {flow.Falls}     Рекорд {(ResultManager.Best(flow.Index)>0?LevelTimer.Format(ResultManager.Best(flow.Index)):"—")}",0,-100,1300,60,27,muted,TextAnchor.MiddleCenter);
        Button(screen,flow.Index==3?"ИТОГ МАРШРУТА":"СЛЕДУЮЩИЙ РАЙОН",0,-228,490,74,flow.Next,true);
        Button(screen,"ПОВТОР", -145,-320,270,66,flow.Retry);Button(screen,"В МЕНЮ",145,-320,270,66,flow.Menu);
    }
    public void Summary()
    {
        Screen(false);bool all=ResultManager.Completed.All(x=>x);float total=ResultManager.RunTimes.Sum();
        Header(all?"Сигнал восстановлен":"Маяк активирован",all?"Все четыре района пройдены":"Результаты текущей серии");
        for(int i=0;i<4;i++)TextAt(screen,$"0{i+1}     {LevelData.Names[i]}     {(ResultManager.Completed[i]?LevelTimer.Format(ResultManager.RunTimes[i]):"—")}     Жетоны {ResultManager.RunTokens[i]}/3",0,143-i*69,1300,64,27,Color.white,TextAnchor.MiddleCenter);
        TextAt(screen,$"ИТОГО {LevelTimer.Format(total)}     {(all?"РАНГ "+LevelTimer.Rank(total,1200):"")}     ЖЕТОНЫ {ResultManager.RunTokens.Sum()}/12",0,-167,1450,85,35,cyan,TextAnchor.MiddleCenter);
        Button(screen,"В МЕНЮ / ВЫБОР УРОВНЯ",0,-310,520,75,flow.Menu,true);
    }
}
