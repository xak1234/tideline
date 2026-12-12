using UnityEngine;

namespace OffsetLab.Tide
{
    [DefaultExecutionOrder(65)]
    [RequireComponent(typeof(CourseRoom))]
    public sealed class CourseHud : MonoBehaviour
    {
        private static readonly Color Mint = new Color32(108, 242, 206, 255);
        private static readonly Color Ink = new Color32(8, 24, 35, 224);
        private static readonly Color Warm = new Color32(255, 187, 99, 255);
        private static readonly Color Muted = new Color32(183, 209, 218, 255);
        private GUIStyle type;
        private CourseRoom room;
        private float width;
        private void Awake() => room = GetComponent<CourseRoom>();

        private static void Fill(float x, float y, float w, float h, Color tint)
        {
            GUI.color = tint;
            GUI.DrawTexture(new Rect(x,y,w,h), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        private void Text(float x, float y, float w, float h, string value, int size,
            Color colour, bool bold = false, bool center = false)
        {
            type.fontSize = size;
            type.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            type.alignment = center ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
            type.normal.textColor = colour;
            GUI.Label(new Rect(x,y,w,h), value, type);
        }

        private const int Speed=12, Resume=13, Bench=14, Quit=15;
        private int focus=Resume;
        public int Focus => focus;

        private void Update()
        {
            if(!room.MenuReady || Application.isBatchMode) return;
            Navigate(GameControls.Read(GameControls.MouseSensitivity,Time.unscaledDeltaTime));
        }

        public void Navigate(GameControls f)
        {
            if(!room.MenuReady) return;
            if (f.back || f.menu)
            {
                if (room.Completed) focus=Resume;
                else { room.Pause(false); focus=Resume; }
                return;
            }
            int dx=f.navigate.x, dy=f.navigate.y;
            if (dy!=0)
            {
                if(focus<Speed)
                    focus=dy>0 ? (focus<3 ? Quit : focus-3) : (focus>=9 ? Speed : focus+3);
                else if(focus==Speed) focus=dy>0 ? 10 : Resume;
                else if(focus==Quit) focus=dy>0 ? Resume : 1;
                else focus=dy>0 ? Speed : Quit;
            }
            else if (dx!=0)
            {
                if(focus<Speed) focus=focus/3*3+(focus%3+dx+3)%3;
                else if(focus==Speed)
                {
                    if(GameControls.UsingPad) GameControls.StickDegrees=Mathf.Clamp(GameControls.StickDegrees+dx*15,60,300);
                    else GameControls.MouseSensitivity=Mathf.Clamp(GameControls.MouseSensitivity+dx*0.01f,0.035f,0.25f);
                }
                else if(focus==Resume || focus==Bench) focus=focus==Resume ? Bench : Resume;
            }
            if(f.accept) Activate(focus);
        }

        private void Activate(int index)
        {
            if (!room.MenuReady) return;
            focus=Resume;
            if (index<Speed) room.Travel(index);
            else if(index==Resume)
            {
                if(room.Completed) room.Travel(0);
                else room.Pause(false);
            }
            else if(index==Bench) room.Travel(-1);
            else if(index==Quit)
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying=false;
#else
                Application.Quit();
#endif
            }
        }

        private void Action(int id,float x,float y,float w,string name)
        {
            Rect r=new Rect(x,y,w,42);
            bool highlight = id==focus || (!GameControls.UsingPad && r.Contains(Event.current.mousePosition));
            Fill(x,y,w,42,highlight ? Mint : new Color32(31,61,75,255));
            Text(x+12,y,w-20,42,name,16,highlight ? Ink : Color.white,true);
            if(GUI.Button(r,GUIContent.none,GUIStyle.none)) Activate(id);
        }

        private void Menu()
        {
            Fill(0,0,width,Screen.height*width/Screen.width,new Color32(4,15,25,215));
            float x=(width-656)*0.5f;
            Fill(x,60,656,690,Ink);
            Fill(x,60,656,4,Mint);
            x+=34;
            Text(x,83,570,30,"OFFSET LAB      /      TIDELINE",15,Mint,true);
            Text(x,122,570,50,room.Completed ? "Route complete" : "Route paused",36,Color.white,true);
            Text(x,178,570,30,"Select a chamber to play it from the start.",17,Muted);
            for(int i=0;i<Route.Titles.Length;i++)
                Action(i,x+i%3*198,224+i/3*52,190,$"{i:00}    {Route.Titles[i]}");
            bool pad=GameControls.UsingPad;
            Text(x,443,570,26,pad ? "Right stick sensitivity" : "Mouse sensitivity",16,focus==Speed ? Mint : Muted,true);
            if(focus==Speed) Fill(x-10,444,4,45,Mint);
            Rect rail=new Rect(x,477,586,22);
            if(pad) GameControls.StickDegrees=GUI.HorizontalSlider(rail,GameControls.StickDegrees,60,300);
            else GameControls.MouseSensitivity=GUI.HorizontalSlider(rail,GameControls.MouseSensitivity,0.035f,0.25f);
            Action(Resume,x,522,289,room.Completed ? "Play again" : "Resume");
            Action(Bench,x+297,522,289,"Equipment bench");
            Action(Quit,x,576,586,"End session");
            Text(x,648,589,28,pad ? "D-pad  Navigate or adjust look speed        A  Select        B  Back"
                : "Arrow keys  Navigate        Enter  Select        Esc  Back",15,Mint);
            Text(x,679,589,29,pad ? "LT / RT  Gates      X  Carry      A  Jump      B  Clear      Y  Hint      View  Reset"
                : "WASD / Arrows  Move      E  Carry      Space  Jump      C  Clear      H  Hint      R  Reset",14,Muted);
        }

        private void OnGUI()
        {
            if (!room || Screen.height < 1) return;
            if (type == null) type = new GUIStyle(GUI.skin.label) { wordWrap = true };
            Matrix4x4 before = GUI.matrix;
            Color old = GUI.color;
            float scale = Mathf.Min(Screen.height / 810f, Screen.width / 1100f);
            width = Screen.width / scale;
            float height = Screen.height / scale;
            GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
            if (room.Paused || room.Completed)
            {
                Menu();
                GUI.matrix = before;
                GUI.color = old;
                return;
            }
            float x = width * 0.5f, y = height * 0.5f;
            ChamberManager m = room.manager;
            PortalPair pair = m.player.portals;
            Fill(25,25,426,85,Ink);
            Fill(25,25,4,85,Mint);
            Text(44,30,67,49,$"{room.number:00}",33,Mint,true);
            Text(108,33,325,36,Route.Titles[room.number].ToUpperInvariant(),19,Color.white,true);
            Text(45,66,394,36,m.IsSolved ? "Walk through the green exit to continue." :
                room.number==0 && GameControls.UsingPad ? "LT on the white tile. Walk into blue." : room.objective,15,Muted);
            if (room.steps != null && room.steps.Length > 0)
            {
                float slot = 430f / room.steps.Length;
                for (int i=0; i<room.steps.Length; i++)
                {
                    bool ready = i < m.required.Length && m.required[i] && m.required[i].IsActive;
                    float left = 25 + i * slot;
                    Fill(left,114,slot-4,32,Ink);
                    Fill(left,114,4,32,ready ? Mint : Warm);
                    Text(left+12,114,slot-18,32,(ready ? "+  " : "-  ")+room.steps[i],13,
                        ready ? Mint : Color.white,true);
                }
            }
            Fill(width-222,25,197,48,Ink);
            Fill(width-205,42,13,13,m.IsSolved ? Mint : Warm);
            Text(width-182,25,144,48,m.IsSolved ? "EXIT   /   OPEN" : "EXIT   /   LOCKED",15,Color.white,true);
            Fill(x-3,y-3,6,6,Ink);
            Fill(x-2,y-2,4,4,room.motor.AimingAtPanel ? Mint : Color.white);
            Fill(x-16,y-6,4,12,pair.Blue ? (Color)new Color32(40,169,255,255) : Muted);
            Fill(x+12,y-6,4,12,pair.Orange ? (Color)new Color32(255,123,28,255) : Muted);
            string use = GameControls.UsingPad ? "X" : "E";
            string tip = Time.time < room.NoticeUntil ? room.Notice :
                m.player.Held ? use+"    /    Drop cargo" : room.motor.AimingAtCube ? use+"    /    Pick up cargo" : "";
            if (tip.Length > 0)
            {
                float span = Mathf.Max(206,tip.Length*8.6f+28);
                Fill(x-span/2,y+42,span,35,Ink);
                Text(x-span/2,y+42,span,35,tip,15,Color.white,true,true);
            }
            if (room.ShowHint)
            {
                Fill(x-335,height-166,670,92,Ink);
                Text(x-315,height-156,620,21,"ROUTE NOTE",14,Warm,true);
                Text(x-315,height-135,630,54,GameControls.UsingPad ? room.hint.Replace("press E","press X").Replace("click once","press LT") : room.hint,16,Color.white);
            }
            string controls=GameControls.UsingPad
                ? "LS Move    RS Look    LT / RT Gates    A Jump    X Carry    B Clear    Y Hint    View Reset    Menu Pause"
                : "WASD / Arrows Move    Space Jump    L / R Gates    E Carry    C Clear    R Reset    H Hint    Esc Menu";
            if(Cursor.lockState!=CursorLockMode.Locked) controls="Click or move a stick to resume";
            if (room.Elapsed < 12 || room.ShowHint || Cursor.lockState != CursorLockMode.Locked)
            {
                Fill(x-393,height-57,786,36,Ink);
                Text(x-393,height-57,786,36,controls,14,Color.white,false,true);
            }
            else
            {
                Fill(25,height-58,105,33,Ink);
                Text(25,height-58,105,33,GameControls.UsingPad ? "Y   /   HINT" : "H   /   HINT",14,Muted,true,true);
            }
            if (room.Fade > 0) Fill(0,0,width,height,new Color(0.035f,0.085f,0.12f,room.Fade));
            GUI.color = old;
            GUI.matrix = before;
        }
    }
}
