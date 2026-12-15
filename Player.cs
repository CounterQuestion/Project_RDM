using Jitter2;
using Jitter2.Collision.Shapes;
using Jitter2.Dynamics;
using Jitter2.LinearMath;
using Raylib_cs;
using System.Numerics;
using System;
using System.Collections.Generic;
using System.Text;
using System.Numerics;
namespace Project_RDM
{
    internal class Player
    {
        public static Camera3D playercamera = new Camera3D();

        private int ChoiseFOV = 90; // Выбранный Игроком FOV

        private Vector3 capsuleBottom = new Vector3(0.0f, 16.0f, 0.0f);
        private Vector3 oldPos = new Vector3(0.0f, 0.0f, 0.0f);
        private Vector3 newPos = new Vector3(0.0f, 0.0f, 0.0f);
        private RigidBody playerCol = Program.gameworld.CreateRigidBody();

        private float playerSpeed = 7.0f;

        public Player() // хуй знает чо сюда писать
        {
            playerCol.AddShape(new CapsuleShape(16.0f, 40.0f));
            playerCol.Position = new JVector(0.0f, 36.0f, 0.0f);
            playerCol.SetMassInertia(new JSymmetricMatrix(), 1.0f / 80.0f, setAsInverse: true);

            playercamera.Position = new Vector3(0.0f, 48.0f, 0.0f);
            playercamera.Target = new Vector3(0.0f, 48.0f, 1.0f);
            playercamera.Up = new Vector3(0.0f, 1.0f, 0.0f);
            playercamera.FovY = ChoiseFOV;
            playercamera.Projection = CameraProjection.Perspective;
        }
        public void Draw() // отрисовОЧКА
        {
            Raylib.DrawCapsule(capsuleBottom, capsuleBottom + new Vector3(0.0f, 56.0f, 0.0f), 16.0f, 16, 8, Color.White);
        }
        public void Physics() // физика и коллизия
        {
            capsuleBottom = new Vector3(playerCol.Position.X, playerCol.Position.Y - 20.0f, playerCol.Position.Z); // Чтобы капсыла была где колайдер
            newPos = capsuleBottom - oldPos;

            playercamera.Position += newPos; // Возврат положения
            playercamera.Target += newPos; // Возврат таргета

            oldPos = capsuleBottom;
            newPos = Vector3.Zero;
        }
        public void InputUpdate() // эээ инпуты
        {
            if(MainController.whatCamera == false)
            {
                MainController.activeCamera = playercamera;
                if (Raylib.IsKeyDown(KeyboardKey.R))
                {
                    playerCol.Position = new JVector(0.0f, 1200.0f, 0.0f);
                }
            }
        }
    }
}
