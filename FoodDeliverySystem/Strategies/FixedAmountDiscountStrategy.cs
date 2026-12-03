namespace FoodDeliverySystem;

/// <summary>
/// Strategy Pattern: Deducts a fixed discount amount when order meets minimum threshold.
/// </summary>
public class FixedAmountDiscountStrategy : IDiscountStrategy
{
    private readonly double _discountAmount;
    private readonly double _minimumOrder;

    public FixedAmountDiscountStrategy(double discountAmount, double minimumOrder = 100.0)
    {
        _discountAmount = discountAmount;
        _minimumOrder = minimumOrder;
    }

    public double ApplyDiscount(double totalAmount)
    {
        if (totalAmount < _minimumOrder)
        {
            return totalAmount;
        }

        double result = totalAmount - _discountAmount;
        if (result < 0)
        {
            return 0;
        }

        return result;
    }
}