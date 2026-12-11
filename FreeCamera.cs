using Raylib_cs;
using Jitter2;
using System.Numerics;
using Jitter2.LinearMath;
using Jitter2.Dynamics;
using Jitter2.Collision.Shapes;

namespace Project_RDM
{
    public class FreeCamera
    {
        public static Camera3D freecamera = new Camera3D();

        public FreeCamera() // один раз
        {
            freecamera.Position = new Vector3(0.0f, 0.0f, 40.0f);
            freecamera.Target = new Vector3(0.0f, 0.0f, 0.0f);
            freecamera.Up = new Vector3(0.0f, 1.0f, 0.0f);
            freecamera.FovY = 45;
            freecamera.Projection = CameraProjection.Perspective;
        }
        public void FreeCameraUpdate() // для цикла
        {
            ;
        }

    }
}
