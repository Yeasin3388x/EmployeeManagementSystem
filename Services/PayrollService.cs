using System;
using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Services
{
    public class PayrollService
    {
        private readonly Database _db;

        public PayrollService(Database db)
        {
            _db = db;
        }

        /// <summary>
        /// Calculates monthly salary assuming Salary is annual. Change logic if Salary is monthly.
        /// </summary>
        public decimal CalculateMonthlySalary(int employeeId)
        {
            var e = _db.FindById(employeeId);
            if (e == null) throw new ArgumentException("Employee not found");
            // If Salary is annual, monthly = annual / 12. Adjust if your use-case is different.
            return Math.Round(e.Salary / 12m, 2);
        }

        /// <summary>
        /// Generate a salary slip string for an employee, includes basic fields.
        /// </summary>
        public string GenerateSalarySlip(int employeeId)
        {
            var e = _db.FindById(employeeId);
            if (e == null) return "Employee not found.";

            decimal monthly = CalculateMonthlySalary(employeeId);
            string slip = "==================== SALARY SLIP ====================\n"
                        + $"{e.ToDetailedString()}\n"
                        + $"Monthly Salary: {monthly:C}\n"
                        + $"Date: {DateTime.Now:yyyy-MM-dd HH:mm}\n"
                        + "=====================================================";
            return slip;
        }
    }
}
