using System;
namespace FoodDeliverySystem;

public class DeliveryOrderBuilder : IOrderBuilder
{
    private Order order = new Order();
	
    public void BuildOrderID() 
    {
        order.SetOrderID(OrderManager.Instance().GetNextOrderID());
    }
    public void BuildItem(IMenuComponent item) 
    {
        order.AddItem(item);
    }
    public void BuildDeliveryAddress(string address) 
    {
        order.SetDeliveryAddress(address);
    }
    public void BuildNotes(string notes)
    {
        order.SetNotes(notes);
    }
    public void BuildPayment(IPaymentStrategy payment)
    {
        order.SetPayment(payment);
    }
    public void BuildDiscount(IDiscountStrategy discount)
    {
        order.SetDiscount(discount);
    }
    public Order Build() 
    {
        return order;
    }


}
