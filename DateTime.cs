// class DateTimeSpan
// {
//     static void Main()
//     {
//         // Create a DateTime variable for my birthdate
//         DateTime birthDate = new DateTime(2004, 12, 27); 

//         // Create another DateTime variable for the current date and time
//         DateTime currentDate = DateTime.Now;

//         // Calculating the age using TimeSpan
//         TimeSpan ageSpan = currentDate - birthDate;
//         int ageInYears = (int)(ageSpan.Days / 365.25);

//         // Print garako birthdate, current date, and age
//         Console.WriteLine("My Birthdate: " + birthDate.ToShortDateString());
//         Console.WriteLine("Current Date: " + currentDate.ToShortDateString());
//         Console.WriteLine("My Age: " + ageInYears + " years");

//         // Add 10 days to the birthdate
//         DateTime newDate = birthDate.AddDays(10);
//         Console.WriteLine("Birthdate + 10 days: " + newDate.ToShortDateString());
//     }
// }
