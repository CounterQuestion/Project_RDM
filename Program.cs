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
            Raylib.DisableCursor();

            Level_test cube = new Level_test();
            FreeCamera fcam = new FreeCamera();

            while (!Raylib.WindowShouldClose())
            {
                fcam.FreeCameraUpdate();
                Raylib.BeginDrawing();
                Raylib.BeginMode3D(FreeCamera.freecamera);

                Raylib.ClearBackground(Color.SkyBlue);
                cube.Draw();

                Raylib.EndMode3D();
                Raylib.EndDrawing();
            }
            Raylib.CloseWindow();


        }
    }
}