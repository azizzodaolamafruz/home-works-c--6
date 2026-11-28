using System;
using System.Collections.Generic;
using System.Linq;

abstract class Employee
{
    protected string name;

    protected Employee(string name) => this.name = name;

    public abstract double CalculateSalary();

    public virtual void PrintDetails() =>
        Console.WriteLine($"Employee: {name}, Salary: {CalculateSalary():C}");
}

class Manager : Employee
{
    private double baseSalary;
    private double bonus;

    public Manager(string name, double baseSalary, double bonus) : base(name)
    {
        this.baseSalary = baseSalary;
        this.bonus = bonus;
    }

    public override double CalculateSalary() => baseSalary + bonus;

    public override void PrintDetails() =>
        Console.WriteLine($"Manager {name}: base = {baseSalary:C}, bonus = {bonus:C}, total = {CalculateSalary():C}");
}

class Developer : Employee
{
    private double monthlyRate;

    public Developer(string name, double monthlyRate) : base(name) =>
        this.monthlyRate = monthlyRate;

    public override double CalculateSalary() => monthlyRate;

    public override void PrintDetails() =>
        Console.WriteLine($"Developer {name}: monthly rate = {monthlyRate:C}");
}
interface IPlayable
{
    void Play();
    void Pause();
}

class Song : IPlayable
{
    private string title;
    private string artist;
    private double duration;

    public Song(string title, string artist, double duration)
    {
        this.title = title;
        this.artist = artist;
        this.duration = duration;
    }

    public void Play() =>
        Console.WriteLine($"Playing song \"{title}\" by {artist} ({duration} min).");

    public void Pause() =>
        Console.WriteLine($"Song \"{title}\" paused.");
}

class VideoClip : IPlayable
{
    private string title;
    private double duration;
    private string resolution;

    public VideoClip(string title, double duration, string resolution)
    {
        this.title = title;
        this.duration = duration;
        this.resolution = resolution;
    }

    public void Play() =>
        Console.WriteLine($"Playing video \"{title}\" ({resolution}, {duration} min).");

    public void Pause() =>
        Console.WriteLine($"Video \"{title}\" paused.");
}

class Wallet
{
    public int WalletId { get; set; }
    public string Owner { get; set; }
    private decimal balance;

    public Wallet(int walletId, string owner, decimal initialBalance = 0m)
    {
        WalletId = walletId;
        Owner = owner;
        balance = initialBalance;
    }

    public void AddFunds(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Amount to add must be positive.");
            return;
        }
        balance += amount;
        Console.WriteLine($"Added {amount:C}.");
    }

    public void Spend(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Amount to spend must be positive.");
            return;
        }
        if (amount > balance)
        {
            Console.WriteLine("Insufficient funds.");
            return;
        }
        balance -= amount;
        Console.WriteLine($"Spent {amount:C}.");
    }

    public void PrintStatement()
    {
        Console.WriteLine("--- Wallet Statement ---");
        Console.WriteLine($"Wallet ID: {WalletId}");
        Console.WriteLine($"Owner: {Owner}");
        Console.WriteLine($"Balance: {balance:C}");
    }
}

class Product
{
    public string Name { get; set; }
    public string Category { get; set; }
    public double Price { get; set; }

    public Product() { }

    public Product(string name, string category, double price)
    {
        Name = name;
        Category = category;
        Price = price;
    }

    public override string ToString() => $"{Name} ({Category}) - {Price:C}";
}

class Store
{
    public string Name { get; set; }
    public List<Product> Products { get; set; } = new List<Product>();

    public Store() { }

    public Store(string name) => Name = name;

    public void AddProduct(Product product) => Products.Add(product);

    public void RemoveProduct(Product product) => Products.Remove(product);

    public Product SearchProduct(string name) =>
        Products.FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Task 1 ===");
        List<Employee> employees = new List<Employee>
        {
            new Manager("Anna", 3000, 500),
            new Developer("Bob", 2800)
        };
        foreach (Employee e in employees) e.PrintDetails();

        Console.WriteLine("\n=== Task 2 ===");
        List<IPlayable> media = new List<IPlayable>
        {
            new Song("Imagine", "John Lennon", 3.5),
            new VideoClip("Trailer", 2.0, "1080p")
        };
        foreach (IPlayable m in media)
        {
            m.Play();
            m.Pause();
        }

        Console.WriteLine("\n=== Task 3 ===");
        Wallet wallet = new Wallet(501, "Chris", 100m);
        wallet.AddFunds(200m);
        wallet.Spend(50m);
        wallet.Spend(1000m);
        wallet.PrintStatement();

        Console.WriteLine("\n=== Task 4 ===");
        Store store = new Store("Corner Shop");
        Product p1 = new Product("Milk", "Dairy", 1.50);
        Product p2 = new Product("Bread", "Bakery", 2.00);
        store.AddProduct(p1);
        store.AddProduct(p2);

        Product found = store.SearchProduct("bread");
        Console.WriteLine(found != null ? $"Found: {found}" : "Not found.");

        store.RemoveProduct(p2);
        Console.WriteLine(store.SearchProduct("Bread") == null ? "Bread was removed." : "Bread still exists.");
    }
}
