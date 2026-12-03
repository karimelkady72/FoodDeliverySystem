namespace FoodDeliverySystem;

/// <summary>
/// Base Decorator Pattern: Wraps an IMenuComponent to dynamically add extras and pricing.
/// </summary>
public abstract class MealDecorator : IMenuComponent
{
    protected readonly IMenuComponent _wrappedItem;

    protected MealDecorator(IMenuComponent item)
    {
        _wrappedItem = item;
    }

    public virtual string GetName()
    {
        return _wrappedItem.GetName();
    }

    public virtual string GetDescription()
    {
        return _wrappedItem.GetDescription();
    }

    public virtual double GetPrice()
    {
        return _wrappedItem.GetPrice();
    }
}