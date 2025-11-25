// using System;

// namespace ConsoleApp1
// {
//     public class Vehicle
//     {
//         public string Brand { get; set; }
//         public int Speed { get; set; }

//         public void Start()
//         {
//             Console.WriteLine($"{Brand} has started.");
//         }

//         public void Stop()
//         {
//             Console.WriteLine($"{Brand} has stopped.");
//         }

//         public virtual void DisplayInfo()
//         {
//             Console.WriteLine($"Brand: {Brand}");
//             Console.WriteLine($"Speed: {Speed} km/h");
//         }
//     }
// }

// namespace ConsoleApp1
// {
//     public class Car : Vehicle
//     {
//         public int Seats { get; set; }

//         public override void DisplayInfo()
//         {
//             base.DisplayInfo();
//             Console.WriteLine($"Seats: {Seats}");
//         }
//     }
// }


// namespace ConsoleApp1
// {
//     public class Motorcycle : Vehicle
//     {
//         public bool HasCarrier { get; set; }

//         public override void DisplayInfo()
//         {
//             base.DisplayInfo();
//             Console.WriteLine($"Has Carrier: {HasCarrier}");
//         }
//     }
// }