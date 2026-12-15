using Raylib_cs;
using Jitter2;
using System.Numerics;
using Jitter2.LinearMath;
using Jitter2.Dynamics;
using Jitter2.Collision.Shapes;
using System.Security.Cryptography.X509Certificates;

namespace Project_RDM
{
    internal class Program
    {
        public static World gameworld = new World();
 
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

            gameworld.Gravity = new JVector(0, -800, 0);

            Level_test testworld = new Level_test();
            FreeCamera fcam = new FreeCamera();
            Player player = new Player();
            MainController maincontroller = new MainController();

            testworld.Colision();

            while (!Raylib.WindowShouldClose())
            {
                player.InputUpdate();
                maincontroller.InputUpdate();

                gameworld.Step(Raylib.GetFrameTime(), true); // шаг физики
                player.Physics();

                fcam.FreeCameraUpdate();

                Raylib.BeginDrawing(); // НАЧАЛО ОТРИСОВКИ
                Raylib.BeginMode3D(MainController.activeCamera);

                testworld.Draw();
                player.Draw();

                Raylib.EndMode3D();
                Raylib.EndDrawing(); // КОНЕЦ ОТРИСОВКИ
            }
            Raylib.CloseWindow();


        }
    }
}