using System;
namespace FoodDeliverySystem;

public class OrderDetails
{
	public required IMenuComponent Item { get; set; }
	public required string Address { get; set; }
	public string Notes { get; set; } = string.Empty;
	public required IPaymentStrategy Payment { get; set; }
	public required IDiscountStrategy Discount { get; set; }
}