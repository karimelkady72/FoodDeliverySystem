
namespace FoodDeliverySystem;

public class FreshJuice : IMenuComponent
{
    public string GetName()
    {
        return "Fresh Orange Juice";
    }

    public string GetDescription()
    {
        return "Natural fresh orange juice";
    }

    public double GetPrice()
    {
        return 35.0;
    }
}
