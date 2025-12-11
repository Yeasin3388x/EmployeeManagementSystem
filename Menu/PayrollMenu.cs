using System;
using EmployeeManagementSystem.Services;

namespace EmployeeManagementSystem.Menus
{
    public static class PayrollMenu
    {
        public static void Run(PayrollService svc)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Payroll Menu ===");
                Console.WriteLine("1. Calculate Monthly Salary");
                Console.WriteLine("2. Print Salary Slip");
                Console.WriteLine("0. Back");
                Console.Write("Choice: ");
                var c = Console.ReadLine();
                if (c == "0") break;

                switch (c)
                {
                    case "1":
                        Calculate(svc);
                        break;
                    case "2":
                        PrintSlip(svc);
                        break;
                    default:
                        Console.WriteLine("Invalid. Press Enter.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        private static void Calculate(PayrollService svc)
        {
            Console.Write("Enter employee ID: ");
            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Invalid ID. Press Enter."); Console.ReadLine(); return;
            }
            try
            {
                var monthly = svc.CalculateMonthlySalary(id);
                Console.WriteLine($"Monthly salary: {monthly:C}");
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Employee not found.");
            }
            Console.WriteLine("Press Enter."); Console.ReadLine();
        }

        private static void PrintSlip(PayrollService svc)
        {
            Console.Write("Enter employee ID: ");
            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Invalid ID. Press Enter."); Console.ReadLine(); return;
            }
            var slip = svc.GenerateSalarySlip(id);
            Console.WriteLine(slip);
            Console.WriteLine("Press Enter."); Console.ReadLine();
        }
    }
}
