namespace FoodDeliverySystem;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Order Details ===");

        var facade = new OrderFacade();

        Meal meal = facade.CreateMealFromCategory(MealCategory.FastFood);
        IMenuComponent customizedMeal = facade.AddExtraCheese(facade.AddSpicySauce(meal));

        Order order = facade.PlaceCompleteOrder(
            item: customizedMeal,
            address: "Cairo - Nasr City",
            payment: new CashPaymentStrategy(),
            discount: new PercentageDiscountStrategy(10),
            notes: "Extra napkins"
        );

        Console.WriteLine(facade.FormatOrderSummary(order));
        Console.WriteLine($"Total Orders Stored: {facade.GetAllOrders().Count}");
    }
}