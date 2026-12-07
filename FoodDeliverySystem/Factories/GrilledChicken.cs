namespace FoodDeliverySystem;

public class GrilledChicken : IMenuComponent
{
    public string GetName()
    {
        return "Grilled Chicken";
    }

    public string GetDescription()
    {
        return "Healthy grilled chicken breast";
    }

    public double GetPrice()
    {
        return 150.0;
    }
}
