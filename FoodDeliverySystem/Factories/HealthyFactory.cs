
namespace FoodDeliverySystem;

public class HealthyFactory : IMealFactory
{
    public IMenuComponent CreateMainDish()
    {
        return new GrilledChicken();
    }

    public IMenuComponent CreateSideItem()
    {
        return new Salad();
    }

    public IMenuComponent CreateDrink()
    {
        return new FreshJuice();
    }
}






