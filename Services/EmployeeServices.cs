using System;
using System.Collections.Generic;
using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Services
{
    public class EmployeeService
    {
        private readonly Database _db;

        public EmployeeService(Database db)
        {
            _db = db;
        }

        public Employee AddEmployee(string fullName, int age, string position, decimal salary, int vacationDays)
        {
            var e = new Employee
            {
                FullName = fullName.Trim(),
                Age = age,
                Position = position.Trim(),
                Salary = salary,
                VacationDays = vacationDays
            };

            return _db.Add(e);
        }

        public bool UpdateEmployee(int id, string? fullName, int? age, string? position, decimal? salary, int? vacationDays)
        {
            var existing = _db.FindById(id);
            if (existing == null) return false;

            existing.FullName = string.IsNullOrWhiteSpace(fullName) ? existing.FullName : fullName.Trim();
            existing.Age = age ?? existing.Age;
            existing.Position = string.IsNullOrWhiteSpace(position) ? existing.Position : position.Trim();
            existing.Salary = salary ?? existing.Salary;
            existing.VacationDays = vacationDays ?? existing.VacationDays;

            return _db.Update(existing);
        }

        public bool DeleteEmployee(int id) => _db.Delete(id);

        public Employee? GetById(int id) => _db.FindById(id);

        public List<Employee> SearchByName(string name) => _db.FindByName(name);

        public List<Employee> GetAll() => _db.GetAll();
    }
}
