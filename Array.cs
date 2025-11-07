// class ArrayMethods
// {
//     static void Main()
//     {
//         // Create an integer array with 5 of my favorite numbers
//         int[] favNumbers = {1, 2, 3, 4, 5 };

//         Console.WriteLine("Original Array:");
//         for (int i = 0; i < favNumbers.Length; i++)
//         {
//             Console.WriteLine(favNumbers[i]);
//         }

//         // Sort the array in ascending order
//         Array.Sort(favNumbers);
//         Console.WriteLine("\nSorted Array (Ascending):");
//         for (int i = 0; i < favNumbers.Length; i++)
//         {
//             Console.WriteLine(favNumbers[i]);
//         }

//         // Reverse the array
//         Array.Reverse(favNumbers);
//         Console.WriteLine("\nReversed Array (Descending):");
//         for (int i = 0; i < favNumbers.Length; i++)
//         {
//             Console.WriteLine(favNumbers[i]);
//         }

//         // Find the index of a specific number
//         int findNum = 15;
//         int index = Array.IndexOf(favNumbers, findNum);

//         if (index != -1)
//         {
//             Console.WriteLine($"\nNumber {findNum} found at index {index}");
//         }
//         else
//         {
//             Console.WriteLine($"\nNumber {findNum} not found in the array");
//         }
//     }
// }
