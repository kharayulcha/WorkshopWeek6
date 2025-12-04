using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week6WorkShop6
{
    internal class LinqAdvancedTasks
    {
        public class CashierSales
        {
            public string CashierName { get; set; }
            public double SalesAmount { get; set; }
        }

        public static void CashierAggregation()
        {
            List<CashierSales> sales = new List<CashierSales>
            {
                new CashierSales { CashierName = "Nishant Shakya", SalesAmount = 15000 },
                new CashierSales { CashierName = "Gautam Saha", SalesAmount = 12000 },
                new CashierSales { CashierName = "Kritka Chaudary", SalesAmount = 18000 },
                new CashierSales { CashierName = "Premdeep Rai", SalesAmount = 9000 }
            };

            int totalCashiers = sales.Count();
            double totalSales = sales.Sum(s => s.SalesAmount);
            double highest = sales.Max(s => s.SalesAmount);
            double lowest = sales.Min(s => s.SalesAmount);
            double average = sales.Average(s => s.SalesAmount);

            Console.WriteLine("Aggregation Results:");
            Console.WriteLine($"Total Cashiers: {totalCashiers}");
            Console.WriteLine($"Total Sales: Rs. {totalSales}");
            Console.WriteLine($"Highest Sale: Rs. {highest}");
            Console.WriteLine($"Lowest Sale: Rs. {lowest}");
            Console.WriteLine($"Average Sale: Rs. {average}");
        }
        public class Applicant
        {
            public string Name { get; set; }
            public int Age { get; set; }
        }

        public static void ApplicantQuantifier()
        {
            List<Applicant> applicants = new List<Applicant>
            {
                new Applicant { Name = "Kiran Rai", Age = 17 },
                new Applicant { Name = "Bishal Rai", Age = 19 },
                new Applicant { Name = "Pratima Magar", Age = 22 },
                new Applicant { Name = "Sagar Tandan", Age = 16 }
            };

            bool anyUnder18 = applicants.Any(a => a.Age < 18);
            bool allAbove16 = applicants.All(a => a.Age > 16);

            Console.WriteLine("\nQuantifier Results:");
            Console.WriteLine("Any applicant under 18? " + anyUnder18);
            Console.WriteLine("Are all applicants above 16? " + allAbove16);
        }
        public class Music
        {
            public string Title { get; set; }
            public int DurationSeconds { get; set; }   // duration in seconds
        }

        public static void MusicElementOperators()
        {
            List<Music> songs = new List<Music>
            {
                new Music { Title = "Song A", DurationSeconds = 210 }, // 3:30
                new Music { Title = "Song B", DurationSeconds = 250 }, // 4:10
                new Music { Title = "Song C", DurationSeconds = 360 }, // 6:00
                new Music { Title = "Song D", DurationSeconds = 190 }  // 3:10
            };

            var firstSong = songs.First();
            var lastSong = songs.Last();

            var firstAbove4min = songs.First(s => s.DurationSeconds > 240);  // > 4 minutes

            var safeAbove10min = songs.FirstOrDefault(s => s.DurationSeconds > 600); // >10 minutes

            Console.WriteLine("\nElement Operator Results:");
            Console.WriteLine("First Song: " + firstSong.Title);
            Console.WriteLine("Last Song: " + lastSong.Title);
            Console.WriteLine("First Song above 4 minutes: " + firstAbove4min.Title);
            Console.WriteLine("First Song above 10 minutes (safe): " + (safeAbove10min?.Title ?? "None Found"));
        }
    }
}
