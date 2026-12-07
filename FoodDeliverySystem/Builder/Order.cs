using System;
using System.Collections.Generic;
namespace FoodDeliverySystem;
public class Order
{
	private int _orderID;
    private List<IMenuComponent> _items = new List<IMenuComponent>();
    private string _deliveryAddress;
	private string _costumerNotes;
	private IDiscountStrategy _discount;
	private IPaymentStrategy _payment;

    public int OrderId
    {
        get { return _orderID; }
    }
    public void SetOrderID(int orderID)
    {
        _orderID = orderID;
    }

    public void AddItem(IMenuComponent item)
    {
        _items.Add(item);
    }

    public void SetDeliveryAddress(string deliveryAddress)
    {
        _deliveryAddress = deliveryAddress;
    }

    public void SetNotes(string customerNotes)
    {
        _costumerNotes = customerNotes;
    }

    public void SetDiscount(IDiscountStrategy discount)
    {
        _discount = discount;
    }

    public void SetPayment(IPaymentStrategy payment)
    {
        _payment = payment;
    }


    public double SubTotal()
	{
		double subTotal =0;
		for (int i = 0; i < _items.Count; i++)
			subTotal += _items[i].GetPrice();
        
		return subTotal;
	}
	public double DiscountAmount ()
	{
		double originalPrice = SubTotal();
		double priceWithDiscount= _discount.ApplyDiscount(originalPrice);
		double discountAmount = originalPrice-priceWithDiscount;

		return discountAmount;

	}

    public double VATCalculator()
    {

        double Vat = (SubTotal() - DiscountAmount()) * OrderManager.Instance().VATRate;
		return Vat;
    }

    public double FinalPrice()
	{
		double finalPrice = SubTotal() - DiscountAmount() + VATCalculator();
		return finalPrice;

    }

}
