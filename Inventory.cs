using System.Numerics;
using Players;
using Raylib_cs;
public class Inventory
{
    Texture2D inv_ItemsUI, inv_CombineUI;
    Sound inv_Open, inv_switchSection, closeInv, inv_slotCursor;
    const int GRID_COLS = 4;
    const int GRID_ROWS = 4;
    int cursorCol, cursorRow;
    public bool isBlocked = false;
    public bool isEnough = false;
    public bool isEmpty = true;
    public bool invIsShow = false;
    bool showItems = true;
    bool showCombine = false;
    float widthRecBase = 250;
    float heightRecBase = 720;
    
    float fadeAlpha = 0f;
    Rectangle baseInvDraw;
    public Rectangle slotsDraw;
    float paddingInv = 15f;
    
    float slotSize = 42f;
    Vector2 posSlots;
    Font UI_Menu;
    Vector2 Xs_pos;
    
    Vector2 posInventory;
    public Inventory()
    {
        posInventory = new Vector2(920,0);
        baseInvDraw = new Rectangle(posInventory, widthRecBase,heightRecBase);
        inv_ItemsUI = Raylib.LoadTexture(Path.Combine("sprites", "inventory_hud", "inventory_ui_items.png"));
        inv_CombineUI = Raylib.LoadTexture(Path.Combine("sprites", "inventory_hud", "inventory_ui_combine.png"));
        inv_Open = Raylib.LoadSound(Path.Combine("audio","sfx","UI_OpenMenu.wav"));
        inv_switchSection = Raylib.LoadSound(Path.Combine("audio","sfx","UI_SwitchModeInventory.wav"));
        inv_slotCursor = Raylib.LoadSound(Path.Combine("audio","sfx","UI_SlotsCursor.wav"));
        UI_Menu = Raylib.LoadFont(Path.Combine("fonts","Requiem_RE9.ttf"));
        Raylib.SetSoundVolume(inv_switchSection, 0.8f);
        Raylib.SetSoundVolume(inv_slotCursor, 0.8f);
    }
    
    public void Input()
    {
        if(Raylib.IsKeyPressed(KeyboardKey.Tab))
        {
            invIsShow = !invIsShow;
            Raylib.PlaySound(inv_Open);
            Raylib.SetSoundVolume(inv_Open, 0.6f);
        }
        cursorCol += (Raylib.IsKeyPressed(KeyboardKey.D) ? 1:0) - (Raylib.IsKeyPressed(KeyboardKey.A) ? 1:0);
        cursorRow += (Raylib.IsKeyPressed(KeyboardKey.S) ? 1:0) - (Raylib.IsKeyPressed(KeyboardKey.W) ? 1:0);
        cursorCol = Math.Clamp(cursorCol, 0, GRID_COLS - 1);
        cursorRow = Math.Clamp(cursorRow, 0, GRID_ROWS - 1);
        
        if(invIsShow && (Raylib.IsKeyPressed(KeyboardKey.D) || Raylib.IsKeyPressed(KeyboardKey.A)))
            Raylib.PlaySound(inv_slotCursor);
        if(invIsShow && (Raylib.IsKeyPressed(KeyboardKey.W) || Raylib.IsKeyPressed(KeyboardKey.S)))
            Raylib.PlaySound(inv_slotCursor); 
        if(Raylib.IsKeyPressed(KeyboardKey.Q) && invIsShow)
        {
            showCombine = false;
            showItems = true;
            Raylib.PlaySound(inv_switchSection);
        }
        if(Raylib.IsKeyPressed(KeyboardKey.E) && invIsShow)
        {
            showCombine = true;
            showItems = false;
            Raylib.PlaySound(inv_switchSection);
        }
    }

    public void Update(float dt)
    {
        if(invIsShow && fadeAlpha <255f)
            fadeAlpha += 1500f * dt;
        
        if(!invIsShow && fadeAlpha >0f)
            fadeAlpha -= 1500f * dt;

        fadeAlpha = Math.Clamp(fadeAlpha, 0f, 255f);
    }

    public void Draw()
    {
        if(!invIsShow) return;
        
        float offsetX = 49f;  // horizontal distance from the edge of the inventory to the slots
        float offsetY = 100f;  // vertical distance (Space for header with Items/Combinations)
        float slotW = 50f;    // slot Weight
        float slotH = 47f;    // slot Height
        float gapX = 10f;   //gap X between slots
        float gapY = 8f;    //gap Y between slots
        float X_positionX;
        float X_positionY;
        
        int vigAlpha = 100;
        Color corFade = new Color((byte)255, (byte)255, (byte)255, (byte)fadeAlpha);
        Color dark = new Color((byte)100, (byte)100, (byte)100, vigAlpha);
        Color whiteFull = new Color((byte)255, (byte)255, (byte)255, (byte)255);
        
        Vector2 sizeFillColor = new Vector2(50,47);
        if (fadeAlpha > 0)
        {
            DrawVignette();
            if(showItems)
            {
                Raylib.DrawTextureV(inv_ItemsUI, posInventory, corFade);
                for(int line = 0; line < GRID_ROWS; line++)
                {
                    for(int colum = 0; colum <GRID_COLS; colum++)
                    {
                    posSlots.X = (posInventory.X + offsetX) + paddingInv + (colum * (slotW + gapX));
                    posSlots.Y = (posInventory.Y + offsetY) + paddingInv + (line * (slotH + gapY));
                    slotsDraw = new Rectangle(posSlots.X, posSlots.Y, slotW, slotH);
                    X_positionX = (int)posSlots.X + (int)((slotW/2) - 6);
                    X_positionY = (int)posSlots.Y + (int)((slotH/2) - 8);
                    Xs_pos = new Vector2 (X_positionX, X_positionY);
                    Raylib.DrawTextEx(UI_Menu, "X", Xs_pos, 20, 0, Color.Gray);
                    Raylib.DrawRectangleLinesEx(slotsDraw, 2, corFade);
                    if(line == cursorRow && colum == cursorCol)
                    {
                        Raylib.DrawRectangleGradientV((int)posSlots.X, (int)posSlots.Y, (int)sizeFillColor.X, (int)sizeFillColor.Y, whiteFull, dark); 
                    }
                    }
                }
            }
            if(showCombine)
            {
                Raylib.DrawTextureV(inv_CombineUI, posInventory, corFade);
                for(int line = 0; line < GRID_ROWS; line++)
                {
                    for(int colum = 0; colum <GRID_COLS; colum++)
                    {
                    posSlots.X = (posInventory.X + offsetX) + paddingInv + (colum * (slotW + gapX));
                    posSlots.Y = (posInventory.Y + offsetY) + paddingInv + (line * (slotH + gapY));
                    slotsDraw = new Rectangle(posSlots.X, posSlots.Y, slotW, slotH);
                    X_positionX = (int)posSlots.X + (int)((slotW/2) - 6);
                    X_positionY = (int)posSlots.Y + (int)((slotH/2) - 8);
                    Xs_pos = new Vector2 (X_positionX, X_positionY);
                    Raylib.DrawTextEx(UI_Menu, "X", Xs_pos, 20, 0, Color.Gray);
                    Raylib.DrawRectangleLinesEx(slotsDraw, 2, corFade);
                    if(line == cursorRow && colum == cursorCol)
                    {
                        Raylib.DrawRectangleGradientV((int)posSlots.X, (int)posSlots.Y, (int)sizeFillColor.X, (int)sizeFillColor.Y, whiteFull, dark); 
                    }
                    }
                }
            } 
        } 
    }

    public void DrawVignette()
    {
    if(!invIsShow) return;
    byte vigAlpha = (byte)(180f * (fadeAlpha / 255f));

    int screenW = 1280;
    int screenH = 720;
    int vigSize = 70; // tamanho da vinheta nas bordas

    Color dark = new Color((byte)0, (byte)0, (byte)0, vigAlpha);        // preto semi-transparente
    Color transparent = new Color(0, 0, 0, 0);   // invisível no centro

    // topo → baixo
    Raylib.DrawRectangleGradientV(0, 0, screenW, vigSize, dark, transparent);
    // baixo → cima
    Raylib.DrawRectangleGradientV(0, screenH - vigSize, screenW, vigSize, transparent, dark);
    // esquerda → direita
    Raylib.DrawRectangleGradientH(0, 0, vigSize, screenH, dark, transparent);
    // direita → esquerda
    Raylib.DrawRectangleGradientH(screenW - vigSize, 0, vigSize, screenH, transparent, dark);
    }
    public void Unload()
    {
        Raylib.UnloadTexture(inv_CombineUI);
        Raylib.UnloadTexture(inv_ItemsUI);
        Raylib.UnloadSound(inv_Open);
        Raylib.UnloadSound(inv_switchSection);
        Raylib.UnloadSound(inv_slotCursor);
    }
}