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
            Raylib.InitWindow(1920, 1080, "Project RDM");
            Raylib.SetTargetFPS(60);
            Raylib.SetExitKey(KeyboardKey.Escape);

            while(!Raylib.WindowShouldClose())
            {
                Raylib.ClearBackground(Color.RayWhite);
                Raylib.BeginDrawing();
                
                Raylib.EndDrawing();
            }
            Raylib.CloseWindow();


        }
    }
}