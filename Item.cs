using Raylib_cs;

public enum ItemType
{
    None,
    Weapon,
    Ammo,
    Herb,
    Powder,
    KeyItem
}

public struct Item
{
    public string name;
    public ItemType type;
    public int quantity;
    public Texture2D icon;

    public Item(string _name, ItemType _type, int _quantity, Texture2D _icon)
    {
        name = _name;
        type = _type;
        quantity = _quantity;
        icon = _icon;
    }
}