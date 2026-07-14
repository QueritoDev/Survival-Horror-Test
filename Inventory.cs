using System.Numerics;
using Players;
using Raylib_cs;
public class Inventory
{
    Texture2D inv_ItemsUI, inv_CombineUI;
    Sound inv_Open, inv_switchMode, closeInv;
    public int slots = 8;
    public bool isBlocked = false;
    public bool isEnough = false;
    public bool isEmpty = true;
    public bool invIsShow = false;
    bool showItems = true;
    bool showCombine = false;
    float widthRecBase = 250;
    float heightRecBase = 720;
    Rectangle baseInvDraw;
    Rectangle slotsDraw;
    
    Vector2 posInventory;
    public Inventory()
    {
        posInventory = new Vector2(1030,0);
        baseInvDraw = new Rectangle(posInventory, widthRecBase,heightRecBase);
        slotsDraw = new Rectangle(1000,360,40, 40);
        inv_ItemsUI = Raylib.LoadTexture(Path.Combine("sprites", "inventory_hud", "inventory_ui_items.png"));
        inv_CombineUI = Raylib.LoadTexture(Path.Combine("sprites", "inventory_hud", "inventory_ui_combine.png"));
        inv_Open = Raylib.LoadSound(Path.Combine("audio","sfx","UI_OpenMenu.wav"));
        inv_switchMode = Raylib.LoadSound(Path.Combine("audio","sfx","UI_SwitchModeInventory.wav"));
    }
    
    public void Input()
    {
        if(Raylib.IsKeyPressed(KeyboardKey.Tab))
        {
            invIsShow = !invIsShow;
            Raylib.PlaySound(inv_Open);
            Raylib.SetSoundVolume(inv_Open, 0.6f);
        }
        if(Raylib.IsKeyPressed(KeyboardKey.Q))
        {
            showCombine = false;
            showItems = true;
            if(!invIsShow) return;
            Raylib.PlaySound(inv_switchMode);
            Raylib.SetSoundVolume(inv_switchMode, 0.6f);
        }
        if(Raylib.IsKeyPressed(KeyboardKey.E))
        {
            showCombine = true;
            showItems = false;
            if(!invIsShow) return;
            Raylib.PlaySound(inv_switchMode);
            Raylib.SetSoundVolume(inv_switchMode, 0.6f);
        }
    }
    public void Draw()
    {
        if(!invIsShow) return;
        Raylib.DrawRectangleRec(baseInvDraw, Color.DarkGray);
        if(showItems)
        {
            Raylib.DrawTextureV(inv_ItemsUI, posInventory, Color.White);   
        }
        if(showCombine)
        {
            Raylib.DrawRectangleRec(baseInvDraw, Color.DarkGray);
            Raylib.DrawTextureV(inv_CombineUI, posInventory, Color.White);
        }  
    }

    public void Unload()
    {
        Raylib.UnloadTexture(inv_CombineUI);
        Raylib.UnloadTexture(inv_ItemsUI);
    }
}