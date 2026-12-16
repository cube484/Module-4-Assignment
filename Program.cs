
namespace program
{
    using static System.Console;
    using System;

    internal class Program
    {
        static void Main(string[] args)
        {
            decimal total = 0;

            WriteLine("Welcome to the Doctor's Office!");
            WriteLine("1. Doctor - Sick Appointment");
            WriteLine("2. Doctor - Check-up");

            Write("Select an appointment: ");
            string choice = ReadLine() ?? "";

            switch (choice)
            {
                case "1":

                    WriteLine("Sick Appointment");

                    Write("Child or adult: ");
                    string patient = (ReadLine() ?? "").ToLower();

                    if (patient == "child")
                    {
                        total = 50;
                    }
                    else if (patient == "adult")
                    {
                        total = 75;
                    }
                    else
                    {
                        WriteLine("Invalid patient type.");
                        return;
                    }

                    Write("Did you have labs done? (yes/no): ");
                    string labs = (ReadLine() ?? "").ToLower();

                    if (labs == "yes")
                    {
                        total += 25;
                    }
                    else if (labs == "no")
                    {
                        total += 0;
                    }
                    else
                    {
                        WriteLine("Invalid response.");
                        return;
                    }

                    WriteLine("Total: " + total.ToString("C2"));

                    break;

                case "2":

                    WriteLine("Check-up Appointment");

                    Write("Child or adult: ");
                    string checkup = (ReadLine() ?? "").ToLower();

                    if (checkup == "child")
                    {
                        total = 75;
                    }
                    else if (checkup == "adult")
                    {
                        total = 100;
                    }
                    else
                    {
                        WriteLine("Invalid patient type.");
                        return;
                    }

                    WriteLine("Total: " + total.ToString("C2"));

                    break;

                default:

                    WriteLine("Invalid menu selection.");
                    break;
            }
        }
    }
}
