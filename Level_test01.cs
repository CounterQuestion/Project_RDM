using Raylib_cs;
using Jitter2;
using System.Numerics;
using Jitter2.LinearMath;
using Jitter2.Dynamics;
using Jitter2.Collision.Shapes;

namespace Project_RDM
{
    internal class Level_test01
    {
        public void Draw()
        {
            Raylib.DrawCube(Vector3.Zero, 10.0f, 10.0f, 10.0f, Color.White);
        }

    }
}
