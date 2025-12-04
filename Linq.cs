// using System;
// using System.Collections.Generic;
// using System.Linq;

// class Linq
// {
//     static void Main(string[] args)
//     {
//         // 1. Aggregation Operators - Supermarket Cashier Sales
//         List<CashierSales> salesList = new List<CashierSales>
//         {
//             new CashierSales { CashierName = "Sunita", SalesAmount = 5000 },
//             new CashierSales { CashierName = "Ramesh", SalesAmount = 3500 },
//             new CashierSales { CashierName = "Kamal", SalesAmount = 7000 },
//             new CashierSales { CashierName = "Asha", SalesAmount = 2000 }
//         };

//         int totalCashiers = salesList.Count();
//         double totalSales = salesList.Sum(s => s.SalesAmount);
//         double highestSale = salesList.Max(s => s.SalesAmount);
//         double lowestSale = salesList.Min(s => s.SalesAmount);
//         double averageSale = salesList.Average(s => s.SalesAmount);

//         Console.WriteLine("=== Aggregation Results ===");
//         Console.WriteLine("Total Cashiers: " + totalCashiers);
//         Console.WriteLine("Total Sales: " + totalSales);
//         Console.WriteLine("Highest Sale: " + highestSale);
//         Console.WriteLine("Lowest Sale: " + lowestSale);
//         Console.WriteLine("Average Sale: " + averageSale);

//         // 2. Quantifier Operators (Any / All)
//         List<Applicant> applicants = new List<Applicant>
//         {
//             new Applicant { Name = "Sujan", Age = 19 },
//             new Applicant { Name = "Rekha", Age = 17 },
//             new Applicant { Name = "Samir", Age = 22 },
//             new Applicant { Name = "Nisha", Age = 16 }
//         };

//         bool anyUnder18 = applicants.Any(a => a.Age < 18);
//         bool allAbove16 = applicants.All(a => a.Age > 16);

//         Console.WriteLine("\n=== Quantifier Results ===");
//         Console.WriteLine("Any applicant under 18? " + anyUnder18);
//         Console.WriteLine("Are all applicants above 16? " + allAbove16);


//         // 3. Element Operators (First, Last, FirstOrDefault)

//         List<Music> songs = new List<Music>
//         {
//             new Music { Title = "Song A", DurationSec = 150 },  // 2.5 min
//             new Music { Title = "Song B", DurationSec = 240 },  // 4 min
//             new Music { Title = "Song C", DurationSec = 320 },  // 5.3 min
//             new Music { Title = "Song D", DurationSec = 180 }   // 3 min
//         };

//         var firstSong = songs.First();
//         var lastSong = songs.Last();
//         var firstAbove4Minutes = songs.First(s => s.DurationSec > 240); // >4 min
//         var firstAbove10Minutes = songs.FirstOrDefault(s => s.DurationSec > 600); // safe result

//         Console.WriteLine("\n=== Element Operator Results ===");
//         Console.WriteLine("First Song: " + firstSong.Title);
//         Console.WriteLine("Last Song: " + lastSong.Title);
//         Console.WriteLine("First Song > 4 minutes: " + firstAbove4Minutes.Title);

//         Console.WriteLine("First Song > 10 minutes: " +
//             (firstAbove10Minutes != null ? firstAbove10Minutes.Title : "None Found"));
//     }
// }


// // For Aggregation
// class CashierSales
// {
//     public string CashierName { get; set; }
//     public double SalesAmount { get; set; }
// }

// // For Quantifier Operators
// class Applicant
// {
//     public string Name { get; set; }
//     public int Age { get; set; }
// }

// // For Element Operators
// class Music
// {
//     public string Title { get; set; }
//     public int DurationSec { get; set; }
// }
