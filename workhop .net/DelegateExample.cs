using System;

namespace DelegateExample
{
    // Delegate that takes two integers and returns an integer
    public delegate int Calculate(int x, int y);

    // Delegate that takes a price and returns discounted price
    public delegate double DiscountStrategy(double price);

    // Class containing methods for both delegates
    public class Delegates
    {
        // Methods for Calculate delegate
        public static int AddNumbers(int x, int y) => x + y;
        public static int SubtractNumbers(int x, int y) => x - y;

        // Methods for DiscountStrategy delegate
        public static double FestivalDiscount(double price) => price * 0.8;   // 20% off
        public static double SeasonalDiscount(double price) => price * 0.9;   // 10% off
        public static double NoDiscount(double price) => price;               // no discount
    }
}
