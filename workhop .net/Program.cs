//task 1


//namespace workhop_.net
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            Rectangle r1 = new Rectangle(4, 2);
//            Rectangle r2 = new Rectangle(6, 3);
//            Rectangle r3 = new Rectangle(10, 5);

//            Console.WriteLine("Example 1:");
//            Console.WriteLine($"Area: {r1.Area()}");
//            Console.WriteLine($"Perimeter: {r1.Perimeter()}");

//            Console.WriteLine("\nExample 2:");
//            Console.WriteLine($"Area: {r2.Area()}");
//            Console.WriteLine($"Perimeter: {r2.Perimeter()}");

//            Console.WriteLine("\nExample 3:");
//            Console.WriteLine($"Area: {r3.Area()}");
//            Console.WriteLine($"Perimeter: {r3.Perimeter()}");
//        }
//    }
//}




// task 2

//using System;

//namespace DelegateExample
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            // Integer operations using Calculate delegate
//            Calculate calcAdd = Delegates.AddNumbers;
//            Calculate calcSubtract = Delegates.SubtractNumbers;

//            int a = 12, b = 7;
//            Console.WriteLine($"Add {a} + {b} = {calcAdd(a, b)}");
//            Console.WriteLine($"Subtract {a} - {b} = {calcSubtract(a, b)}");

//            Console.WriteLine();

//            // Discount operations using DiscountStrategy delegate
//            double originalPrice = 150;
//            DiscountStrategy festival = Delegates.FestivalDiscount;
//            DiscountStrategy seasonal = Delegates.SeasonalDiscount;
//            DiscountStrategy none = Delegates.NoDiscount;

//            Console.WriteLine($"Original Price: {originalPrice}");
//            Console.WriteLine($"Festival Discount: {festival(originalPrice)}");
//            Console.WriteLine($"Seasonal Discount: {seasonal(originalPrice)}");
//            Console.WriteLine($"No Discount: {none(originalPrice)}");
//        }
//    }
//}



//task 2.1

//using System;

//namespace DiscountApp
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            double originalPrice = 250;

//            // Calling CalculateFinalPrice with predefined discount methods
//            Console.WriteLine("Using predefined discount strategies:");
//            Console.WriteLine($"Festival Discount: {PriceCalculator.CalculateFinalPrice(originalPrice, PriceCalculator.FestivalDiscount)}");
//            Console.WriteLine($"Seasonal Discount: {PriceCalculator.CalculateFinalPrice(originalPrice, PriceCalculator.SeasonalDiscount)}");
//            Console.WriteLine($"No Discount: {PriceCalculator.CalculateFinalPrice(originalPrice, PriceCalculator.NoDiscount)}");

//            Console.WriteLine();

//            // Calling CalculateFinalPrice with a lambda expression (30% discount)
//            Console.WriteLine("Using lambda expression (30% discount):");
//            Console.WriteLine($"Final Price: {PriceCalculator.CalculateFinalPrice(originalPrice, price => price * 0.7)}");
//        }
//    }
//}



//task 3

//using System;

//namespace FuncExample
//{
//    internal class Program
//    {
//        // Method that accepts an array and a condition delegate
//        static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
//        {
//            foreach (var number in numbers)
//            {
//                if (condition(number))
//                {
//                    Console.WriteLine(number);
//                }
//            }
//        }

//        static void Main(string[] args)
//        {
//            int[] numbers = { 3, 4, 7, 10, 12, 15, 20 };

//            // Print only even numbers
//            Console.WriteLine("Even Numbers:");
//            ProcessNumbers(numbers, n => n % 2 == 0);

//            Console.WriteLine();

//            // Print only numbers greater than 10
//            Console.WriteLine("Numbers greater than 10:");
//            ProcessNumbers(numbers, n => n > 10);
//        }
//    }
//}



//task 4

using System;
using System.Collections.Generic;
using System.Linq;

namespace LINQExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // --- 1. Selecting / Projection ---
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
            var squaredNumbers = numbers.Select(n => n * n).ToList();

            Console.WriteLine("Squared Numbers:");
            foreach (var sq in squaredNumbers)
            {
                Console.WriteLine(sq);
            }

            Console.WriteLine("\n-----------------\n");

            // --- 2. Filtering (Where) ---
            List<Book> books = new List<Book>
            {
                new Book { Title = "C# Basics", Price = 800 },
                new Book { Title = "Advanced C#", Price = 1200 },
                new Book { Title = "LINQ in Action", Price = 1500 },
                new Book { Title = "Database Systems", Price = 950 }
            };

            var premiumBooks = books.Where(b => b.Price > 1000).ToList();

            Console.WriteLine("Premium Books (Price > 1000):");
            foreach (var book in premiumBooks)
            {
                Console.WriteLine($"{book.Title} - Rs. {book.Price}");
            }

            Console.WriteLine("\n-----------------\n");

            // --- 3. Sorting (OrderBy / OrderByDescending) ---
            List<Student> students = new List<Student>
            {
                new Student { Name = "Sita", GPA = 3.9 },
                new Student { Name = "Ram", GPA = 3.8 },
                new Student { Name = "Hari", GPA = 3.95 },
                new Student { Name = "Gita", GPA = 3.7 }
            };

            var sortedStudents = students.OrderBy(s => s.Name).ToList();

            Console.WriteLine("Students Sorted Alphabetically:");
            foreach (var student in sortedStudents)
            {
                Console.WriteLine(student.Name);
            }
        }
    }
}
