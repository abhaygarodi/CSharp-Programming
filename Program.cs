namespace SimpleCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            double num1, num2, result = 0;
            char operation;

            Console.WriteLine("=== Simple Calculator ===\n");

            // Take first number
            Console.Write("Enter first number: ");
            num1 = Convert.ToDouble(Console.ReadLine());

            // Take operator
            Console.Write("Enter operator (+, -, *, /): ");
            operation = Convert.ToChar(Console.ReadLine());

            // Take second number
            Console.Write("Enter second number: ");
            num2 = Convert.ToDouble(Console.ReadLine());

            // Perform calculation based on operator
            switch (operation)
            {
                case '+':
                    result = num1 + num2;
                    break;

                case '-':
                    result = num1 - num2;
                    break;

                case '*':
                    result = num1 * num2;
                    break;

                case '/':
                    if (num2 != 0)
                        result = num1 / num2;
                    else
                    {
                        Console.WriteLine("Error: Division by zero is not allowed!");
                        return;
                    }
                    break;

                default:
                    Console.WriteLine("Invalid operator entered!");
                    return;
            }

            // Display result
            Console.WriteLine($"\nResult: {num1} {operation} {num2} = {result}");
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
--------------------------------------------------------------------------------------------------------------
using System;

namespace MulticastDelegateExample
{
    // Declare delegate
    public delegate void MyDelegate(int x, int y);

    class Program
    {
        // Methods for delegate
        static void Add(int a, int b)
        {
            Console.WriteLine($"Addition: {a + b}");
        }

        static void Sub(int a, int b)
        {
            Console.WriteLine($"Subtraction: {a - b}");
        }

        static void Main(string[] args)
        {
            // Create delegate instance
            MyDelegate del = Add;
            del += Sub; // Multicast — adds another method

            // Call both methods
            del(20, 10);

            Console.ReadKey();
        }
    }
}
----------------------------------------------------------------------------------------------------------
using System;

namespace EvenOdd
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number: ");
            int num = Convert.ToInt32(Console.ReadLine());

            if (num % 2 == 0)
                Console.WriteLine($"{num} is Even.");
            else
                Console.WriteLine($"{num} is Odd.");

            Console.ReadKey();
        }
    }
}
----------------------------------------------------------------------------------------------------------------
using System;

namespace GenericDelegateExample
{
    // Generic delegate
    public delegate bool CheckNumber<T>(T num);

    class Program
    {
        static void Main(string[] args)
        {
            CheckNumber<int> isEven = n => n % 2 == 0;

            Console.Write("Enter a number: ");
            int num = Convert.ToInt32(Console.ReadLine());

            if (isEven(num))
                Console.WriteLine($"{num} is Even.");
            else
                Console.WriteLine($"{num} is Odd.");

            Console.ReadKey();
        }
    }
}
---------------------------------------------------------------------------------------------------------------
using System;

namespace InterfaceAreaExample
{
    interface IShape
    {
        double CalculateArea();
    }

    class Circle : IShape
    {
        public double Radius { get; set; }
        public Circle(double r) => Radius = r;

        public double CalculateArea() => Math.PI * Radius * Radius;
    }

    class Square : IShape
    {
        public double Side { get; set; }
        public Square(double s) => Side = s;

        public double CalculateArea() => Side * Side;
    }

    class Triangle : IShape
    {
        public double Base { get; set; }
        public double Height { get; set; }
        public Triangle(double b, double h)
        {
            Base = b;
            Height = h;
        }

        public double CalculateArea() => 0.5 * Base * Height;
    }
    class Program
    {
        static void Main(string[] args)
        {
            IShape circle = new Circle(5);
            IShape square = new Square(4);
            IShape triangle = new Triangle(6, 3);

            Console.WriteLine($"Area of Circle: {circle.CalculateArea()}");
            Console.WriteLine($"Area of Square: {square.CalculateArea()}");
            Console.WriteLine($"Area of Triangle: {triangle.CalculateArea()}");

            Console.ReadKey();
        }
    }
}
--------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;

namespace DependencyInjectionDesignPattern
{
    public class Employee
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
    }

    public class EmployeeDAL
    {
        public List<Employee> SelectAllEmployees()
        {
            return new List<Employee>
            {
                new Employee() { ID = 1, Name = "Pranaya", Department = "IT" },
                new Employee() { ID = 2, Name = "Kumar", Department = "HR" },
                new Employee() { ID = 3, Name = "Rout", Department = "Payroll" }
            };
        }
    }

    // Business Layer
    public class EmployeeBL
    {
        private readonly EmployeeDAL _employeeDAL;

        // Constructor Dependency Injection
        public EmployeeBL(EmployeeDAL employeeDAL)
        {
            _employeeDAL = employeeDAL;
        }

        public List<Employee> GetAllEmployees()
        {
            return _employeeDAL.SelectAllEmployees();
        }
    }

    // Presentation Layer
    class Program
    {
        static void Main(string[] args)
        {
            // Inject dependency
            EmployeeDAL empDAL = new EmployeeDAL();
            EmployeeBL empBL = new EmployeeBL(empDAL);

            List<Employee> employees = empBL.GetAllEmployees();

            Console.WriteLine("=== Employee List ===");
            foreach (var emp in employees)
            {
                Console.WriteLine($"ID: {emp.ID}, Name: {emp.Name}, Department: {emp.Department}");
            }

            Console.ReadKey();
        }
    }
}
