using Players;
using Raylib_cs;

public class HUD
{   
    
    public HUD()
    {
        
    }

    public void DrawStaminaBAR(float _STAMINA_MAX, float _staminaActual)
    {
    float barX = 50.0f;
    float barY = 680.0f;
    float barMaxWidth = 200.0f;
    float barMaxHeight = 30.0f;
    float proportionalWidth = barMaxWidth * (_staminaActual / _STAMINA_MAX);
    Rectangle borderRec =  new Rectangle(barX,barY, barMaxWidth, barMaxHeight);
    Raylib.DrawText($"Stamina: {(int)_staminaActual}", 50, 655, 28, Color.Black);
    Raylib.DrawRectangle((int)barX, (int)barY, (int)barMaxWidth, (int)barMaxHeight, Color.DarkGray);
    Raylib.DrawRectangle((int)barX, (int)barY, (int)proportionalWidth, (int)barMaxHeight, Color.Blue);
    Raylib.DrawRectangleLines((int)barX, (int)barY, (int)barMaxWidth, (int)barMaxHeight, Color.Black);
    Raylib.DrawRectangleLinesEx(borderRec, 3f, Color.DarkBlue);
    }
}