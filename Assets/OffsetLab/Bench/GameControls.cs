using UnityEngine;
using UnityEngine.InputSystem;

namespace OffsetLab
{
    // Both the equipment bench and the numbered rooms read this mapping every frame.
    public struct GameControls
    {
        public Vector2 movement, look;
        public bool jump, interact, clear, blue, orange, hint, reset, menu, lift;
        public bool accept, back, padActive;
        public Vector2Int navigate;
        public static bool UsingPad { get; private set; }
        public static float StickDegrees { get; set; } = 165f;
        public static float MouseSensitivity { get; set; } = 0.103f;

        private static int Axis(bool positive, bool negative) =>
            (positive ? 1 : 0) - (negative ? 1 : 0);

        public static GameControls Read(float sensitivity, float seconds)
        {
            var f=new GameControls();
            Keyboard k=Keyboard.current;
            Mouse m=Mouse.current;
            Gamepad g=Gamepad.current;
            if(k!=null)
            {
                f.movement=new Vector2(
                    Axis(k.dKey.isPressed || k.rightArrowKey.isPressed,k.aKey.isPressed || k.leftArrowKey.isPressed),
                    Axis(k.wKey.isPressed || k.upArrowKey.isPressed,k.sKey.isPressed || k.downArrowKey.isPressed));
                f.navigate=new Vector2Int(
                    Axis(k.rightArrowKey.wasPressedThisFrame,k.leftArrowKey.wasPressedThisFrame),
                    Axis(k.upArrowKey.wasPressedThisFrame,k.downArrowKey.wasPressedThisFrame));
                f.jump=k.spaceKey.wasPressedThisFrame;
                f.interact=k.eKey.wasPressedThisFrame;
                f.clear=k.cKey.wasPressedThisFrame;
                f.hint=k.hKey.wasPressedThisFrame;
                f.reset=k.rKey.wasPressedThisFrame;
                f.menu=k.escapeKey.wasPressedThisFrame;
                f.lift=k.lKey.wasPressedThisFrame;
                f.accept=k.enterKey.wasPressedThisFrame;
            }
            if(m!=null)
            {
                f.look=m.delta.ReadValue()*sensitivity;
                f.blue=m.leftButton.wasPressedThisFrame;
                f.orange=m.rightButton.wasPressedThisFrame;
            }
            if (g==null || f.movement.sqrMagnitude>0 || f.look.sqrMagnitude>0.001f || f.jump ||
                f.interact || f.menu || f.hint || f.reset || f.clear || f.lift || f.blue || f.orange || f.accept)
                UsingPad=false;
            if(g!=null)
            {
                // Stick controls already apply the Input System radial dead zone.
                Vector2 left=g.leftStick.ReadValue();
                Vector2 right=g.rightStick.ReadValue();
                bool a=g.buttonSouth.wasPressedThisFrame, b=g.buttonEast.wasPressedThisFrame;
                bool x=g.buttonWest.wasPressedThisFrame, y=g.buttonNorth.wasPressedThisFrame;
                bool lt=g.leftTrigger.wasPressedThisFrame, rt=g.rightTrigger.wasPressedThisFrame;
                bool start=g.startButton.wasPressedThisFrame, select=g.selectButton.wasPressedThisFrame;
                bool rb=g.rightShoulder.wasPressedThisFrame;
                Vector2Int dpad=new Vector2Int(
                    Axis(g.dpad.right.wasPressedThisFrame,g.dpad.left.wasPressedThisFrame),
                    Axis(g.dpad.up.wasPressedThisFrame,g.dpad.down.wasPressedThisFrame));
                f.padActive=left.sqrMagnitude>0.001f || right.sqrMagnitude>0.001f || a || b || x ||
                    y || lt || rt || start || select || rb || dpad!=Vector2Int.zero;
                if(f.padActive) UsingPad=true;
                if(left.sqrMagnitude>0.001f) f.movement+=left;
                if(right.sqrMagnitude>0.001f)
                    f.look+=right*((0.3f+0.7f*right.magnitude)*StickDegrees*Mathf.Min(seconds,0.1f));
                if (dpad!=Vector2Int.zero) f.navigate=dpad;
                f.jump|=a; f.accept|=a;
                f.clear|=b; f.back=b;
                f.interact|=x; f.hint|=y;
                f.blue|=lt; f.orange|=rt;
                f.menu|=start; f.reset|=select; f.lift|=rb;
            }
            f.movement=Vector2.ClampMagnitude(f.movement,1f);
            return f;
        }
    }
}
