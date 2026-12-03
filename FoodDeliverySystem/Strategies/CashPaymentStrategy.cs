namespace FoodDeliverySystem;

/// <summary>
/// Strategy Pattern: Handles Cash on Delivery (COD) payment.
/// </summary>
public class CashPaymentStrategy : IPaymentStrategy
{
    public bool Pay(double finalAmount)
    {
        Console.WriteLine("[Cash Payment] Amount due on delivery: " + finalAmount.ToString("F2") + " EGP.");
        return true;
    }
}