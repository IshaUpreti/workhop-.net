using System;

namespace DiscountApp
{
    // Delegate for discount strategy
    public delegate double DiscountStrategy(double price);

    public class PriceCalculator
    {
        // Predefined discount methods
        public static double FestivalDiscount(double price) => price * 0.8;   // 20% off
        public static double SeasonalDiscount(double price) => price * 0.9;   // 10% off
        public static double NoDiscount(double price) => price;               // no discount

        // Method that accepts a delegate to calculate final price
        public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy) =>
            strategy(originalPrice);
    }
}
