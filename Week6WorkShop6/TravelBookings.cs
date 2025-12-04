using System;
using System.Linq;
using System.Collections.Generic;

namespace Week6WorkShop6
{
    internal class TravelBookings
    {
        // Object class for a tour booking
        public class Booking
        {
            public string CustomerName { get; set; }
            public string Destination { get; set; }
            public double Price { get; set; }
            public int DurationInDay { get; set; }
            public bool IsInternational { get; set; }
        }

        // Object class for projected result
        public class BookingSummary
        {
            public string CustomName { get; set; }
            public string Destination { get; set; }
            public string Category { get; set; }
            public double Price { get; set; }
        }

        // Method to filter, project and sort
        public static void ProjectAndSortTours()
        {
            List<Booking> bookings = new List<Booking>
            {
                new Booking { CustomerName = "Sita", Destination = "Pokhara", Price = 8000, DurationInDay = 3, IsInternational = false },
                new Booking { CustomerName = "Rohan", Destination = "Kathmandu", Price = 12000, DurationInDay = 5, IsInternational = false },
                new Booking { CustomerName = "Alisha", Destination = "Bangkok", Price = 25000, DurationInDay = 6, IsInternational = true },
                new Booking { CustomerName = "Manish", Destination = "Chitwan", Price = 7000, DurationInDay = 4, IsInternational = false },
                new Booking { CustomerName = "Pratima", Destination = "Delhi", Price = 15000, DurationInDay = 3, IsInternational = true }
            };

            // Filter tours above 10,000
            var filteredTours = bookings.Where(b => b.Price > 10000);

            // Project into a new list with Category
            var projected = filteredTours.Select(b => new BookingSummary
            {
                CustomName = b.CustomerName,
                Destination = b.Destination,
                Category = b.IsInternational ? "International" : "Domestic",
                Price = b.Price
            });

            
            var sorted = projected
                .OrderBy(b => b.Category)    // Domestic comes first alphabetically
                .ThenBy(b => b.Price);

            // Display results
            Console.WriteLine("\nProjected and Sorted Tours:");
            foreach (var b in sorted)
            {
                Console.WriteLine($"Name: {b.CustomName}, Destination: {b.Destination}, Category: {b.Category}, Price: Rs. {b.Price}");
            }
        }
    }
}
