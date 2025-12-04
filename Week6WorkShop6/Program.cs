using System;

namespace Week6WorkShop6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ----- Rectangle Example -----
            Rectangle rec = new Rectangle();
            rec.Length = 20.0;
            rec.Breadth = 2.2;
            Console.WriteLine(rec.showinfo());
            Console.WriteLine(rec.showperimeter());

            // ----- Delegate Example: Add + Subtract -----
            Calculate.Calc calc;

            calc = Calculate.Add;
            Console.WriteLine("Addition: " + calc(10, 5));

            calc = Calculate.Subtract;
            Console.WriteLine("Subtraction: " + calc(10, 5));

            // ----- Discount Delegate Example -----
            Calculate.DiscountStrategy ds;

            ds = Calculate.FestivalDiscount;
            Console.WriteLine("Festival Discount: " + ds(1000));

            ds = Calculate.SeasonalDiscount;
            Console.WriteLine("Seasonal Discount: " + ds(1000));

            ds = Calculate.NoDiscount;
            Console.WriteLine("No Discount: " + ds(1000));
            Console.ReadLine();

            // Discount //
            double originalPrice = 1000;

            Console.WriteLine("Using CalculateFinalPrice (Festival): " +
                CalculateFinalPrice.GetFinalPrice(originalPrice, Calculate.FestivalDiscount));

            Console.WriteLine("Using CalculateFinalPrice (Seasonal): " +
                CalculateFinalPrice.GetFinalPrice(originalPrice, Calculate.SeasonalDiscount));

            Console.WriteLine("Using CalculateFinalPrice (No Discount): " +
                CalculateFinalPrice.GetFinalPrice(originalPrice, Calculate.NoDiscount));

            Console.WriteLine("Using CalculateFinalPrice (30% Lambda Discount): " +
                CalculateFinalPrice.GetFinalPrice(originalPrice, p => p - (p * 0.30)));
            // Method calling//
            int[] nums = { 3, 8, 12, 5, 20, 7, 15 };

            Console.WriteLine("Even Numbers:");
            NumberProcessor.ProcessNumbers(nums, n => n % 2 == 0);

            Console.WriteLine("Numbers Greater Than 10:");
            NumberProcessor.ProcessNumbers(nums, n => n > 10);

            LinqTasks.SquareNumbers();
            LinqTasks.FilterPremiumBooks();
            LinqTasks.SortScholarshipStudents();

            LinqAdvancedTasks.CashierAggregation();
            LinqAdvancedTasks.ApplicantQuantifier();
            LinqAdvancedTasks.MusicElementOperators();

           TravelBookings.ProjectAndSortTours();


        }
    }
}
