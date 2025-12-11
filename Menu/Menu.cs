using System;
using EmployeeManagementSystem.Services;
using EmployeeManagementSystem.Menus;

namespace EmployeeManagementSystem.Menus
{
    public static class MainMenu
    {
        public static void Run(EmployeeService employeeService, PayrollService payrollService, VacationService vacationService)
        {
            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("=== Employee Management System ===");
                Console.WriteLine("1. Employee Management");
                Console.WriteLine("2. Payroll Menu");
                Console.WriteLine("3. Vacation Menu");
                Console.WriteLine("0. Exit");
                Console.Write("Select option: ");
                var input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        EmployeeMenu.Run(employeeService);
                        break;
                    case "2":
                        PayrollMenu.Run(payrollService);
                        break;
                    case "3":
                        VacationMenu.Run(vacationService);
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Press Enter to continue...");
                        Console.ReadLine();
                        break;
                }
            }
        }
    }
}
