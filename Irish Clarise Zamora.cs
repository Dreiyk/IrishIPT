using System;
using System.Collections.Generic;

namespace EmployeeTimeRecord
{
    // Abstract base class for time zone handling
    abstract class OfficeLocation
    {
        public abstract string Name { get; }
        public abstract TimeZoneInfo TimeZone { get; }
    }

    class PhilippinesOffice : OfficeLocation
    {
        public override string Name => "Philippines";
        public override TimeZoneInfo TimeZone => TimeZoneInfo.FindSystemTimeZoneById("Singapore Standard Time");
    }

    class USOffice : OfficeLocation
    {
        public override string Name => "United States";
        public override TimeZoneInfo TimeZone => TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
    }

    class IndiaOffice : OfficeLocation
    {
        public override string Name => "India";
        public override TimeZoneInfo TimeZone => TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
    }

    class Employee
    {
        public string EmployeeNumber { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public DateTime TimeIn { get; set; }
        public DateTime TimeOut { get; set; }
    }

    class Program
    {
        static Dictionary<string, Employee> EmployeeTimeinTimeoutRecord = new Dictionary<string, Employee>();

        static void Main()
        {
            Console.Write("Enter Employee Number: ");
            string empNum = Console.ReadLine();

            Console.Write("Enter Employee Name: ");
            string empName = Console.ReadLine();

            Console.Write("Which office are you located? (Philippines, United States, India): ");
            string location = Console.ReadLine();

            OfficeLocation office;
            switch (location.Trim().ToLower())
            {
                case "philippines": office = new PhilippinesOffice(); break;
                case "united states": office = new USOffice(); break;
                case "india": office = new IndiaOffice(); break;
                default:
                    Console.WriteLine("Invalid location!");
                    return;
            }

            DateTime utcNow = DateTime.UtcNow;
            DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcNow, office.TimeZone);

            Console.WriteLine($"\nYou clocked in at:");
            Console.WriteLine($"Date: {localTime:MM/dd/yy}");
            Console.WriteLine($"Time: {localTime:hh:mm:ss tt}\n");

            Employee emp = new Employee
            {
                EmployeeNumber = empNum,
                Name = empName,
                Location = office.Name,
                TimeIn = localTime
            };

            EmployeeTimeinTimeoutRecord[empNum] = emp;

            Console.WriteLine("Employee Log:");
            Console.WriteLine($"Name: {emp.Name}");
            Console.WriteLine($"Location: {emp.Location}");
            Console.WriteLine($"Time-In: {emp.TimeIn:MM/dd/yy hh:mm:ss tt}\n");

            // Simulate Time Out (for demo)
            Console.Write("Press any key when time-out... ");
            Console.ReadKey();

            Console.WriteLine("\nEntering Time-Out Record...");
            emp.TimeOut = DateTime.Now; // just uses system time for demo

            double totalHours = (emp.TimeOut - emp.TimeIn).TotalHours;
            string note = "";

            if (Math.Abs(totalHours - 9) < 0.01)
                note = "";
            else if (totalHours < 9)
                note = $"Early Out. Hours left: {9 - totalHours:F1}";
            else
                note = $"Overtime. Hours extended: {totalHours - 9:F1}";

            Console.WriteLine("\n--- TIMESHEET SUMMARY ---");
            Console.WriteLine($"Employee: {emp.Name}");
            Console.WriteLine($"Office: {emp.Location}");
            Console.WriteLine($"Time In: {emp.TimeIn:MM/dd/yy hh:mm:ss tt}");
            Console.WriteLine($"Time Out: {emp.TimeOut:MM/dd/yy hh:mm:ss tt}");
            Console.WriteLine($"Total Hours: {totalHours:F1}");
            Console.WriteLine($"Note: {note}");
        }
    }
}