using UnityEngine;
public static class ResultManager
{
    public static bool Training;
    public static bool Campaign;
    public static float[] RunTimes=new float[4];
    public static int[] RunTokens=new int[4],RunFalls=new int[4];
    public static bool[] Completed=new bool[4];
    public static void Begin(){RunTimes=new float[4];RunTokens=new int[4];RunFalls=new int[4];Completed=new bool[4];Campaign=true;}
    public static float Best(int i)=>PlayerPrefs.GetFloat("Best_"+i,0);
    public static int BestTokens(int i)=>PlayerPrefs.GetInt("Tokens_"+i,0);
    public static void Save(int i,float time,int tokens,int falls)
    {
        RunTimes[i]=time;RunTokens[i]=tokens;RunFalls[i]=falls;Completed[i]=true;
        if(!Training){if(Best(i)==0||time<Best(i))PlayerPrefs.SetFloat("Best_"+i,time);PlayerPrefs.SetInt("Tokens_"+i,Mathf.Max(BestTokens(i),tokens));PlayerPrefs.Save();}
    }
}
