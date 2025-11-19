// using System;
// enum DayType
// {
//     Weekday,
//     Weekend
// }

// public record Book(string title, string author, double price);

// class Program
// {
//     static void Main(string[] args)
//     {
//         Console.Write("Enter the day: ");
//         string inputDay = Console.ReadLine()?.Trim();

//         DayType dayType = (inputDay == "Friday" || inputDay == "Saturday") ? DayType.Weekend : DayType.Weekday;
//         Console.WriteLine("It is: " + dayType);

//         Book book1 = new Book("C# Programming", "keshab sigdel", 29.99);
//         Book book2 = book1 with { title = "Advanced C#", price = 39.99 };

//         Console.WriteLine("\nFirst Book Object:");
//         Console.WriteLine(book1);

//         var (title, author, price) = book2;
//         Console.WriteLine("\nSecond Book Object Deconstructed:");
//         Console.WriteLine("Title: " + title);
//         Console.WriteLine("Author: " + author);
//         Console.WriteLine("Price: " + price);
//     }
// }
