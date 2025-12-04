/**
1. Create a delegate named Calculate that accepts two integers and returns an integer.
Write two methods: Add() and Subtract().
Use the delegate to call both methods.

2. Define a delegate named DiscountStrategy that takes a price (double) 
and returns the discounted price.
FestivalDiscount → 20% off
SeasonalDiscount → 10% off
NoDiscount → returns price as it is
**/

using System;

namespace Week6WorkShop6
{
    internal class Calculate
    {
        // 1. Delegate definition
        public delegate int Calc(int a, int b);

        // Methods for Calc delegate
        public static int Add(int x, int y)
        {
            return x + y;
        }

        public static int Subtract(int x, int y)
        {
            return x - y;
        }

        // 2. Discount Delegate
        public delegate double DiscountStrategy(double price);

        // Discount methods
        public static double FestivalDiscount(double price)
        {
            return price * 0.80;   // 20% off
        }

        public static double SeasonalDiscount(double price)
        {
            return price * 0.90;   // 10% off
        }

        public static double NoDiscount(double price)
        {
            return price;          // no discount
        }
    }
}
