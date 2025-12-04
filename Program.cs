// using System;
// using System.ComponentModel;
// namespace consoleapp1
// {
//     // Define the DiscountStrategy delegate
//     delegate double DiscountStrategy(double price);
//     class Program
//     {
//         public static void Main(string[] args)
//         {
//             // //Task 1
//             // operators opt1 = new operators();
//             // Console.WriteLine("Task 1");
//             // Console.WriteLine("\nAddition: " + opt1.Addition(3, 4));
//             // Console.WriteLine("Subtraction: " + opt1.Subtract(10, 4));
//             // Console.WriteLine("Multiplication: " + opt1.Multiply(2.5, 3));
//             // Console.WriteLine("Division: " + opt1.Divide(10, 2));


//             // opt1.OddEvenFinder(7);
//             // Console.WriteLine("\nTask 2");

//             // NullOperators obj2 = new NullOperators();
//             // obj2.PerformNullChecks();

//             //wee4 task 1
//             // Student s1 = new Student();
//             // Student s2 = new Student();

//             // s1.name = "Keshab";
//             // s1.age = 21;
//             // s1.address = "Itahari";

//             // s2.name = "Bibek";
//             // s2.age = 22;
//             // s2.address = "Itahari";

//             // Console.WriteLine("Student 1 Details:");
//             // Console.WriteLine("Name: " + s1.name);
//             // Console.WriteLine("Age: " + s1.age);
//             // Console.WriteLine("Address: " + s1.address);

//             // Console.WriteLine("\nStudent 2 Details:");
//             // Console.WriteLine("Name: " + s2.name);
//             // Console.WriteLine("Age: " + s2.age);
//             // Console.WriteLine("Address: " + s2.address);

//             // Console.WriteLine("\nSchool Name (Static Field): " + Student.schoolName);


//             // week 4 task 2
//             // Calculator calc = new Calculator();

//             // calc.PrintWelcome();

//             // int sum = calc.Add(10, 20);
//             // Console.WriteLine("Addition: " + sum);

//             // int product1 = calc.Multiply(5, 3);
//             // Console.WriteLine("Multiplication (5*3): " + product1);

//             // int product2 = calc.Multiply(7);
//             // Console.WriteLine("Multiplication (7*1, default): " + product2);


//             // week 4 task 3
//             // Parameter demo = new Parameter();

//             // int value = 5;
//             // demo.Increase(ref value);
//             // Console.WriteLine("After Increase: " + value);

//             // string fullname;
//             // demo.GetFullName(out fullname);
//             // Console.WriteLine("Full Name: " + fullname);

//             // int total = demo.SumAll(1, 2, 3, 4, 5);
//             // Console.WriteLine("Sum of all numbers: " + total);

//             // week 4 task 4
//             // Player player1 = new Player();
//             // Player player2 = new Player("keshab", 5, 100);

//             // Console.WriteLine("Player 1 Details:");
//             // Console.WriteLine("Name: " + player1.playerName);
//             // Console.WriteLine("Level: " + player1.level);
//             // Console.WriteLine("Health: " + player1.health);

//             // Console.WriteLine("\nPlayer 2 Details:");
//             // Console.WriteLine("Name: " + player2.playerName);
//             // Console.WriteLine("Level: " + player2.level);
//             // Console.WriteLine("Health: " + player2.health);

//             // Week 5 Task 2
//             // Create Car object
//             // Car car = new Car();
//             // car.Brand = "HILUX";
//             // car.Speed = 120;
//             // car.Seats = 5;

//             // // Create Motorcycle object
//             // Motorcycle moto = new Motorcycle();
//             // moto.Brand = "Benali";
//             // moto.Speed = 80;
//             // moto.HasCarrier = true;

//             // // Demonstrate code reusability
//             // Console.WriteLine("\n--- Car Info ---");
//             // car.Start();
//             // car.DisplayInfo();
//             // car.Stop();

//             // Console.WriteLine("\n--- Motorcycle Info ---");
//             // moto.Start();
//             // moto.DisplayInfo();
//             // moto.Stop();

//             // Week 5 Task 3
//             // Nepali Teacher object
//             // NepaliTeacher nep = new NepaliTeacher();
//             // nep.Name = "Keshab sigdel";
//             // nep.Teaching();
//             // nep.SalaryInfo();

//             // Console.WriteLine();

//             // // English Teacher
//             // EnglishTeacher eng = new EnglishTeacher();
//             // eng.Name = "Bibek sigdel";
//             // eng.Teaching(); 
//             // eng.SalaryInfo();

//             // Week 5 task 4
//             // Printer p = new Printer();

//             // // Caling overloaded methods
//             // p.Print("Kaizoku ne orewa naru!");
//             // p.Print(12345);
//             // p.Print("Printing multiple times!", 3);

//             // Week 5 Task 5 with its sub tasks
//             // ElectronicsStore store = new ElectronicsStore();

//             // // Create devices
//             // Laptop laptop = new Laptop("Dell", 10000);
//             // Smartphone phone = new Smartphone("Samsung", 5000);

//             // // Add devices to store
//             // store.AddDevice(laptop);
//             // store.AddDevice(phone);

//             // // Show all devices with details and special methods
//             // store.ShowAllDeviceDetails();
//         }

//         //Custome delegent week 6 task 2 
//         // 2.1 Method that accepts original price + delegate strategy
//         static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
//         {
//             return strategy(originalPrice);
//         }

//         // Define the FestivalDiscount method (20% off)
//         static double FestivalDiscount(double price)
//         {
//             return price * 0.8;
//         }

//         // Define the SeasonalDiscount method (10% off)
//         static double SeasonalDiscount(double price)
//         {
//             return price * 0.9;
//         }

//         // Define the NoDiscount method (no discount)
//         static double NoDiscount(double price)
//         {
//             return price;
//         }

//         static void Main(string[] args)
//         {
//             // Prompt the user to insert the original price
//             Console.Write("Enter the original price: ");
//             double originalPrice;

//             // Read and parse the input
//             while (!double.TryParse(Console.ReadLine(), out originalPrice))
//             {
//                 Console.Write("Invalid input. Please enter a valid price: ");
//             }

//             // --- Using your original calls ---

//             Console.WriteLine("\n=== Using Direct Delegate Calls ===");

//             DiscountStrategy discount = FestivalDiscount;
//             double discountedPrice = discount(originalPrice);
//             Console.WriteLine("Festival Discount (20% off): " + discountedPrice);

//             discount = SeasonalDiscount;
//             discountedPrice = discount(originalPrice);
//             Console.WriteLine("Seasonal Discount (10% off): " + discountedPrice);

//             discount = NoDiscount;
//             discountedPrice = discount(originalPrice);
//             Console.WriteLine("No Discount: " + discountedPrice);


//             // --- Using CalculateFinalPrice as required ---

//             Console.WriteLine("\n=== Using CalculateFinalPrice Method ===");

//             Console.WriteLine("Festival Discount (20% off): " +
//                 CalculateFinalPrice(originalPrice, FestivalDiscount));

//             Console.WriteLine("Seasonal Discount (10% off): " +
//                 CalculateFinalPrice(originalPrice, SeasonalDiscount));

//             Console.WriteLine("No Discount: " +
//                 CalculateFinalPrice(originalPrice, NoDiscount));

//             // 2.3 Lambda expression discount (30%)
//             Console.WriteLine("30% Discount (Lambda): " +
//                 CalculateFinalPrice(originalPrice, p => p * 0.7));
//         }
//     }
// }
