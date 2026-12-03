namespace FoodDeliverySystem;

public interface IMenuComponent
{
    string GetName();
    string GetDescription();
    double GetPrice();
}


public interface IMealFactory
{
    IMenuComponent CreateMainDish();
    IMenuComponent CreateSideItem();
    IMenuComponent CreateDrink();
}

public interface IDiscountStrategy
{
    double ApplyDiscount(double totalAmount);
}

public interface IPaymentStrategy
{
    bool Pay(double finalAmount);
}