using System;
namespace FoodDeliverySystem;

public class OrderDirector
{
    public Order ConstructOrder(IOrderBuilder builder, OrderDetails details)
    {
        builder.BuildOrderID();
        builder.BuildItem(details.Item);
        builder.BuildDeliveryAddress(details.Address);
        builder.BuildNotes(details.Notes);
        builder.BuildPayment(details.Payment);
        builder.BuildDiscount(details.Discount);

        return builder.Build();
    }

}