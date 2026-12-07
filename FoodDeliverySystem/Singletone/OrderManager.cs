using System;
using System.Collections.Generic;
namespace FoodDeliverySystem;
public class OrderManager
{
	private static OrderManager _instance;
	private readonly List<Order> _orders;
	private double _vatRate = 0.14;
    private int _nextOrderID = 1;
    public static OrderManager Instance() 
	{ 
		if (_instance == null)
            _instance = new OrderManager();
		return _instance; 
	}
    private OrderManager()
	{
		_orders = new List<Order>();
	}

	public void AddOrder(Order order) 
	{
		if (order == null)
			throw new ArgumentNullException(nameof(order), "order is empty");

        _orders.Add(order);
	}
	public Order GetOrderByID(int orderID)
	{
		foreach (Order order in _orders)
		{
			if (order.OrderId == orderID)
			{
				return order;
			}
		}
		return null;
	}
    public int GetNextOrderID()
    {
        return _nextOrderID++;
    }
    public List<Order> GetAllOrders() 
	{
		return new List<Order>(_orders);
	}

	public double VATRate
	{
		get { return _vatRate; }
		set
		{
			if (value <0 || value >1)
                throw new ArgumentOutOfRangeException(nameof(value));

            _vatRate = value;
        }
	}

}
