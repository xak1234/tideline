#if UNITY_EDITOR_WIN
using System.Collections;
using System.Runtime.InteropServices;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.InputSystem.XInput;
using UnityEngine.TestTools;

namespace OffsetLab.Tide.Tests
{
    public sealed partial class RouteTests
    {
        // One complete XINPUT_GAMEPAD report per sample. The four axes are
        // signed shorts, the triggers are bytes, and X is bit 14 of wButtons.
        [StructLayout(LayoutKind.Explicit, Size = 12)]
        private struct XInputReport : IInputStateTypeInfo
        {
            public FourCC format => new FourCC('X','I','N','P');
            [FieldOffset(0)] public ushort buttons;
            [FieldOffset(2)] public byte leftTrigger;
            [FieldOffset(3)] public byte rightTrigger;
            [FieldOffset(4)] public short leftX;
            [FieldOffset(6)] public short leftY;
            [FieldOffset(8)] public short rightX;
            [FieldOffset(10)] public short rightY;
        }

        [UnityTest]
        public IEnumerator WindowsXInputTransfersCargoAndHandsOffToArrows()
        {
            yield return Open(7);
            var devices=new InputTestFixture();
            devices.Setup();
            try
            {
                XInputControllerWindows pad=InputSystem.AddDevice<XInputControllerWindows>();
                Keyboard k=InputSystem.AddDevice<Keyboard>();
                GameControls Read(XInputReport report=default)
                {
                    InputSystem.QueueStateEvent(pad,report);
                    InputSystem.Update();
                    return GameControls.Read(0.103f,1f/60f);
                }
                Read();
                yield return null;
                yield return Stand(new Vector3(0,0,-7.66f),new Vector3(-4,0,17.66f));
                actor.eye.LookAt(new Vector3(-4,5.75f,10));
                room.motor.ApplyControls(Read(new XInputReport {rightTrigger=255}));
                Assert.IsTrue(Pair.Orange && !Pair.Blue);
                Read();
                yield return Stand(new Vector3(0,0,-7.66f),Vector3.forward);
                actor.eye.LookAt(new Vector3(0,0,-1.5f));
                room.motor.ApplyControls(Read(new XInputReport {leftTrigger=255}));
                Assert.IsTrue(Pair.Paired);
                Read();
                LoadCube cube=room.manager.cubes[0];
                yield return Stand(cube.transform.position+Vector3.back*1.6f-Vector3.up*0.4f,Vector3.forward);
                actor.eye.LookAt(cube.transform);
                Assert.IsTrue(Physics.Raycast(actor.Aim,out RaycastHit hit,actor.reach,
                    Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore));
                Assert.AreSame(cube.GetComponent<Rigidbody>(),hit.rigidbody);
                var x=new XInputReport {buttons=1<<14};
                GameControls pick=Read(x);
                Assert.IsTrue(pick.interact,"First X press");
                room.motor.ApplyControls(pick);
                Assert.AreSame(cube,actor.Held);
                GameControls held=Read(x);
                Assert.IsFalse(held.interact,"Holding X should not drop the cube");
                room.motor.ApplyControls(held);
                GameControls release=Read();
                Assert.IsFalse(release.interact,"Releasing X should not drop the cube");
                room.motor.ApplyControls(release);
                Assert.IsTrue(actor.Held);
                GameControls drop=Read(x);
                Assert.IsTrue(drop.interact,"Second X press");
                room.motor.ApplyControls(drop);
                Assert.IsFalse(actor.Held,"The second X press should release the cube");
                GameControls partial=Read(new XInputReport {leftX=15073});
                Assert.That(partial.movement.x,Is.InRange(0.1f,0.8f));
                Assert.IsTrue(GameControls.UsingPad);
                InputSystem.RemoveDevice(pad);
                Assert.AreEqual(Vector2.left,Keys(k,Key.LeftArrow).movement);
                Assert.IsFalse(GameControls.UsingPad);
            }
            finally { devices.TearDown(); }
        }
    }
}
#endif
