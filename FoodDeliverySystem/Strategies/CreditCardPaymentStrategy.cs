namespace FoodDeliverySystem;

/// <summary>
/// Strategy Pattern: Handles Credit/Debit Card payment.
/// </summary>
public class CreditCardPaymentStrategy : IPaymentStrategy
{
    private readonly string _cardHolder;
    private readonly string _cardNumber;

    public CreditCardPaymentStrategy(string cardHolder, string cardNumber)
    {
        _cardHolder = cardHolder;
        _cardNumber = cardNumber;
    }

    public bool Pay(double finalAmount)
    {
        string lastFour = _cardNumber;
        if (_cardNumber.Length >= 4)
        {
            lastFour = _cardNumber.Substring(_cardNumber.Length - 4);
        }

        Console.WriteLine("[Card Payment] Charged " + finalAmount.ToString("F2") + " EGP to " + _cardHolder + " (**** " + lastFour + ").");
        return true;
    }
}