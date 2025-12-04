using System;

namespace Week6WorkShop6
{
    // Declare delegate OUTSIDE the class
    public delegate double DiscountStrategy(double originalPrice);

    internal class CalculateFinalPrice
    {
        public CalculateFinalPrice()
        {
        }

        // 2.1 Method that calculates the final price using a delegate
        public static double GetFinalPrice(double originalPrice, DiscountStrategy strategy)
        {
            return strategy(originalPrice);
        }

        // Example discount strategies
        public static double TenPercentDiscount(double price)
        {
            return price - (price * 0.10);
        }

        public static double TwentyPercentDiscount(double price)
        {
            return price - (price * 0.20);
        }

        public static double FiftyPercentDiscount(double price)
        {
            return price - (price * 0.50);
        }
    }
}
