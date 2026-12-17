using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerController : MonoBehaviour
{
    public ParkourMotor motor;
    public CameraFollow orbit;
    public LevelFlowManager flow;
    public static Vector2 MoveInput()
    {
#if ENABLE_INPUT_SYSTEM
        var k = Keyboard.current;
        if(k == null) return Vector2.zero;
        return Vector2.ClampMagnitude(new Vector2((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0)),1);
#else
        return Vector2.ClampMagnitude(new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical")),1);
#endif
    }
    public static Vector2 LookInput()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current == null ? Vector2.zero : Mouse.current.delta.ReadValue() * .11f;
#else
        return new Vector2(Input.GetAxis("Mouse X"),Input.GetAxis("Mouse Y")) * 3f;
#endif
    }
    public static bool Press(string key)
    {
#if ENABLE_INPUT_SYSTEM
        var k=Keyboard.current; if(k==null) return false;
        switch(key) {case "jump":return k.spaceKey.wasPressedThisFrame; case "dash":return k.leftShiftKey.wasPressedThisFrame;
        case "slide":return k.leftCtrlKey.wasPressedThisFrame; case "interact":return k.eKey.wasPressedThisFrame;
        case "pause":return k.escapeKey.wasPressedThisFrame; case "reset":return k.rKey.wasPressedThisFrame;}
        return false;
#else
        switch(key) {case "jump":return Input.GetKeyDown(KeyCode.Space); case "dash":return Input.GetKeyDown(KeyCode.LeftShift);
        case "slide":return Input.GetKeyDown(KeyCode.LeftControl); case "interact":return Input.GetKeyDown(KeyCode.E);
        case "pause":return Input.GetKeyDown(KeyCode.Escape); case "reset":return Input.GetKeyDown(KeyCode.R);}
        return false;
#endif
    }
    void Update()
    {
        if (!flow.Playing) return;
        orbit.Look(LookInput());
        motor.Tick(MoveInput(), orbit.FlatRotation, Press("jump"), Press("slide"), Press("dash"));
        if (Press("interact")) flow.Interact();
        if (Press("reset") && flow.Training) flow.Respawn("Повтор участка",false);
    }
}
