#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace OffsetLab.Tide.Tests
{
    public sealed partial class RouteTests
    {
        private static GameControls Pad(Gamepad gamepad,GamepadState state)
        {
            InputSystem.QueueStateEvent(gamepad,state);
            InputSystem.Update();
            return GameControls.Read(0.1f,1f/60f);
        }

        private static GameControls Keys(Keyboard keys,params Key[] pressed)
        {
            InputSystem.QueueStateEvent(keys,new KeyboardState(pressed));
            InputSystem.Update();
            return GameControls.Read(0.1f,1f/60f);
        }

        [UnityTest]
        public IEnumerator ArrowKeysShareMovementWithWasd()
        {
            yield return Open(0);
            var devices=new InputTestFixture();
            devices.Setup();
            Keyboard k=InputSystem.AddDevice<Keyboard>();
            try
            {
                Assert.AreEqual(Vector2.up,Keys(k,Key.UpArrow).movement);
                Assert.AreEqual(Vector2.down,Keys(k,Key.DownArrow).movement);
                Assert.AreEqual(Vector2.right,Keys(k,Key.RightArrow).movement);
                Assert.AreEqual(Vector2.left,Keys(k,Key.LeftArrow).movement);
                Assert.AreEqual(Vector2.zero,Keys(k,Key.LeftArrow,Key.D).movement);
                Assert.AreEqual(1f,Keys(k,Key.UpArrow,Key.W,Key.D).movement.magnitude,0.0001f);
                room.motor.ApplyControls(Keys(k,Key.UpArrow));
                float z=body.position.z;
                yield return Tick(20);
                Assert.Greater(body.position.z,z+1f);
                room.motor.ApplyControls(Keys(k));
                yield return Tick(12);
                Assert.Less(Mathf.Abs(body.linearVelocity.z),0.05f);
            }
            finally { devices.TearDown(); }
        }

        [UnityTest]
        public IEnumerator XboxTriggersSticksAndButtonMapping()
        {
            yield return Open(0);
            var devices=new InputTestFixture();
            devices.Setup();
            Gamepad g=InputSystem.AddDevice<Gamepad>();
            try
            {
                Pad(g,new GamepadState());
                yield return null;
                var shot=new GamepadState{leftTrigger=1, leftStick=Vector2.up};
                GameControls frame=Pad(g,shot);
                Assert.IsTrue(frame.blue && !frame.orange && GameControls.UsingPad);
                room.motor.ApplyControls(frame);
                Assert.IsTrue(Pair.Paired);
                yield return Tick(18);
                Assert.Greater(body.position.z,-2.55f);
                Assert.IsFalse(Pad(g,shot).blue,"Holding a trigger should not keep placing gates.");
                Pad(g,new GamepadState());
                GameControls look=Pad(g,new GamepadState { rightTrigger=1,rightStick=new Vector2(0.7f,0.5f) });
                Assert.IsTrue(look.orange && look.look.x>0 && look.look.y>0);
                room.motor.ApplyControls(look);
                yield return Tick(3);
                Assert.Greater(body.rotation.eulerAngles.y,0.3f);
                Assert.IsTrue(Pair.Paired,"The fixed orange must survive RT in Intake.");
                var other=Pad(g,new GamepadState(GamepadButton.West,GamepadButton.South,GamepadButton.North,GamepadButton.RightShoulder));
                Assert.IsTrue(other.jump && other.interact && other.hint && other.lift);
                room.motor.ApplyControls(other);
                yield return Tick(3);
                Assert.IsTrue(room.ShowHint && body.linearVelocity.y>0.5f);
                room.motor.ApplyControls(Pad(g,new GamepadState(GamepadButton.East)));
                Assert.IsTrue(!Pair.Blue && Pair.Orange);
                room.motor.ApplyControls(Pad(g,new GamepadState(GamepadButton.Select)));
                yield return Tick(2);
                Assert.AreEqual(-3.7f,body.position.z,0.05f);
            }
            finally { devices.TearDown(); }
        }

        [UnityTest]
        public IEnumerator XboxMenuSelectsAChamberAndResumes()
        {
            yield return Open(0);
            var devices=new InputTestFixture();
            devices.Setup();
            Gamepad g=InputSystem.AddDevice<Gamepad>();
            try
            {
                CourseHud hud=room.GetComponent<CourseHud>();
                Pad(g,new GamepadState());
                yield return null;
                room.motor.ApplyControls(Pad(g,new GamepadState(GamepadButton.Start)));
                Assert.IsTrue(room.Paused);
                yield return null;
                hud.Navigate(Pad(g,new GamepadState(GamepadButton.East)));
                Assert.IsTrue(room.Running);
                yield return null;
                room.motor.ApplyControls(Pad(g,new GamepadState(GamepadButton.Start)));
                yield return null;
                hud.Navigate(Pad(g,new GamepadState(GamepadButton.DpadUp)));
                Assert.AreEqual(12,hud.Focus);
                yield return null;
                Pad(g,new GamepadState());
                hud.Navigate(Pad(g,new GamepadState(GamepadButton.DpadUp)));
                hud.Navigate(Pad(g,new GamepadState(GamepadButton.DpadLeft)));
                Assert.AreEqual(9,hud.Focus);
                hud.Navigate(Pad(g,new GamepadState(GamepadButton.DpadUp)));
                Assert.AreEqual(6,hud.Focus);
                hud.Navigate(Pad(g,new GamepadState(GamepadButton.South)));
                Assert.IsTrue(room.Leaving);
                float deadline=Time.realtimeSinceStartup+15;
                while(room && Time.realtimeSinceStartup<deadline) yield return null;
                Assert.AreEqual(Route.PathFor(6),UnityEngine.SceneManagement.SceneManager.GetActiveScene().path);
            }
            finally { devices.TearDown(); }
        }
    }
}
#endif
