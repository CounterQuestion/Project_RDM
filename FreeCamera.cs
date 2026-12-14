using Raylib_cs;
using System.Numerics;

namespace Project_RDM
{
    public class FreeCamera
    {
        public static Camera3D freecamera = new Camera3D();
        private float freecameraSens = 0.1f;
        private float freecameraSpeed = 3.0f;
        private int CurrentFOV = 75;
        private int MinFOV = 35;
        private int ChoiseFOV = 75;

        public FreeCamera() // один раз
        {
            freecamera.Position = new Vector3(0.0f, 0.0f, 40.0f);
            freecamera.Target = new Vector3(0.0f, 0.0f, 0.0f);
            freecamera.Up = new Vector3(0.0f, 1.0f, 0.0f);
            freecamera.FovY = CurrentFOV;
            freecamera.Projection = CameraProjection.Perspective;
        }
        public void FreeCameraUpdate() // для цикла
        {
            Vector3 mov = Vector3.Zero;
            Vector3 rot = Vector3.Zero;
            Vector2 mouseinput = Raylib.GetMouseDelta();

            if (Raylib.IsKeyDown(KeyboardKey.Up))
            {
                freecameraSpeed += 0.5f;
            }
            if (Raylib.IsKeyDown(KeyboardKey.Down))
            {
                freecameraSpeed -= 0.5f;
            }
            if(Raylib.IsKeyDown(KeyboardKey.Z))
            {
                CurrentFOV -= 29;
            }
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

            CurrentFOV += 5;
            freecamera.FovY = CurrentFOV;
            CurrentFOV = Math.Clamp(CurrentFOV, MinFOV, ChoiseFOV);

            freecameraSpeed = Math.Clamp(freecameraSpeed, 1.0f, 50.0f);
            Raylib.UpdateCameraPro(ref freecamera, mov, rot, 0.0f);
        }

    }
}
