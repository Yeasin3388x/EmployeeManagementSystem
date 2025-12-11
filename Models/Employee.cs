using System;

namespace EmployeeManagementSystem.Models
{
    public class Employee
    {
        public int EmployeeID { get; set; }         // unique id
        public string FullName { get; set; } = "";  // full name
        public int Age { get; set; }                // age
        public string Position { get; set; } = "";  // job title
        public decimal Salary { get; set; }         // annual salary (or monthly if you prefer)
        public int VacationDays { get; set; }       // total vacation days allocated

        public override string ToString()
        {
            // A compact one-line representation for lists
            return $"ID: {EmployeeID} | Name: {FullName} | Age: {Age} | Position: {Position} | Salary: {Salary:C} | VacationDays: {VacationDays}";
        }

        public string ToDetailedString()
        {
            // Multi-line detailed representation (useful for salary slip)
            return $"Employee ID : {EmployeeID}\n" +
                   $"Name        : {FullName}\n" +
                   $"Age         : {Age}\n" +
                   $"Position    : {Position}\n" +
                   $"Salary      : {Salary:C}\n" +
                   $"VacationDays: {VacationDays}";
        }
    }
}
