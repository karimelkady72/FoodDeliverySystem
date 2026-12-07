
namespace FoodDeliverySystem;

public class Cola : IMenuComponent
{
    public string GetName()
    {
        return "Cola";
    }

    public string GetDescription()
    {
        return "Cold refreshing cola drink";
    }

    public double GetPrice()
    {
        return 25.0;
    }
}
