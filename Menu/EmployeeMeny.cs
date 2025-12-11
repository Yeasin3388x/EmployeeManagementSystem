using System;
using System.Globalization;
using EmployeeManagementSystem.Services;

namespace EmployeeManagementSystem.Menus
{
    public static class EmployeeMenu
    {
        public static void Run(EmployeeService svc)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Employee Menu ===");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. Update Employee");
                Console.WriteLine("3. Delete Employee");
                Console.WriteLine("4. Search Employee");
                Console.WriteLine("5. Display All Employees");
                Console.WriteLine("0. Back");
                Console.Write("Choice: ");
                var input = Console.ReadLine();
                if (input == "0") break;

                switch (input)
                {
                    case "1":
                        AddEmployee(svc);
                        break;
                    case "2":
                        UpdateEmployee(svc);
                        break;
                    case "3":
                        DeleteEmployee(svc);
                        break;
                    case "4":
                        SearchEmployee(svc);
                        break;
                    case "5":
                        DisplayAll(svc);
                        break;
                    default:
                        Console.WriteLine("Invalid option. Press Enter.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        private static void AddEmployee(EmployeeService svc)
        {
            Console.Clear();
            Console.WriteLine("-- Add Employee --");
            Console.Write("Full name: ");
            var name = Console.ReadLine() ?? "";

            Console.Write("Age: ");
            if (!int.TryParse(Console.ReadLine(), out var age))
            {
                Console.WriteLine("Invalid age. Press Enter.");
                Console.ReadLine();
                return;
            }

            Console.Write("Position: ");
            var position = Console.ReadLine() ?? "";

            Console.Write("Salary (annual): ");
            if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.InvariantCulture, out var salary))
            {
                Console.WriteLine("Invalid salary. Press Enter.");
                Console.ReadLine();
                return;
            }

            Console.Write("Vacation days (initial): ");
            if (!int.TryParse(Console.ReadLine(), out var vdays))
            {
                Console.WriteLine("Invalid vacation days. Press Enter.");
                Console.ReadLine();
                return;
            }

            var added = svc.AddEmployee(name, age, position, salary, vdays);
            Console.WriteLine($"Employee added: {added}");
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }

        private static void UpdateEmployee(EmployeeService svc)
        {
            Console.Clear();
            Console.WriteLine("-- Update Employee --");
            Console.Write("Enter employee ID: ");
            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Invalid ID. Press Enter.");
                Console.ReadLine();
                return;
            }

            var existing = svc.GetById(id);
            if (existing == null)
            {
                Console.WriteLine("Employee not found. Press Enter.");
                Console.ReadLine();
                return;
            }

            Console.WriteLine("Leave field blank to keep current value.");
            Console.Write($"Full name ({existing.FullName}): ");
            var name = Console.ReadLine();

            Console.Write($"Age ({existing.Age}): ");
            var ageStr = Console.ReadLine();
            int? age = null;
            if (!string.IsNullOrWhiteSpace(ageStr) && int.TryParse(ageStr, out var a)) age = a;

            Console.Write($"Position ({existing.Position}): ");
            var position = Console.ReadLine();

            Console.Write($"Salary ({existing.Salary}): ");
            var salStr = Console.ReadLine();
            decimal? salary = null;
            if (!string.IsNullOrWhiteSpace(salStr) && decimal.TryParse(salStr, out var s)) salary = s;

            Console.Write($"VacationDays ({existing.VacationDays}): ");
            var vStr = Console.ReadLine();
            int? vDays = null;
            if (!string.IsNullOrWhiteSpace(vStr) && int.TryParse(vStr, out var vd)) vDays = vd;

            var ok = svc.UpdateEmployee(id, name, age, position, salary, vDays);
            Console.WriteLine(ok ? "Employee updated." : "Failed to update.");
            Console.WriteLine("Press Enter.");
            Console.ReadLine();
        }

        private static void DeleteEmployee(EmployeeService svc)
        {
            Console.Clear();
            Console.WriteLine("-- Delete Employee --");
            Console.Write("Enter employee ID: ");
            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Invalid ID. Press Enter.");
                Console.ReadLine();
                return;
            }

            var ok = svc.DeleteEmployee(id);
            Console.WriteLine(ok ? "Employee deleted." : "Employee not found or could not be deleted.");
            Console.WriteLine("Press Enter.");
            Console.ReadLine();
        }

        private static void SearchEmployee(EmployeeService svc)
        {
            Console.Clear();
            Console.WriteLine("-- Search Employee --");
            Console.WriteLine("1. Search by ID");
            Console.WriteLine("2. Search by Name");
            Console.Write("Choice: ");
            var c = Console.ReadLine();
            if (c == "1")
            {
                Console.Write("Enter ID: ");
                if (!int.TryParse(Console.ReadLine(), out var id))
                {
                    Console.WriteLine("Invalid ID. Press Enter.");
                    Console.ReadLine();
                    return;
                }
                var e = svc.GetById(id);
                Console.WriteLine(e == null ? "Not found." : e.ToString());
            }
            else if (c == "2")
            {
                Console.Write("Enter name or partial name: ");
                var name = Console.ReadLine() ?? "";
                var results = svc.SearchByName(name);
                if (results.Count == 0)
                {
                    Console.WriteLine("No employees found.");
                }
                else
                {
                    foreach (var emp in results) Console.WriteLine(emp);
                }
            }
            else
            {
                Console.WriteLine("Invalid option.");
            }

            Console.WriteLine("Press Enter.");
            Console.ReadLine();
        }

        private static void DisplayAll(EmployeeService svc)
        {
            Console.Clear();
            Console.WriteLine("-- All Employees --");
            var list = svc.GetAll();
            if (list.Count == 0)
            {
                Console.WriteLine("No employees.");
            }
            else
            {
                foreach (var e in list)
                {
                    Console.WriteLine(e);
                }
            }
            Console.WriteLine("Press Enter.");
            Console.ReadLine();
        }
    }
}
