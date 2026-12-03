namespace FoodDeliverySystem;

/// <summary>
/// Concrete Decorator: Adds extra melted cheddar cheese to a meal item.
/// </summary>
public class ExtraCheeseDecorator : MealDecorator
{
    public ExtraCheeseDecorator(IMenuComponent item) : base(item)
    {
    }

    public override string GetName()
    {
        return _wrappedItem.GetName() + " + Extra Cheese";
    }

    public override string GetDescription()
    {
        return _wrappedItem.GetDescription() + ", topped with extra cheddar cheese";
    }

    public override double GetPrice()
    {
        return _wrappedItem.GetPrice() + 15.0;
    }
}