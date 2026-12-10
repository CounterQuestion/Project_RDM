using Raylib_cs;
using Jitter2;
using System.Numerics;
using Jitter2.LinearMath;
using Jitter2.Dynamics;
using Jitter2.Collision.Shapes;

namespace Project_RDM
{
    internal class Program
    {
        static void Main()
        {
            GameBuild();
        }

        static void GameBuild()
        {
            Raylib.InitWindow(1600, 800, "Project RDM");
            Raylib.SetTargetFPS(60);
            Raylib.SetExitKey(KeyboardKey.Escape);
            Raylib.SetConfigFlags(ConfigFlags.ResizableWindow);

            Camera3D freecamera = new Camera3D();
            freecamera.Position = new Vector3(0.0f, 0.0f, 40.0f);
            freecamera.Target = new Vector3(0.0f, 0.0f, 0.0f);
            freecamera.Up = new Vector3(0.0f, 1.0f, 0.0f);
            freecamera.FovY = 45;
            freecamera.Projection = CameraProjection.Perspective;

            while (!Raylib.WindowShouldClose())
            {
                Raylib.BeginDrawing();
                Raylib.BeginMode3D(freecamera);

                Raylib.ClearBackground(Color.SkyBlue);
                
                Raylib.DrawCube(Vector3.Zero, 10.0f, 10.0f, 10.0f, Color.White);

                Raylib.EndMode3D();
                Raylib.EndDrawing();
            }
            Raylib.CloseWindow();


        }
    }
}