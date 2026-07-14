using System.Numerics;
using Players;
using Raylib_cs;

internal static class Program
{
    // STAThread is required if you deploy using NativeAOT on Windows
    // See https://github.com/raylib-cs/raylib-cs/issues/301
    [System.STAThread]
    public static void Main()
    {
        
        Raylib.InitWindow(1280, 720, "COD ZOMBIES TOP DOWN");
        Raylib.InitAudioDevice();
        Raylib.SetTargetFPS(100);
        Camera2D cam = new Camera2D();
        Player rbz = new Player(new Vector2(500,500));
        Inventory inventoryPlayer = new Inventory();
        cam.Zoom = 1.7f;
        cam.Target = (rbz.pos);
        cam.Offset = new Vector2(640,360);
        cam.Rotation = 0;
        
        while (!Raylib.WindowShouldClose())
        {
            float dt = Raylib.GetFrameTime();
            inventoryPlayer.Input();
            rbz.Update(inventoryPlayer);
            cam.Target = (rbz.pos);
            
            Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.White);
                Raylib.BeginMode2D(cam);
                    rbz.Draw();
                    
                Raylib.DrawText("Hello, world!", 400, 400, 20, Color.Black);
                Raylib.EndMode2D();
            
            Raylib.DrawText($"Speed: {rbz.speed}", 100, 600, 40, Color.Green);
            Raylib.DrawText($"Shift: {Raylib.IsKeyDown(KeyboardKey.LeftShift)}", 500,560, 30, Color.Blue);
            Raylib.DrawText($"W: {Raylib.IsKeyDown(KeyboardKey.W)}", 500,590, 30, Color.Blue);
            Raylib.DrawText($"S: {Raylib.IsKeyDown(KeyboardKey.S)}", 500,620, 30, Color.Blue);
            Raylib.DrawText($"A: {Raylib.IsKeyDown(KeyboardKey.A)}", 500,650, 30, Color.Blue);
            Raylib.DrawText($"D: {Raylib.IsKeyDown(KeyboardKey.D)}", 500,680, 30, Color.Blue);
            Raylib.DrawText($"TAB: {Raylib.IsKeyDown(KeyboardKey.Tab)}", 100,70, 30, Color.Blue);
            Raylib.DrawText($"Q: {Raylib.IsKeyDown(KeyboardKey.Q)}", 100,100, 30, Color.Blue);
            Raylib.DrawText($"E: {Raylib.IsKeyDown(KeyboardKey.E)}", 100,130, 30, Color.Blue);
            Raylib.DrawText($"InvIsShow: {inventoryPlayer.invIsShow}", 100, 40, 30, Color.Red);
            inventoryPlayer.Draw();
            Raylib.EndDrawing();
        }
        rbz.Unload();
        inventoryPlayer.Unload();
        Raylib.CloseWindow();
    }
}