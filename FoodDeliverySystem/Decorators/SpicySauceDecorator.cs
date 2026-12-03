namespace FoodDeliverySystem;

/// <summary>
/// Concrete Decorator: Adds spicy signature sauce to a meal item.
/// </summary>
public class SpicySauceDecorator : MealDecorator
{
    public SpicySauceDecorator(IMenuComponent item) : base(item)
    {
    }

    public override string GetName()
    {
        return _wrappedItem.GetName() + " + Spicy Sauce";
    }

    public override string GetDescription()
    {
        return _wrappedItem.GetDescription() + ", drizzled with spicy chili sauce";
    }

    public override double GetPrice()
    {
        return _wrappedItem.GetPrice() + 10.0;
    }
}