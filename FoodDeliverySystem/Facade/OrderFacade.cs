using System;
using System.Collections.Generic;

namespace FoodDeliverySystem;

public enum MealCategory
{
    Healthy,
    FastFood
}

public class OrderSummaryFormatter
{
    public string Format(Order order)
    {
        return "Order " + order.OrderId +
               "  Subtotal: " + order.SubTotal().ToString("F2") +
               "  Discount: -" + order.DiscountAmount().ToString("F2") +
               "  VAT:" + order.VATCalculator().ToString("F2") +
               "  Final:" + order.FinalPrice().ToString("F2");
    }
}

public class OrderFacade
{
    private readonly OrderDirector _director;
    private readonly OrderSummaryFormatter _formatter;
    private readonly Dictionary<MealCategory, IMealFactory> _factories;

    public OrderFacade()
    {
        _director = new OrderDirector();
        _formatter = new OrderSummaryFormatter();
        _factories = new Dictionary<MealCategory, IMealFactory>
        {
            { MealCategory.Healthy, new HealthyFactory() },
            { MealCategory.FastFood, new FastFoodFactory() }
        };
    }

    public Meal CreateMealFromCategory(MealCategory category)
    {
        IMealFactory factory = _factories[category];

        Meal meal = new Meal(category + " Meal", category + " combo meal");
        meal.Add(factory.CreateMainDish());
        meal.Add(factory.CreateSideItem());
        meal.Add(factory.CreateDrink());

        return meal;
    }

    public IMenuComponent AddExtraCheese(IMenuComponent item) => new ExtraCheeseDecorator(item);
    public IMenuComponent AddExtraTomya(IMenuComponent item) => new ExtraTomyaDecorator(item);
    public IMenuComponent UpgradeToLarge(IMenuComponent item) => new LargeSizeDecorator(item);
    public IMenuComponent AddSpicySauce(IMenuComponent item) => new SpicySauceDecorator(item);

    public Order PlaceCompleteOrder(
        IMenuComponent item,
        string address,
        IPaymentStrategy payment,
        IDiscountStrategy? discount = null,
        string notes = "")
    {
        if (item == null) throw new ArgumentNullException(nameof(item));
        if (payment == null) throw new ArgumentNullException(nameof(payment));
        if (string.IsNullOrWhiteSpace(address)) throw new ArgumentException("Delivery address is required.", nameof(address));

        discount ??= new NoDiscountStrategy();

        OrderDetails details = new OrderDetails
        {
            Item = item,
            Address = address,
            Notes = notes,
            Payment = payment,
            Discount = discount
        };

        Order order = _director.ConstructOrder(new DeliveryOrderBuilder(), details);

        if (!payment.Pay(order.FinalPrice()))
        {
            throw new InvalidOperationException("Payment failed. Order was not added.");
        }

        OrderManager.Instance().AddOrder(order);
        return order;
    }

    public Order? GetOrder(int orderId) => OrderManager.Instance().GetOrderByID(orderId);
    public List<Order> GetAllOrders() => OrderManager.Instance().GetAllOrders();
    public string FormatOrderSummary(Order order) => _formatter.Format(order);
}