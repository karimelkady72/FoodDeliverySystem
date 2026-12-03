namespace FoodDeliverySystem;

/// <summary>
/// Concrete Decorator: Adds extra Tomya to a meal item.
/// </summary>
public class ExtraTomyaDecorator : MealDecorator
{
    public ExtraTomyaDecorator(IMenuComponent item) : base(item)
    {
    }

    public override string GetName()
    {
        return _wrappedItem.GetName() + " + Extra Tomya";
    }

    public override string GetDescription()
    {
        return _wrappedItem.GetDescription() + ", topped with extra Tomya";
    }

    public override double GetPrice()
    {
        return _wrappedItem.GetPrice() + 8.0;
    }
}