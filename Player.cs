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
        }
        public void Draw() // отрисовОЧКА
        {
            Raylib.DrawCapsule(capsuleBottom, capsuleBottom + new Vector3(0.0f, 56.0f, 0.0f), 16.0f, 16, 8, Color.White);
        }
        public void Physics() // физика и коллизия
        {
            capsuleBottom = new Vector3(playerCol.Position.X, playerCol.Position.Y - 20.0f, playerCol.Position.Z);
            newPos = capsuleBottom - oldPos;

            oldPos = Vector3.Zero;
        }
        public void InputUpdate() // эээ инпуты
        {
            if(Raylib.IsKeyDown(KeyboardKey.R))
            {
                playerCol.Position = new JVector(0.0f, 1200.0f, 0.0f);
            }
        }
    }
}
