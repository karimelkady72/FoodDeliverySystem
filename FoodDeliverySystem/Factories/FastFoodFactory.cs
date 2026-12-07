
namespace FoodDeliverySystem;

public class FastFoodFactory : IMealFactory
{
    public IMenuComponent CreateMainDish()
    {
        return new Burger();
    }

    public IMenuComponent CreateSideItem()
    {
        return new Fries();
    }

    public IMenuComponent CreateDrink()
    {
        return new Cola();
    }
}
