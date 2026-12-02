using System;

public enum OrderRecipe
{
    None,
    BurgerSimple,      // Bun + Patty + Top Bun
    BurgerCheese,      // Bun + Patty + Cheese + Top Bun
    BurgerDeluxe,      // Bun + Patty + Cheese + Lettuce + Tomato + Top Bun
    DrinkOnly,         // Es Jeruk Segar
    ComboCheese,       // BurgerCheese + Drink
    ComboDeluxe        // BurgerDeluxe + Drink
}

public enum PanState
{
    Empty,
    Cooking,
    Cooked,
    Burnt
}

public enum CustomerState
{
    Empty,
    Waiting,
    Served,
    LeavingAngry
}
