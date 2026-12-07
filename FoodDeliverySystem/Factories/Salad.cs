
namespace FoodDeliverySystem;

public class Salad : IMenuComponent
{
    public string GetName()
    {
        return "Fresh Salad";
    }

    public string GetDescription()
    {
        return "Fresh healthy vegetable salad";
    }

    public double GetPrice()
    {
        return 50.0;
    }
}
