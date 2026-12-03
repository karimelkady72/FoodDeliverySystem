namespace FoodDeliverySystem;

/// <summary>
/// Strategy Pattern: Standard pricing with no discount applied.
/// </summary>
public class NoDiscountStrategy : IDiscountStrategy
{
    public double ApplyDiscount(double totalAmount)
    {
        return totalAmount;
    }
}