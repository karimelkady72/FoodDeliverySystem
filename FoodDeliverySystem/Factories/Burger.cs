
namespace FoodDeliverySystem;

public class Burger : IMenuComponent
{
    public string GetName()
    {
        return "Burger";
    }

    public string GetDescription()
    {
        return "Classic beef burger";
    }

    public double GetPrice()
    {
        return 120.0;
    }
}
