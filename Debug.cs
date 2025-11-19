// using System;
// class Debug
// {
//     static void Main(string[] args)
//     {
//         // Ask the user to input marks
//         Console.Write("Enter marks: ");
//         string marksInput = Console.ReadLine();

//         // Ask the user to input total
//         Console.Write("Enter total: ");
//         string totalInput = Console.ReadLine();

//         // Try to parse the user input into integers
//         bool isMarksValid = int.TryParse(marksInput, out int marks);
//         bool isTotalValid = int.TryParse(totalInput, out int total);

//         // Check if the input is valid and total is not zero
//         if (!isMarksValid || !isTotalValid || total == 0)
//         {
//             Console.WriteLine("Invalid input. Please enter integers only, and total cannot be 0.");
//             return;
//         }

//         // Breakpoint 1: Before calculation
//         // Calculate percentage
//         // Reason for incorrect output in previous version:
//         // If we write 'double percentage = marks / total * 100;'
//         // then marks and total are both integers, so 'marks / total' performs
//         // integer division which truncates the decimal part.
//         // For example, 45 / 50 = 0 as integer division, and 0 * 100 = 0
//         // Casting marks to double ensures floating-point division:
//         double percentage = (double)marks / total * 100;
//         // Breakpoint 2: After calculation

//         // Print the calculated percentage
//         Console.WriteLine("Percentage: " + percentage);
//     }
// }
