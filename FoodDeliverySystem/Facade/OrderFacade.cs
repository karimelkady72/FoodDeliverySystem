using System;
using System.Collections.Generic;

namespace FoodDeliverySystem;

public enum MealCategory
{
    Healthy,
    FastFood
}

/// <summary>
/// Facade Pattern is Single entry point that hides Factory , Decorator ,
/// Builder , Strategy and Singleton behind simple methods.
/// </summary>
public class OrderFacade
{
    private readonly OrderDirector _director;

    public OrderFacade()
    {
        _director = new OrderDirector();
    }

    public Meal CreateMealFromCategory(MealCategory category)
    {
        IMealFactory factory;

        if (category == MealCategory.Healthy)
        {
            factory = new HealthyFactory();
        }
        else
        {
            factory = new FastFoodFactory();
        }

        Meal meal = new Meal(category + " Meal", category + " combo meal");
        meal.Add(factory.CreateMainDish());
        meal.Add(factory.CreateSideItem());
        meal.Add(factory.CreateDrink());

        return meal;
    }


    public IMenuComponent AddExtraCheese(IMenuComponent item)
    {
        return new ExtraCheeseDecorator(item);
    }

    public IMenuComponent AddExtraTomya(IMenuComponent item)
    {
        return new ExtraTomyaDecorator(item);
    }

    public IMenuComponent UpgradeToLarge(IMenuComponent item)
    {
        return new LargeSizeDecorator(item);
    }

    public IMenuComponent AddSpicySauce(IMenuComponent item)
    {
        return new SpicySauceDecorator(item);
    }

    public Order PlaceCompleteOrder(
        IMenuComponent item,
        string address,
        IPaymentStrategy payment,
        IDiscountStrategy? discount = null,
        string notes = "")
    {

        if (item == null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        if (payment == null)
        {
            throw new ArgumentNullException(nameof(payment));
        }

        if (string.IsNullOrWhiteSpace(address))
        {
            throw new ArgumentException("Delivery address is required.", nameof(address));
        }

        if (discount == null)
        {
            discount = new NoDiscountStrategy();
        }

        OrderDetails details = new OrderDetails
        {
            Item = item,
            Address = address,
            Notes = notes,
            Payment = payment,
            Discount = discount
        };

        Order order = _director.ConstructOrder(new DeliveryOrderBuilder(), details);

        bool paid = payment.Pay(order.FinalPrice());
        if (!paid)
        {
            throw new InvalidOperationException("Payment failed. Order was not added.");
        }

        OrderManager.Instance().AddOrder(order);
        return order;
    }


    public Order? GetOrder(int orderId)
    {
        return OrderManager.Instance().GetOrderByID(orderId);
    }

    public List<Order> GetAllOrders()
    {
        return OrderManager.Instance().GetAllOrders();
    }

    public string FormatOrderSummary(Order order)
    {
        return "Order " + order.OrderId +
               "  Subtotal: " + order.SubTotal().ToString("F2") +
               "  Discount: -" + order.DiscountAmount().ToString("F2") +
               "  VAT:" + order.VATCalculator().ToString("F2") +
               "  Final:" + order.FinalPrice().ToString("F2");
    }
}