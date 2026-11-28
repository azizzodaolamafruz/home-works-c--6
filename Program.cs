using System;
using System.Collections.Generic;
using System.Linq;

abstract class Shape
{
    protected string description;

    protected Shape(string description) => this.description = description;

    public abstract double CalculateArea();

    public virtual void PrintDescription() =>
        Console.WriteLine($"Shape: {description}");
}

class Rectangle : Shape
{
    private double length;
    private double width;

    public Rectangle(double length, double width) : base("Rectangle")
    {
        this.length = length;
        this.width = width;
    }

    public override double CalculateArea() => length * width;

    public override void PrintDescription() =>
        Console.WriteLine($"{description}: length = {length}, width = {width}, area = {CalculateArea():F2}");
}

class Circle : Shape
{
    private double radius;

    public Circle(double radius) : base("Circle") => this.radius = radius;

    public override double CalculateArea() => Math.PI * radius * radius;

    public override void PrintDescription() =>
        Console.WriteLine($"{description}: radius = {radius}, area = {CalculateArea():F2}");
}

interface IMovable
{
    void MoveLeft();
    void MoveRight();
}

class Car : IMovable
{
    private string color;
    private double speed;
    private string model;

    public Car(string color, double speed, string model)
    {
        this.color = color;
        this.speed = speed;
        this.model = model;
    }

    public void MoveLeft() =>
        Console.WriteLine($"Car {model} ({color}) is moving left at {speed} km/h.");

    public void MoveRight() =>
        Console.WriteLine($"Car {model} ({color}) is moving right at {speed} km/h.");
}

class Bus : IMovable
{
    private string color;
    private double speed;
    private string model;

    public Bus(string color, double speed, string model)
    {
        this.color = color;
        this.speed = speed;
        this.model = model;
    }

    public void MoveLeft() =>
        Console.WriteLine($"Bus {model} ({color}) is moving left at {speed} km/h.");

    public void MoveRight() =>
        Console.WriteLine($"Bus {model} ({color}) is moving right at {speed} km/h.");
}

class BankAccount
{
    public int AccountNumber { get; set; }
    public string Owner { get; set; }
    private decimal balance;

    public BankAccount(int accountNumber, string owner, decimal initialBalance = 0m)
    {
        AccountNumber = accountNumber;
        Owner = owner;
        balance = initialBalance;
    }

    public void TopUp(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Top-up amount must be positive.");
            return;
        }
        balance += amount;
        Console.WriteLine($"Deposited {amount:C}.");
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Withdrawal amount must be positive.");
            return;
        }
        if (amount > balance)
        {
            Console.WriteLine("Insufficient funds.");
            return;
        }
        balance -= amount;
        Console.WriteLine($"Withdrew {amount:C}.");
    }

    public void PrintStatement()
    {
        Console.WriteLine("--- Account Statement ---");
        Console.WriteLine($"Account number: {AccountNumber}");
        Console.WriteLine($"Owner: {Owner}");
        Console.WriteLine($"Balance: {balance:C}");
    }
}

class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int PublicationYear { get; set; }

    public Book() { }

    public Book(string title, string author, int publicationYear)
    {
        Title = title;
        Author = author;
        PublicationYear = publicationYear;
    }

    public override string ToString() => $"\"{Title}\" by {Author} ({PublicationYear})";
}

class Library
{
    public string Name { get; set; }
    public List<Book> Books { get; set; } = new List<Book>();

    public Library() { }

    public Library(string name) => Name = name;

    public void AddBook(Book book) => Books.Add(book);

    public void RemoveBook(Book book) => Books.Remove(book);

    public Book SearchBook(string title) =>
        Books.FirstOrDefault(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Task 1 ===");
        List<Shape> shapes = new List<Shape> { new Rectangle(4, 5), new Circle(3) };
        foreach (Shape s in shapes) s.PrintDescription();

        Console.WriteLine("\n=== Task 2 ===");
        List<IMovable> vehicles = new List<IMovable>
        {
            new Car("Red", 60, "Toyota"),
            new Bus("Yellow", 40, "Volvo")
        };
        foreach (IMovable v in vehicles)
        {
            v.MoveLeft();
            v.MoveRight();
        }

        Console.WriteLine("\n=== Task 3 ===");
        BankAccount account = new BankAccount(1001, "Alice", 100m);
        account.TopUp(250m);
        account.Withdraw(80m);
        account.Withdraw(1000m);
        account.PrintStatement();

        Console.WriteLine("\n=== Task 4 ===");
        Library library = new Library("City Library");
        Book b1 = new Book("1984", "George Orwell", 1949);
        Book b2 = new Book("Dune", "Frank Herbert", 1965);
        library.AddBook(b1);
        library.AddBook(b2);

        Book found = library.SearchBook("dune");
        Console.WriteLine(found != null ? $"Found: {found}" : "Not found.");

        library.RemoveBook(b2);
        Console.WriteLine(library.SearchBook("Dune") == null ? "Dune was removed." : "Dune still exists.");
    }
}