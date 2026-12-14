using Raylib_cs;
using Jitter2;
using System.Numerics;
using Jitter2.LinearMath;
using Jitter2.Dynamics;
using Jitter2.Collision.Shapes;

namespace Project_RDM
{
    internal class Level_test
    {
        public void Draw()
        {
            Raylib.ClearBackground(Color.DarkBlue);
            Raylib.DrawGrid(32, 32.0f);
        }
        public void Colision()
        {
            RigidBody floorBody = Program.gameworld.CreateRigidBody();
            floorBody.AddShape(new BoxShape(1000.0f, 10.0f, 1000.0f));
            floorBody.Position = new JVector(0.0f, -5.0f, 0.0f);
            floorBody.MotionType = MotionType.Static;
        }
    }
}
