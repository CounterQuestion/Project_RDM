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

        private float ChoiseSens = 0.2f; // "Матушка пресвятая Богородица! Сама слети, нет - дак посыльников пошли: сынка, как соколка, а девушку, как ластушку”. Водушки зачерпнуть, правым коленом на порог ступить, проговорить это и выпить так, чтобы за пазуху текло.

        private int ChoiseFOV = 90; // Выбранный FOV игроком

        private Vector3 capsuleBottom = new Vector3(0.0f, 1.6f, 0.0f);
        private Vector3 oldPos = new Vector3(0.0f, 0.0f, 0.0f);
        private Vector3 newPos = new Vector3(0.0f, 0.0f, 0.0f);
        private RigidBody playerCol = Program.gameworld.CreateRigidBody();

        private const float playerFriction = 0.0f;

        private float playerSpeed = 7.0f;

        public Player() // хуй знает чо сюда писать (вынести в класс)
        {
            playerCol.AddShape(new CapsuleShape(1.6f, 4.0f));
            playerCol.Position = new JVector(0.0f, 3.6f, 0.0f);
            playerCol.SetMassInertia(new JSymmetricMatrix(), 1.0f / 80.0f, setAsInverse: true);

            playercamera.Position = new Vector3(0.0f, 4.8f, 0.0f);
            playercamera.Target = new Vector3(0.0f, 4.8f, 1.0f);
            playercamera.Up = new Vector3(0.0f, 1.0f, 0.0f);
            playercamera.FovY = ChoiseFOV;
            playercamera.Projection = CameraProjection.Perspective;
        }
        public void Draw() // отрисовОЧКА
        {
            Raylib.DrawCapsule(capsuleBottom, capsuleBottom + new Vector3(0.0f, 5.6f, 0.0f), 1.6f, 16, 8, Color.White);
        }
        public void Physics() // хуйня с движением и поворотом хуйни
        {
            capsuleBottom = new Vector3(playerCol.Position.X, playerCol.Position.Y - 2.0f, playerCol.Position.Z);

            newPos = capsuleBottom - oldPos;
            playercamera.Position += newPos;
            playercamera.Target += newPos;

            oldPos = capsuleBottom;
            newPos = Vector3.Zero;
        }
        public void InputUpdate() // эээ инпуты
        {
            Vector3 mov = Vector3.Zero;
            Vector3 rot = Vector3.Zero;
            Vector2 mouseinput = Raylib.GetMouseDelta();

            if (MainController.whatCamera == false)
            {
                MainController.activeCamera = playercamera;

                Raylib.UpdateCameraPro(ref playercamera, Vector3.Zero, rot = new Vector3(mouseinput.X * ChoiseSens, mouseinput.Y * ChoiseSens, 0.0f), 0.0f);

                if (Raylib.IsKeyDown(KeyboardKey.R))
                {
                    playerCol.Position = new JVector(0.0f, 100.0f, 0.0f);
                }
                if (Raylib.IsKeyDown(KeyboardKey.Up))
                {
                    playerSpeed += 0.5f;
                }
                if (Raylib.IsKeyDown(KeyboardKey.Down))
                {
                    playerSpeed -= 0.5f;
                }
                if (Raylib.IsKeyPressed(KeyboardKey.Right))
                {
                    ChoiseSens += 0.05f;
                }
                if (Raylib.IsKeyPressed(KeyboardKey.Left))
                {
                    ChoiseSens -= 0.05f;
                }

                ChoiseSens = Math.Clamp(ChoiseSens, 0.01f, 5.0f); // Я долбаёб

                playerSpeed = Math.Clamp(playerSpeed, 1.0f, 10.0f);

                Raylib.UpdateCameraPro(ref playercamera, mov, rot, 0.0f);
            }
        }
    }
}
