using Raylib_cs;

public static class Menu
{

    public static Sound confirm_MENU = Raylib.LoadSound(Path.Combine("audio","sfx","Menu_Confirm.wav"));
    public static Sound back_MENU = Raylib.LoadSound(Path.Combine("audio","sfx","Menu_Back.wav"));
    public static void Input()
    {
        if(GameManager.currentState!=GameState.MainMenu) return;

        if(Raylib.IsKeyPressed(KeyboardKey.Enter))
        {
            Raylib.PlaySound(confirm_MENU);
            GameManager.currentState = GameState.Playing;
        }
    }

    public static void Draw()
    {
        if(GameManager.currentState!=GameState.MainMenu) return;
        Raylib.DrawText("Press enter to play", 510,650, 30,Color.LightGray);
    }
}