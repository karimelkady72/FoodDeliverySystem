namespace FoodDeliverySystem;

/// <summary>
/// Concrete Decorator: Upgrades meal size to Large.
/// </summary>
public class LargeSizeDecorator : MealDecorator
{
    public LargeSizeDecorator(IMenuComponent item) : base(item)
    {
    }

    public override string GetName()
    {
        return _wrappedItem.GetName() + " (Large)";
    }

    public override string GetDescription()
    {
        return _wrappedItem.GetDescription() + " [Upgraded to Large Size]";
    }

    public override double GetPrice()
    {
        return _wrappedItem.GetPrice() + 25.0;
    }
}