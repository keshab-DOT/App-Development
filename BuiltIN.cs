// using System;

// // Define the DiscountStrategy delegate
// delegate double DiscountStrategy(double price);

// class Program
// {
//     // Define the FestivalDiscount method (20% off)
//     static double FestivalDiscount(double price)
//     {
//         return price * 0.8;
//     }

//     // Define the SeasonalDiscount method (10% off)
//     static double SeasonalDiscount(double price)
//     {
//         return price * 0.9;
//     }

//     // Define the NoDiscount method (no discount)
//     static double NoDiscount(double price)
//     {
//         return price;
//     }

//     // 2.1 Create the CalculateFinalPrice method
//     static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
//     {
//         return strategy(originalPrice);
//     }

//     static void Main(string[] args)
//     {
//         // Prompt the user to insert the original price
//         Console.Write("Enter the original price: ");
//         double originalPrice;
        
//         // Read and parse the input
//         while (!double.TryParse(Console.ReadLine(), out originalPrice))
//         {
//             Console.Write("Invalid input. Please enter a valid price: ");
//         }

//         // 2.2 Call CalculateFinalPrice with each discount strategy
//         Console.WriteLine("\nApplying discount strategies:");
        
//         double finalPrice = CalculateFinalPrice(originalPrice, FestivalDiscount);
//         Console.WriteLine("Festival Discount (20% off): " + finalPrice);

//         finalPrice = CalculateFinalPrice(originalPrice, SeasonalDiscount);
//         Console.WriteLine("Seasonal Discount (10% off): " + finalPrice);

//         finalPrice = CalculateFinalPrice(originalPrice, NoDiscount);
//         Console.WriteLine("No Discount: " + finalPrice);

//         // 2.3 Call CalculateFinalPrice with a lambda expression for 30% discount
//         Console.WriteLine("\nApplying 30% discount using lambda expression:");
//         finalPrice = CalculateFinalPrice(originalPrice, price => price * 0.7);
//         Console.WriteLine("30% Discount: " + finalPrice);
//     }
// }
