// using System;
// using System.Collections.Generic;
// using System.Linq;

// class Program
// {
//     static void Main(string[] args)
//     {

//         // 1. Selecting / Projection (Square each number)
//         List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

//         var squaredNumbers = numbers.Select(n => n * n);

//         Console.WriteLine("Squared Numbers:");
//         foreach (var num in squaredNumbers)
//         {
//             Console.WriteLine(num);
//         }


  
//         // 2. Filtering (Where) – Books priced above Rs. 1000
//         List<Book> books = new List<Book>
//         {
//             new Book { Title = "C# in Depth", Price = 1500 },
//             new Book { Title = "The Alchemist", Price = 800 },
//             new Book { Title = "Clean Code", Price = 1800 },
//             new Book { Title = "Rich Dad Poor Dad", Price = 900 }
//         };

//         var premiumBooks = books.Where(b => b.Price > 1000);

//         Console.WriteLine("\nPremium Books (Price > Rs. 1000):");
//         foreach (var book in premiumBooks)
//         {
//             Console.WriteLine(book.Title + " - Rs." + book.Price);
//         }


       
//         // 3. Sorting (OrderBy) – Students sorted alphabetically
//         List<Student> students = new List<Student>
//         {
//             new Student { Name = "Rita" },
//             new Student { Name = "Kamal" },
//             new Student { Name = "Aarav" },
//             new Student { Name = "Binod" },
//             new Student { Name = "Suman" },
//             new Student { Name = "Nikita" },
//             new Student { Name = "Umesh" },
//             new Student { Name = "Deepak" },
//             new Student { Name = "Prakash" },
//             new Student { Name = "Laxmi" }
//         };

//         var sortedStudents = students.OrderBy(s => s.Name);

//         Console.WriteLine("\nStudents Sorted Alphabetically:");
//         foreach (var student in sortedStudents)
//         {
//             Console.WriteLine(student.Name);
//         }
//     }
// }

// // Book class
// class Book
// {
//     public string Title { get; set; }
//     public int Price { get; set; }
// }

// // Student class
// class Student
// {
//     public string Name { get; set; }
// }
