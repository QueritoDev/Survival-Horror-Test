using Raylib_cs;
public enum GameState
{
    Playing,
    Paused,
    GameOver,
    MainMenu
}

public static class GameManager
{
    public static GameState currentState = GameState.MainMenu;
    public static void Input()
    {
        if(Raylib.IsKeyPressed(KeyboardKey.Escape))
        {
        currentState = (currentState == GameState.Playing) ? GameState.Paused : GameState.Playing;
            if(currentState!=GameState.Paused)
                Raylib.PlaySound(Menu.back_MENU);
        }
        
    }
    
}