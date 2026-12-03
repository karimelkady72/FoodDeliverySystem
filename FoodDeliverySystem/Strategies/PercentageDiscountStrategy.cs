namespace FoodDeliverySystem;

/// <summary>
/// Strategy Pattern: Applies a percentage-based discount.
/// </summary>
public class PercentageDiscountStrategy : IDiscountStrategy
{
    private readonly double _percentage;

    public PercentageDiscountStrategy(double percentage)
    {
        _percentage = percentage;
    }

    public double ApplyDiscount(double totalAmount)
    {
        if (_percentage <= 0 || _percentage > 100)
        {
            return totalAmount;
        }

        double discountValue = totalAmount * (_percentage / 100.0);
        return totalAmount - discountValue;
    }
}