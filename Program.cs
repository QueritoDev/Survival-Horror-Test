using System.Numerics;
using Players;
using Raylib_cs;

internal static class Program
{
    // STAThread is required if you deploy using NativeAOT on Windows
    // See https://github.com/raylib-cs/raylib-cs/issues/301
    public static bool isShowDebug = false;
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
            inventoryPlayer.Update(dt);
            inventoryPlayer.Input();
            rbz.Update(inventoryPlayer);
            cam.Target = (rbz.pos);
            
            Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.White);
                Raylib.BeginMode2D(cam);
                    rbz.Draw();
                    
                Raylib.DrawText("Hello, world!", 400, 400, 20, Color.Black);
                Raylib.EndMode2D();
            
            DebugGame(rbz, inventoryPlayer);
            inventoryPlayer.Draw();
            Raylib.EndDrawing();
        }
        rbz.Unload();
        inventoryPlayer.Unload();
        Raylib.CloseWindow();
    }

    public static void DebugGame(Player _player, Inventory _inventory)
    {
        
        if(Raylib.IsKeyPressed(KeyboardKey.F5))
            isShowDebug = !isShowDebug;
        if(isShowDebug)
        {
        Raylib.DrawText($"Speed: {_player.speed}", 184, 680, 30, Color.Green);
        Raylib.DrawText($"Shift: {Raylib.IsKeyDown(KeyboardKey.LeftShift)}", 50,560, 30, Color.Blue);
        Raylib.DrawText($"W: {Raylib.IsKeyDown(KeyboardKey.W)}", 50,590, 30, Color.Blue);
        Raylib.DrawText($"S: {Raylib.IsKeyDown(KeyboardKey.S)}", 50,620, 30, Color.Blue);
        Raylib.DrawText($"A: {Raylib.IsKeyDown(KeyboardKey.A)}", 50,650, 30, Color.Blue);
        Raylib.DrawText($"D: {Raylib.IsKeyDown(KeyboardKey.D)}", 50,680, 30, Color.Blue);
        Raylib.DrawText($"TAB: {Raylib.IsKeyDown(KeyboardKey.Tab)}", 50,70, 30, Color.Blue);
        Raylib.DrawText($"Q: {Raylib.IsKeyDown(KeyboardKey.Q)}", 50,100, 30, Color.Blue);
        Raylib.DrawText($"E: {Raylib.IsKeyDown(KeyboardKey.E)}", 50,130, 30, Color.Blue);
        Raylib.DrawText($"InvIsShow: {_inventory.invIsShow}", 50, 40, 30, Color.Red);
        Raylib.DrawText($"SlotPosY: {_inventory.slotsDraw}", 50, 180, 20, Color.Red);
        }
        
    }
}