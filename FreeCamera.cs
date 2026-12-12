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
        public static float freecameraSens = 0.1f;
        public static float freecameraSpeed = 3.0f;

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
            Vector3 mov = Vector3.Zero;
            Vector3 rot = Vector3.Zero;
            Vector2 mouseinput = Raylib.GetMouseDelta();

            if (Raylib.IsMouseButtonDown(MouseButton.Left))
            {
                Raylib.UpdateCameraPro(ref freecamera, Vector3.Zero, rot = new Vector3(mouseinput.X * freecameraSens, mouseinput.Y * freecameraSens, 0.0f), 0.0f);
            }
            if (Raylib.IsKeyDown(KeyboardKey.W))
            {
                mov.X += freecameraSpeed;
            }
            if (Raylib.IsKeyDown(KeyboardKey.A))
            {
                mov.Y -= freecameraSpeed;
            }
            if (Raylib.IsKeyDown(KeyboardKey.S))
            {
                mov.X -= freecameraSpeed;
            }
            if (Raylib.IsKeyDown(KeyboardKey.D))
            {
                mov.Y += freecameraSpeed;
            }
            if (Raylib.IsKeyDown(KeyboardKey.Space))
            {
                freecamera.Position.Y += freecameraSpeed;
                freecamera.Target.Y += freecameraSpeed;
            }
            if (Raylib.IsKeyDown(KeyboardKey.LeftShift))
            {
                freecamera.Position.Y -= freecameraSpeed;
                freecamera.Target.Y -= freecameraSpeed;
            }
            Raylib.UpdateCameraPro(ref freecamera, mov, rot, 0.0f);
        }

    }
}
