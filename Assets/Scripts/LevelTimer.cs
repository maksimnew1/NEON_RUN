using UnityEngine;
public class LevelTimer
{
    public float Elapsed {get;private set;}
    public int Penalty {get;private set;}
    public float Total=>Elapsed+Penalty;
    public void Tick(float dt){Elapsed+=dt;}
    public void AddPenalty(){Penalty+=5;}
    public static string Format(float t){int s=Mathf.FloorToInt(Mathf.Max(0,t));return $"{s/60:00}:{s%60:00}";}
    public static string Rank(float seconds,float target){float ratio=seconds/target;return ratio<=.9f?"S":ratio<=1?"A":ratio<=1.15f?"B":"C";}
}
