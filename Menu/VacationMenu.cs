using System;
using EmployeeManagementSystem.Services;

namespace EmployeeManagementSystem.Menus
{
    public static class VacationMenu
    {
        public static void Run(VacationService svc)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Vacation Menu ===");
                Console.WriteLine("1. Add Vacation Days");
                Console.WriteLine("2. Show Vacation Days");
                Console.WriteLine("0. Back");
                Console.Write("Choice: ");
                var c = Console.ReadLine();
                if (c == "0") break;

                switch (c)
                {
                    case "1":
                        AddVacation(svc);
                        break;
                    case "2":
                        ShowVacation(svc);
                        break;
                    default:
                        Console.WriteLine("Invalid option. Press Enter.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        private static void AddVacation(VacationService svc)
        {
            Console.Write("Enter employee ID: ");
            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Invalid ID. Press Enter."); Console.ReadLine(); return;
            }
            Console.Write("Enter days to add: ");
            if (!int.TryParse(Console.ReadLine(), out var days))
            {
                Console.WriteLine("Invalid number. Press Enter."); Console.ReadLine(); return;
            }

            var ok = svc.AddVacationDays(id, days);
            Console.WriteLine(ok ? "Vacation days added." : "Failed to add (employee not found or invalid days).");
            Console.WriteLine("Press Enter."); Console.ReadLine();
        }

        private static void ShowVacation(VacationService svc)
        {
            Console.Write("Enter employee ID: ");
            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Invalid ID. Press Enter."); Console.ReadLine(); return;
            }

            var days = svc.GetVacationDays(id);
            if (days == null)
            {
                Console.WriteLine("Employee not found.");
            }
            else
            {
                Console.WriteLine($"Vacation days remaining: {days}");
            }
            Console.WriteLine("Press Enter."); Console.ReadLine();
        }
    }
}
