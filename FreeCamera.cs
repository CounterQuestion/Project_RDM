using Raylib_cs;
using System.Numerics;

namespace Project_RDM
{
    public class FreeCamera
    {
        public static Camera3D freecamera = new Camera3D();

        private float freecameraSpeed = 1.0f; // Скорость камеры

        private float ChoiseSens = 1.0f; // Выбранный Игроком Сенс
        private float CurrentSens = 1.0f; // Нынешний Сенс
        private float MinSens = 0.1f; // Минимальный Сенс
        // Такс, тут у меня ошибочка: Я отнимаю каждый кадр, из-за этого фактическая чуствительность - это и есть минимум.
        // Выбранный сенс ни на что не влияет. Нужно придумать хуйню где каждый кадр значение будет прибавляться и упираться в выьбранный сенс.
        // Пока эта хуета забракована

        private int ChoiseFOV = 75; // Выбранный FOV игроком
        private int CurrentFOV = 75; // Нынешний FOV
        private int MinFOV = 35; // Минимальный FOV

        public FreeCamera() // один раз
        {
            freecamera.Position = new Vector3(0.0f, 4.0f, 8.0f);
            freecamera.Target = new Vector3(0.0f, 4.0f, 0.0f);
            freecamera.Up = new Vector3(0.0f, 1.0f, 0.0f);
            freecamera.FovY = ChoiseFOV;
            freecamera.Projection = CameraProjection.Perspective;
        }
        public void FreeCameraUpdate() // для цикла
        {
            Vector3 mov = Vector3.Zero;
            Vector3 rot = Vector3.Zero;
            Vector2 mouseinput = Raylib.GetMouseDelta();

            if (MainController.whatCamera == true)
            {
                MainController.activeCamera = freecamera;
                if (Raylib.IsKeyDown(KeyboardKey.Up))
                {
                    freecameraSpeed += 0.1f;
                }
                if (Raylib.IsKeyDown(KeyboardKey.Down))
                {
                    freecameraSpeed -= 0.1f;
                }
                if (Raylib.IsKeyDown(KeyboardKey.Z))
                {
                    CurrentFOV -= 29;
                    CurrentSens -= 0.09f;
                }
                if (Raylib.IsMouseButtonDown(MouseButton.Left))
                {
                    Raylib.UpdateCameraPro(ref freecamera, Vector3.Zero, rot = new Vector3(mouseinput.X * CurrentSens, mouseinput.Y * CurrentSens, 0.0f), 0.0f);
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
            }

            CurrentFOV += 5;
            freecamera.FovY = CurrentFOV;
            CurrentFOV = Math.Clamp(CurrentFOV, MinFOV, ChoiseFOV);

            CurrentSens -= 0.1f;
            CurrentSens = Math.Clamp(CurrentSens, MinSens, ChoiseSens);

            freecameraSpeed = Math.Clamp(freecameraSpeed, 0.2f, 10.0f);

            Raylib.UpdateCameraPro(ref freecamera, mov, rot, 0.0f);
        }
    }
}
