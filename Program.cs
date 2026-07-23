using System.Numerics;
using Players;
using Raylib_cs;
using ImGuiNET;
using rlImGui_cs;


public static class Program
{
    // STAThread is required if you deploy using NativeAOT on Windows
    // See https://github.com/raylib-cs/raylib-cs/issues/301
    public static bool isShowDebug = false;
    [System.STAThread]
    public static void Main()
    {
        
        Raylib.InitWindow(1280, 720, "Survival Horror - Learning");
        Raylib.InitAudioDevice();
        Raylib.SetTargetFPS(100);

        rlImGui.Setup();

        HUD _Hud = new HUD();
        Camera2D cam = new Camera2D();
        Player rbz = new Player(new Vector2(500,500));
        Inventory inventory = new Inventory();
        InventoryUI inventoryUI = new InventoryUI(ref inventory);
        
        cam.Zoom = 1.7f;
        cam.Target = (rbz.pos);
        cam.Offset = new Vector2(640,360);
        cam.Rotation = 0;
        
        while (!Raylib.WindowShouldClose())
        {
            float dt = Raylib.GetFrameTime();
            inventoryUI.Update(dt);
            inventoryUI.Input();
            rbz.Update(inventoryUI);
            cam.Target = (rbz.pos);
            if(Raylib.IsKeyPressed(KeyboardKey.F5))
            isShowDebug = !isShowDebug;
            
            Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.White);
                

                Raylib.BeginMode2D(cam);
                    rbz.Draw();
                Raylib.DrawText("Hello, world!", 400, 400, 20, Color.Black);
                Raylib.EndMode2D();
            
            inventoryUI.Draw();
            _Hud.DrawStaminaBAR(100, rbz.Stamina);
            rlImGui.Begin();
            DebugGame.OpenWindow();
                DebugGame.PlayerSection(rbz.speed, rbz.Health, rbz.Stamina, rbz.IsStopped, rbz.IsWalking, rbz.IsRunning, rbz.pos);
                DebugGame.InputSection(rbz.direction);
            DebugGame.CloseWindow();
            rlImGui.End();
            Raylib.EndDrawing();
        }
        rbz.Unload();
        inventoryUI.Unload();
        rlImGui.Shutdown();
        Raylib.CloseWindow();
    }
}