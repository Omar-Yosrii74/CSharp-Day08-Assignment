using System;

namespace Task08_Interfaces
{
    #region Question 1 - IVehicle interface
    public interface IVehicle
    {
        void StartEngine();
        void StopEngine();
    }

    public class Car : IVehicle
    {
        public string Brand { get; set; }

        public Car(string brand) { Brand = brand; }

        public void StartEngine()
        {
            Console.WriteLine($"{Brand} car engine started.");
        }

        public void StopEngine()
        {
            Console.WriteLine($"{Brand} car engine stopped.");
        }
    }

    public class Bike : IVehicle
    {
        public string Model { get; set; }

        public Bike(string model) { Model = model; }

        public void StartEngine()
        {
            Console.WriteLine($"{Model} bike engine started.");
        }

        public void StopEngine()
        {
            Console.WriteLine($"{Model} bike engine stopped.");
        }
    }
    #endregion

    #region Question 2 - Abstract Shape class
    public abstract class Shape
    {
        public abstract double GetArea();

        public void Display()
        {
            Console.WriteLine($"Area = {GetArea():F2}");
        }
    }

    public class RectShape : Shape
    {
        public double W { get; set; }
        public double H { get; set; }

        public RectShape(double w, double h) { W = w; H = h; }

        public override double GetArea() { return W * H; }
    }

    public class CircleShape : Shape
    {
        public double Radius { get; set; }

        public CircleShape(double r) { Radius = r; }

        public override double GetArea() { return Math.PI * Radius * Radius; }
    }
    #endregion

    #region Question 3 - IComparable for Product sorting
    public class Product : IComparable<Product>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }

        public Product(int id, string name, double price)
        {
            Id = id;
            Name = name;
            Price = price;
        }

        public int CompareTo(Product other)
        {
            if (other == null) return 1;
            return Price.CompareTo(other.Price);
        }

        public override string ToString()
        {
            return $"{Name} - ${Price}";
        }
    }
    #endregion

    #region Question 4 - Student with copy constructor
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Grade { get; set; }

        public Student(int id, string name, double grade)
        {
            Id = id;
            Name = name;
            Grade = grade;
        }

        // copy constructor - deep copy
        public Student(Student other)
        {
            Id = other.Id;
            Name = other.Name;
            Grade = other.Grade;
        }

        public override string ToString()
        {
            return $"Student[{Id}] {Name} - Grade: {Grade}";
        }
    }
    #endregion

    #region Question 5 - Explicit interface implementation
    public interface IWalkable
    {
        void Walk();
    }

    public class Robot : IWalkable
    {
        // robot's own Walk method
        public void Walk()
        {
            Console.WriteLine("Robot walking normally.");
        }

        // explicit interface - only callable through IWalkable reference
        void IWalkable.Walk()
        {
            Console.WriteLine("Robot walking via IWalkable interface.");
        }
    }
    #endregion

    #region Question 6 - Account struct with encapsulation
    public struct Account
    {
        private int accountId;
        private string accountHolder;
        private double balance;

        public Account(int id, string holder, double bal)
        {
            accountId = id;
            accountHolder = holder;
            balance = bal;
        }

        public int AccountId
        {
            get { return accountId; }
        }

        public string AccountHolder
        {
            get { return accountHolder; }
            set { accountHolder = value; }
        }

        public double Balance
        {
            get { return balance; }
            set
            {
                if (value >= 0)
                    balance = value;
                else
                    Console.WriteLine("Balance can't be negative.");
            }
        }

        public override string ToString()
        {
            return $"Account #{accountId} | Holder: {accountHolder} | Balance: ${balance}";
        }
    }
    #endregion

    #region Question 7 - ILogger with default implementation
    public interface ILogger
    {
        void Log(string msg)
        {
            Console.WriteLine("[Default Log] " + msg);
        }
    }

    public class ConsoleLogger : ILogger
    {
        // overrides default implementation
        public void Log(string msg)
        {
            Console.WriteLine("[Console] " + msg);
        }
    }
    #endregion

    #region Question 8 - Book with constructor overloading
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }

        // default
        public Book() : this("Unknown Title", "Unknown Author") { }

        // only title
        public Book(string title) : this(title, "Unknown Author") { }

        // both
        public Book(string title, string author)
        {
            Title = title;
            Author = author;
        }

        public override string ToString()
        {
            return $"\"{Title}\" by {Author}";
        }
    }
    #endregion

    internal class Program
    {
        static void Main(string[] args)
        {
            Question1();
            Question2();
            Question3();
            Question4();
            Question5();
            Question6();
            Question7();
            Question8();
        }

        #region Question 1 - IVehicle
        static void Question1()
        {
            Console.WriteLine("=== Question 1 ===");

            IVehicle car = new Car("Toyota");
            IVehicle bike = new Bike("Yamaha");

            car.StartEngine();
            car.StopEngine();

            bike.StartEngine();
            bike.StopEngine();

            Console.WriteLine();
        }
        #endregion

        #region Question 2 - Abstract Shape
        static void Question2()
        {
            Console.WriteLine("=== Question 2 ===");

            Shape r = new RectShape(5, 3);
            Shape c = new CircleShape(4);

            Console.Write("Rectangle: ");
            r.Display();

            Console.Write("Circle: ");
            c.Display();

            Console.WriteLine();
        }
        #endregion

        #region Question 3 - Sort Products
        static void Question3()
        {
            Console.WriteLine("=== Question 3 ===");

            Product[] products = {
                new Product(1, "Laptop", 1200),
                new Product(2, "Phone", 800),
                new Product(3, "Tablet", 400),
                new Product(4, "Watch", 250)
            };

            Array.Sort(products);

            Console.WriteLine("Products sorted by price:");
            foreach (var p in products)
                Console.WriteLine("  " + p);

            Console.WriteLine();
        }
        #endregion

        #region Question 4 - Shallow vs Deep copy
        static void Question4()
        {
            Console.WriteLine("=== Question 4 ===");

            Student original = new Student(1, "Ahmed", 90);

            // shallow copy - just assigns reference
            Student shallowCopy = original;

            // deep copy using copy constructor
            Student deepCopy = new Student(original);

            // change deep copy
            deepCopy.Name = "Changed Name";
            deepCopy.Grade = 50;

            Console.WriteLine("Original: " + original);
            Console.WriteLine("Deep copy: " + deepCopy);
            // original is unchanged

            Console.WriteLine();
        }
        #endregion

        #region Question 5 - Explicit interface
        static void Question5()
        {
            Console.WriteLine("=== Question 5 ===");

            Robot robot = new Robot();
            robot.Walk(); // calls Robot's own Walk

            IWalkable walker = robot;
            walker.Walk(); // calls explicit interface version

            Console.WriteLine();
        }
        #endregion

        #region Question 6 - Account struct
        static void Question6()
        {
            Console.WriteLine("=== Question 6 ===");

            Account acc = new Account(101, "Sara", 5000);
            Console.WriteLine(acc);

            acc.Balance = 7500;
            Console.WriteLine("After update: " + acc);

            acc.Balance = -100; // should show error

            Console.WriteLine();
        }
        #endregion

        #region Question 7 - ILogger default implementation
        static void Question7()
        {
            Console.WriteLine("=== Question 7 ===");

            ConsoleLogger logger = new ConsoleLogger();
            logger.Log("App started");

            // call through interface - still uses ConsoleLogger.Log
            ILogger iLogger = new ConsoleLogger();
            iLogger.Log("Another message");

            Console.WriteLine();
        }
        #endregion

        #region Question 8 - Book constructors
        static void Question8()
        {
            Console.WriteLine("=== Question 8 ===");

            Book b1 = new Book();
            Book b2 = new Book("Clean Code");
            Book b3 = new Book("The Pragmatic Programmer", "David Thomas");

            Console.WriteLine(b1);
            Console.WriteLine(b2);
            Console.WriteLine(b3);

            Console.WriteLine();
        }
        #endregion
    }
}
