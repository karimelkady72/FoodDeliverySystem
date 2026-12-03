namespace FoodDeliverySystem;

/// <summary>
/// Strategy Pattern: Handles Mobile Wallet payment.
/// </summary>
public class MobileWalletPaymentStrategy : IPaymentStrategy
{
    private readonly string _walletNumber;

    public MobileWalletPaymentStrategy(string walletNumber)
    {
        _walletNumber = walletNumber;
    }

    public bool Pay(double finalAmount)
    {
        Console.WriteLine("[Mobile Wallet] Transferred " + finalAmount.ToString("F2") + " EGP from wallet " + _walletNumber + ".");
        return true;
    }
}