using UnityEngine;

public class RouteInteract : MonoBehaviour
{
    public enum Kind {Finish,Zip,Terminal}
    public Kind kind; public Vector3 destination;
    public string Prompt=>kind==Kind.Finish?"E — активировать маяк":kind==Kind.Zip?"E — использовать трос":"E — активировать терминал";
}
