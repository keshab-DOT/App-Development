// using System;
// using System.Collections.Generic;
// using System.Linq;

// class Tour
// {
//     static void Main(string[] args)
//     {
//         // List of Tour Bookings
//         List<TourBooking> tours = new List<TourBooking>
//         {
//             new TourBooking { CustomerName = "Ramesh", Destination = "Dubai", Price = 45000, DurationInDay = 5, IsInternational = true },
//             new TourBooking { CustomerName = "Sita", Destination = "Pokhara", Price = 8000, DurationInDay = 3, IsInternational = false },
//             new TourBooking { CustomerName = "Anil", Destination = "Thailand", Price = 30000, DurationInDay = 6, IsInternational = true },
//             new TourBooking { CustomerName = "Mina", Destination = "Chitwan", Price = 12000, DurationInDay = 4, IsInternational = false },
//             new TourBooking { CustomerName = "Kamal", Destination = "Malaysia", Price = 25000, DurationInDay = 7, IsInternational = true },
//             new TourBooking { CustomerName = "Nita", Destination = "Lumbini", Price = 11000, DurationInDay = 5, IsInternational = false }
//         };

//         // Filter:
//         // 1. Price > 10,000
//         // 2. Duration > 4 days
//         var filteredTours = tours
//             .Where(t => t.Price > 10000 && t.DurationInDay > 4);

//         // Transform (Project):
//         // Create a new list with CustomerName, Destination, Category
//         var report = filteredTours
//             .Select(t => new TourReport
//             {
//                 CustomerName = t.CustomerName,
//                 Destination = t.Destination,
//                 Category = t.IsInternational ? "International" : "Domestic",
//                 Price = t.Price
//             });

//         // Sort:
//         // 1. Domestic first, then International
//         // 2. Then sort by Price ascending
//         var sortedReport = report
//             .OrderBy(r => r.Category == "International") // Domestic = false (0), International = true (1) → Domestic first
//             .ThenBy(r => r.Price)
//             .ToList();

//         // Display in Clean Format
//         Console.WriteLine("=== Tour Summary Report ===\n");

//         foreach (var t in sortedReport)
//         {
//             Console.WriteLine($"Customer   : {t.CustomerName}");
//             Console.WriteLine($"Destination: {t.Destination}");
//             Console.WriteLine($"Category   : {t.Category}");
//             Console.WriteLine($"Price      : Rs. {t.Price}");
//             Console.WriteLine("---------------------------------------");
//         }
//     }
// }

// // Main Class: TourBooking
// class TourBooking
// {
//     public string CustomerName { get; set; }
//     public string Destination { get; set; }
//     public double Price { get; set; }
//     public int DurationInDay { get; set; }
//     public bool IsInternational { get; set; }
// }

// // Projection Class: TourReport
// class TourReport
// {
//     public string CustomerName { get; set; }
//     public string Destination { get; set; }
//     public string Category { get; set; }
//     public double Price { get; set; }
// }
