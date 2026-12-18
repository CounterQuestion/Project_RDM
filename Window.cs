using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Project_RDM
{
    internal class Window
    {
        public void InitWindow()
        {
            Raylib.InitWindow(1600, 800, "Project RDM");
            Raylib.SetTargetFPS(60);
            Raylib.SetExitKey(KeyboardKey.Escape);
            Raylib.SetConfigFlags(ConfigFlags.ResizableWindow);
            Raylib.DisableCursor();
        } // Вся эта шелупонь пока пусть стоит так, потом подвяжу конфиг
    }
}
