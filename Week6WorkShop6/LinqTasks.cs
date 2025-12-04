using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week6WorkShop6
{
    internal class LinqTasks
    {
        // 1. Selecting / Projection
        public static void SquareNumbers()
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
            var squared = numbers.Select(n => n * n);

            Console.WriteLine("Squared Numbers:");
            foreach (var n in squared)
            {
                Console.WriteLine(n);
            }
        }

        // Book class for task 2
        public class Book
        {
            public string Title { get; set; }
            public decimal Price { get; set; }
        }

        // 2. Filtering (Where)
        public static void FilterPremiumBooks()
        {
            List<Book> books = new List<Book>
            {
                new Book { Title = "C# Programming", Price = 850 },
                new Book { Title = "Advanced Python", Price = 1200 },
                new Book { Title = "Data Structures", Price = 1500 },
                new Book { Title = "Beginner Java", Price = 700 }
            };

            var premiumBooks = books.Where(b => b.Price > 1000);

            Console.WriteLine("\nPremium Books (Price > 1000):");
            foreach (var b in premiumBooks)
            {
                Console.WriteLine($"{b.Title} - Rs. {b.Price}");
            }
        }

        // Student class for task 3
        public class Student
        {
            public string Name { get; set; }
        }

        // 3. Sorting
        public static void SortScholarshipStudents()
        {
            List<Student> students = new List<Student>
            {
                new Student{ Name = "Pawal Karki" },
                new Student{ Name = "Mandeep Basnet" },
                new Student{ Name = "Roshana Karki" },
                new Student{ Name = "Himanshu Sharma" },
                new Student{ Name = "Arya Ghimere" },
                new Student{ Name = "Sonam Rai" },
                new Student{ Name = "Kushal Tamang" },
                new Student{ Name = "Amit Tamang" },
                new Student{ Name = "Rumina Rai" },
                new Student{ Name = "Prerna Rai" }
            };

            var sorted = students.OrderBy(s => s.Name);

            Console.WriteLine("\nSorted Scholarship Students:");
            foreach (var s in sorted)
            {
                Console.WriteLine(s.Name);
            }
        }
    }
}
