using System;
using System.Collections.Generic;
using System.Text;

namespace FoodDeliverySystem;


public class MenuItem : IMenuComponent
{
    private string name;
    private string description;
    private double price;

    public MenuItem(string name, string description, double price)
    {
        this.name = name;
        this.description = description;
        this.price = price;
    }

    public string GetName()
    {
        return name;
    }

    public string GetDescription()
    {
        return description;
    }

    public double GetPrice()
    {
        return price;
    }
}