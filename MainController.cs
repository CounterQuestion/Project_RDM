using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Project_RDM
{
    internal class MainController
    {
        public static Camera3D activeCamera = FreeCamera.freecamera;
        public static bool whatCamera;

        public MainController()
        {
            whatCamera = true;
        }
        public void InputUpdate()
        {
            if(Raylib.IsKeyPressed(KeyboardKey.Tab))
            {
                whatCamera = !whatCamera;
            }
        }
    }
}
