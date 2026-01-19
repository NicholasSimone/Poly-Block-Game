using Raylib_cs;

namespace PolyBlockGame;

internal static class Program
{
    private static void Main()
    {
        var game = new Game();
        
        Raylib.InitWindow(Config.ScreenWidth, Config.ScreenHeight, "Poly Block Game");
        
        while (!Raylib.WindowShouldClose())
        {
            if (game.Update())
            {
                game = new Game();
            }
            
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.White);
            
            game.Draw();
            
            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }
}