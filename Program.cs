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
        Raylib.SetExitKey(KeyboardKey.Null);
        rlImGui.Setup();
        Font RequiemFont;
        RequiemFont = Raylib.LoadFont(Path.Combine("fonts", "Requiem_RE9.ttf"));
        int fontSize = 50;
        string textPause = "PAUSED";
        Vector2 textSize = Raylib.MeasureTextEx(RequiemFont, textPause, fontSize, 0);
        Vector2 allignedPos = new Vector2(580, 340);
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
            GameManager.Input();
            Menu.Input();
            float dt = Raylib.GetFrameTime();
            
            Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.Black);
            switch(GameManager.currentState)
            {
            case GameState.MainMenu:
                    Menu.Draw();
            break;
            case GameState.Playing:
                inventoryUI.Update(dt);
                inventoryUI.Input();
                rbz.Update(inventoryUI);
                cam.Target = (rbz.pos);
                if(Raylib.IsKeyPressed(KeyboardKey.F5))
                isShowDebug = !isShowDebug;
            
            
                Raylib.ClearBackground(Color.White);
                Raylib.BeginMode2D(cam);
                    rbz.Draw();
                Raylib.DrawText("Hello, world!", 400, 400, 20, Color.Black);
                Raylib.EndMode2D();
            
                _Hud.DrawStaminaBAR(100, rbz.Stamina);
                _Hud.DrawRadialGauge(new Vector2(1160,630), rbz.Stamina, 100f);
                inventoryUI.Draw();
            break;
            case GameState.Paused:
                Raylib.DrawRectangle(0,0,1280,720, Color.DarkGray);
                Raylib.DrawTextEx(RequiemFont, textPause, allignedPos, fontSize, 0, Color.White);
            break;
            }
            rlImGui.Begin();
                DebugGame.OpenWindow();
                DebugGame.PlayerSection(rbz.speed, rbz.Health, rbz.Stamina, rbz.IsStopped, rbz.IsWalking, rbz.IsRunning, rbz.pos);
                DebugGame.InputSection(rbz.direction);
                ImGui.Text($"{GameManager.currentState}");
                DebugGame.CloseWindow();
            rlImGui.End();
            Raylib.EndDrawing();
           
        }
        rbz.Unload();
        inventoryUI.Unload();
        _Hud.Unload();
        rlImGui.Shutdown();
        Raylib.CloseWindow();
    }
}