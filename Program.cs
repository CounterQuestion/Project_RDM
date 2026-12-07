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
            TestWindow();
        }

        static void TestWindow()
        {
            Raylib.InitWindow(1600, 900, "Test");
            Raylib.SetTargetFPS(60);
            Raylib.SetConfigFlags(ConfigFlags.ResizableWindow);

            Vector3 capsuleBottom = new Vector3(0, 16, 0);
            Camera3D freecamera = new Camera3D();
            Camera3D playercamera = new Camera3D();
            World world = new World();
            world.Gravity = new JVector(0, -1000, 0);

            RigidBody floorBody = world.CreateRigidBody();
            floorBody.AddShape(new BoxShape(1000.0f, 10.0f, 1000.0f));
            floorBody.Position = new JVector(0.0f, -5.0f, 0.0f);
            floorBody.MotionType = MotionType.Static;

            RigidBody playerbody = world.CreateRigidBody();
            playerbody.AddShape(new CapsuleShape(16.0f, 40.0f));
            playerbody.Position = new JVector(0.0f, 36.0f, 0.0f);
            playerbody.SetMassInertia(new JSymmetricMatrix(), 1.0f / 80.0f, setAsInverse: true);

            float freecameraSpeed = 10.0f;
            float freecameraSens = 0.1f;
            float playercameraSens = 0.2f;
            bool freeCam = false;

            freecamera.Position = new Vector3(0.0f, 50.0f, 100.0f);
            freecamera.Target = new Vector3(0.0f, 0.0f, 0.0f);
            freecamera.Up = new Vector3(0.0f, 1.0f, 0.0f);
            freecamera.FovY = 45.0f;
            freecamera.Projection = CameraProjection.Perspective;

            playercamera.Position = capsuleBottom + new Vector3(0.0f, 48.0f, 0.0f);
            playercamera.Target = new Vector3(0.0f, 48.0f, 10.0f);
            playercamera.Up = new Vector3(0.0f, 1.0f, 0.0f);
            playercamera.FovY = 90.0f;
            playercamera.Projection = CameraProjection.Perspective;

            var activeCamera = playercamera;

            Raylib.DisableCursor();
            Raylib.SetExitKey(KeyboardKey.Escape);

            Image img01 = Raylib.GenImageChecked(512, 512, 32, 32, Color.RayWhite, Color.SkyBlue);
            Texture2D Shahmatka_texture = Raylib.LoadTextureFromImage(img01);
            Mesh plane01 = Raylib.GenMeshPlane(1000.0f, 1000.0f, 1, 1);
            Model PlaneBase = Raylib.LoadModelFromMesh(plane01);
            Raylib.SetMaterialTexture(ref PlaneBase, 0, MaterialMapIndex.Albedo, ref Shahmatka_texture);

            while (!Raylib.WindowShouldClose())
            {
                Vector3 move = Vector3.Zero;
                Vector3 rot = Vector3.Zero;
                Vector2 mouseDelta = Raylib.GetMouseDelta();

                Vector3 oldCameraPos = capsuleBottom;
                Vector3 newCameraPos = Vector3.Zero;

                world.Step(Raylib.GetFrameTime(), true); // шаг физики

                capsuleBottom = new Vector3(playerbody.Position.X, playerbody.Position.Y - 20.0f, playerbody.Position.Z); // Позиция капсулы равна центру физической капсулы playerbody

                newCameraPos = capsuleBottom - oldCameraPos;
                playercamera.Position += newCameraPos;
                playercamera.Target += newCameraPos;

                if (Raylib.IsKeyPressed(KeyboardKey.F11))
                {
                    freeCam = !freeCam;
                }
                if (Raylib.IsKeyPressed(KeyboardKey.R))
                {
                    playerbody.Position = new JVector(0.0f, 500.0f, 0.0f);
                }

                if (freeCam == true)
                {

                    activeCamera = freecamera;
                    if (Raylib.IsMouseButtonDown(MouseButton.Left))
                    {
                        Raylib.UpdateCameraPro(ref freecamera, Vector3.Zero, rot = new Vector3(mouseDelta.X * freecameraSens, mouseDelta.Y * freecameraSens, 0.0f), 0.0f);
                    }
                    if (Raylib.IsKeyDown(KeyboardKey.W))
                    {
                        move.X += freecameraSpeed;
                    }
                    if (Raylib.IsKeyDown(KeyboardKey.A))
                    {
                        move.Y -= freecameraSpeed;
                    }
                    if (Raylib.IsKeyDown(KeyboardKey.S))
                    {
                        move.X -= freecameraSpeed;
                    }
                    if (Raylib.IsKeyDown(KeyboardKey.D))
                    {
                        move.Y += freecameraSpeed;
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
                    Raylib.UpdateCameraPro(ref freecamera, move, rot, 0.0f);
                }
                else
                {
                    activeCamera = playercamera;
                    Raylib.UpdateCameraPro(ref playercamera, Vector3.Zero, rot = new Vector3(mouseDelta.X * playercameraSens, mouseDelta.Y * playercameraSens, 0.0f), 0.0f);
                }

                Raylib.BeginDrawing(); // начало отрисовки кадра
                Raylib.ClearBackground(Color.DarkBlue);
                Raylib.BeginMode3D(activeCamera);

                Raylib.DrawCapsule(capsuleBottom, capsuleBottom + new Vector3(0.0f, 72.0f, 0.0f), 16.0f, 16, 8, Color.White);
                Raylib.DrawModel(PlaneBase, Vector3.Zero, 1.0f, Color.White);

                Raylib.EndMode3D();
                Raylib.EndDrawing(); // конец отрисовки кадра

            }
            Raylib.CloseWindow();
        }












    }
}
