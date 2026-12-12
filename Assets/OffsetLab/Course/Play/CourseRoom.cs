using UnityEngine;

namespace OffsetLab.Tide
{
    [DefaultExecutionOrder(70)]
    public sealed class CourseRoom : MonoBehaviour
    {
        public int number;
        public string objective;
        public string[] steps = new string[0];
        [TextArea] public string hint;
        public ChamberManager manager;
        public CourseMotor motor;
        public Transform fixedOrange, well;
        public float killY = -1.65f;
        public PressurePlate relay;
        public PassSignal receiver;
        public Departure departure;
        public bool Running => !paused && !leaving && !completed;
        public bool Leaving => leaving;
        public bool Completed => completed;
        public bool Paused => paused;
        public bool ShowHint { get; private set; }
        public string Notice { get; private set; }
        public float NoticeUntil { get; private set; }
        public float Elapsed { get; private set; }
        public float Fade { get; private set; } = 1f;
        private bool paused, leaving, completed;
        private float crossing;
        private int target;
        private bool inFlight;
        private Vector3 previousPosition;
        private Rigidbody playerBody;
        private AudioSource chime;
        private AudioClip good, wash;

        public static void Capture(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        private void Start()
        {
            playerBody = manager.player.GetComponent<Rigidbody>();
            previousPosition = playerBody.position;
            ProjectorRig.Equip(manager.player);
            chime = gameObject.AddComponent<AudioSource>();
            chime.spatialBlend = 0;
            good = MakeSound(false);
            wash = MakeSound(true);
            manager.solvedChanged.AddListener(Solved);
            manager.player.portals.placementResult.AddListener(OnPlace);
            if (!Application.isBatchMode) Capture(true);
            Seed();
        }

        private static AudioClip MakeSound(bool air)
        {
            const int rate = 24000;
            float[] data = new float[rate];
            System.Random rng = new System.Random(32);
            float noise = 0;
            for (int i = 0; i < data.Length; i++)
            {
                float t = i / (float)rate;
                noise = 0.93f * noise + 0.07f * (float)(rng.NextDouble() * 2 - 1);
                float x = t * Mathf.PI * 2;
                float chord = 0.11f * Mathf.Sin(x * 392f) +
                    0.07f * Mathf.Sin(x * 588f) + 0.06f * Mathf.Sin(x * 784f);
                data[i] = air ? noise * Mathf.Sin(t * Mathf.PI) * 1.55f :
                    chord * Mathf.Min(t * 50f, 1f) * (1f - t) * (1f - t);
            }
            AudioClip clip = AudioClip.Create(air ? "Crossing" : "Ready", rate, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private void OnDestroy()
        {
            if (paused || completed) Time.timeScale = 1f;
            if (good) Destroy(good);
            if (wash) Destroy(wash);
            if (!Application.isBatchMode) Capture(false);
        }

        private void OnPlace(bool accepted)
        {
            if (!accepted) Toast("Choose a white enamel panel");
        }

        private void Solved(bool open)
        {
            if (open && chime)
            {
                chime.PlayOneShot(good);
                Toast("Exit released");
            }
        }

        public void Toast(string text)
        {
            Notice = text;
            NoticeUntil = Time.time + 1.45f;
        }

        private void Seed()
        {
            if (fixedOrange)
                manager.player.portals.TryPlace(Channel.Orange, new Ray(
                    fixedOrange.position - Vector3.up * 0.38f + fixedOrange.forward * 0.6f, -fixedOrange.forward));
        }

        public void ClearLinks()
        {
            manager.player.portals.Clear();
            Seed();
        }

        public bool IsOutlet(Transform face) => well && face.position.y>7f && Mathf.Abs(face.position.z-well.position.z)<1f;

        public void ToggleHint() => ShowHint = !ShowHint;

        public void Restart()
        {
            if (leaving) return;
            completed = false;
            Pause(false);
            motor.StopInput();
            manager.ResetChamber();
            previousPosition = playerBody.position;
            inFlight = false;
            NoticeUntil = 0;
            Physics.SyncTransforms();
            Seed();
            Fade = 0.75f;
        }

        public void Pause(bool status)
        {
            paused = status;
            pauseFrame = Time.frameCount;
            motor.StopInput();
            Time.timeScale = paused ? 0 : 1;
            if (!Application.isBatchMode) Capture(!paused);
        }

        public void Board()
        {
            if (!Running || !manager.IsSolved || !manager.exitDoor.IsFullyOpen) return;
            Travel(number + 1);
        }

        public void Travel(int index)
        {
            if (leaving) return;
            target = index;
            crossing = 0;
            paused = completed = false;
            Time.timeScale = 1;
            leaving = true;
            motor.StopInput();
            playerBody.linearVelocity = Vector3.zero;
            chime.PlayOneShot(wash);
        }

        private void FixedUpdate()
        {
            if (!Running || !playerBody) return;
            Vector3 now = playerBody.position;
            if ((now - previousPosition).sqrMagnitude > 7f)
            {
                chime.PlayOneShot(wash);
                Vector3 v = playerBody.linearVelocity;
                if (Mathf.Abs(v.x) > 7f)
                {
                    motor.FaceFlight(Mathf.Sign(v.x) * Vector3.right);
                    inFlight = true;
                }
            }
            if (well && !inFlight && now.y < 1.2f && Mathf.Abs(now.z - well.position.z) < 2.4f &&
                Mathf.Abs(now.x - well.position.x) < 2.4f && Mathf.Abs(playerBody.linearVelocity.y) < 0.2f)
            {
                Restart();
                Toast("Pair the drop tile with the upper white panel");
                return;
            }
            previousPosition = now;
        }

        private void Update()
        {
            if (leaving)
            {
                crossing += Time.unscaledDeltaTime;
                Fade = Mathf.Clamp01(crossing / 0.55f);
                if (crossing >= 0.68f)
                {
                    if (target >= Route.Titles.Length)
                    {
                        completed = true;
                        leaving = false;
                        Time.timeScale = 0;
                        if (!Application.isBatchMode) Capture(false);
                    }
                    else
                    {
                        enabled = false;
                        Route.Load(target);
                    }
                }
                return;
            }
            if (completed) return;
            if (paused) return;
            Fade = Mathf.MoveTowards(Fade, 0, Time.unscaledDeltaTime * 2);
            Elapsed += Time.deltaTime;
        }

        private int pauseFrame;
        public bool MenuReady => completed || (paused && pauseFrame!=Time.frameCount);
    }
}
