using UnityEngine;
public class CheckpointManager
{
    public Vector3 Position {get; private set;}
    public Quaternion Rotation {get; private set;}
    public int Current {get; private set;}
    public void Start(Vector3 p,Quaternion r){Position=p;Rotation=r;Current=0;}
    public bool Save(int number,Vector3 p,Quaternion r)
    {if(number!=Current+1)return false;Current=number;Position=p;Rotation=r;return true;}
}
