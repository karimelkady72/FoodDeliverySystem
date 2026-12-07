
namespace FoodDeliverySystem;

public class Fries : IMenuComponent
{
    public string GetName()
    {
        return "French Fries";
    }

    public string GetDescription()
    {
        return "Crispy golden french fries";
    }

    public double GetPrice()
    {
        return 40.0;
    }
}
