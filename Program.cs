
using System;
using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Menus;
using EmployeeManagementSystem.Services;

namespace EmployeeManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            // initialize database + services
            var db = new Database(); // default file employees.json in working directory
            var employeeService = new EmployeeService(db);
            var payrollService = new PayrollService(db);
            var vacationService = new VacationService(db);

            // Optional: seed sample data the first time (uncomment to seed),
            // but be careful not to duplicate data across runs.
            // SeedIfEmpty(employeeService);

            MainMenu.Run(employeeService, payrollService, vacationService);

            // On exit, db.Save() already called in mutating operations, but ensure final save:
            db.Save();
        }

        // Example seeding method:
        private static void SeedIfEmpty(EmployeeService svc)
        {
            var all = svc.GetAll();
            if (all.Count == 0)
            {
                svc.AddEmployee("Alice Johnson", 29, "Software Engineer", 36000m, 12);
                svc.AddEmployee("Bob Lee", 35, "HR Manager", 42000m, 15);
                svc.AddEmployee("Chen Wei", 26, "Intern", 12000m, 5);
            }
        }
    }
}
