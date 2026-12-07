using System;
namespace FoodDeliverySystem;
public interface IOrderBuilder
{
    void BuildOrderID();
    void BuildItem(IMenuComponent item);
    void BuildDeliveryAddress(string address);
    void BuildNotes(string notes);
    void BuildPayment(IPaymentStrategy payment);
    void BuildDiscount(IDiscountStrategy discount);
    Order Build();

}
