using System;
using System.Collections.Generic;
using System.Text;

namespace FoodDeliverySystem;


using System.Collections.Generic;
using System.Linq;

public class Meal : IMenuComponent
{
    private string name;
    private string description;

    private List<IMenuComponent> items = new List<IMenuComponent>();

    public Meal(string name, string description)
    {
        this.name = name;
        this.description = description;
    }

    public void Add(IMenuComponent item)
    {
        items.Add(item);
    }

    public void Remove(IMenuComponent item)
    {
        items.Remove(item);
    }

    public string GetName()
    {
        return name;
    }

    public string GetDescription()
    {
        return description + ": " +
            string.Join(", ", items.Select(item => item.GetName()));
    }

    public double GetPrice()
    {
        return items.Sum(item => item.GetPrice());
    }
}

