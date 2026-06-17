using System;
using System.Collections.Generic;
using System.Linq;

class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }

    public Product(int id, string name, decimal price)
    {
        Id = id;
        Name = name;
        Price = price;
    }

    public string GetInfo()
    {
        return $"{Id}: {Name} - {Price} грн";
    }
}

class Program
{
    static void Main()
    {
        var products = new List<Product>
        {
            new Product(1, "Клавіатура", 850),
            new Product(2, "Миша", 450),
            new Product(3, "Монітор", 6200),
            new Product(4, "Навушники", 1200)
        };

        Console.WriteLine("Всі товари:");
        foreach (var p in products)
        {
            Console.WriteLine(p.GetInfo());
        }

        var expensive = products.Where(p => p.Price > 1000).ToList();
        var names = products.Select(p => p.Name).ToList();
        var sorted = products.OrderBy(p => p.Price).ToList();

        int count = products.Count(p => p.Price > 1000);
        decimal total = products.Sum(p => p.Price);

        Console.WriteLine("\nТовари дорожчі за 1000 грн:");
        foreach (var p in expensive)
        {
            Console.WriteLine(p.GetInfo());
        }

        Console.WriteLine("\nНазви товарів:");
        foreach (var name in names)
        {
            Console.WriteLine(name);
        }

        Console.WriteLine("\nСортування за ціною:");
        foreach (var p in sorted)
        {
            Console.WriteLine(p.GetInfo());
        }

        Console.WriteLine($"\nДорогих товарів: {count}");
        Console.WriteLine($"Загальна вартість: {total} грн");
    }
}