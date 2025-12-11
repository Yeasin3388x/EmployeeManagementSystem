using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Data
{
    public class Database
    {
        private readonly string _filePath;
        private readonly List<Employee> _employees;
        private int _nextId;

        public Database(string filePath = "employees.json")
        {
            _filePath = filePath;
            _employees = new List<Employee>();
            _nextId = 1;
            Load();
        }

        private void Load()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    // create empty file
                    Save();
                    return;
                }

                string json = File.ReadAllText(_filePath);
                if (string.IsNullOrWhiteSpace(json))
                {
                    Save();
                    return;
                }

                var data = JsonSerializer.Deserialize<List<Employee>>(json);
                if (data != null)
                {
                    _employees.Clear();
                    _employees.AddRange(data);
                    // set next id to max+1 (avoid duplicate ids)
                    _nextId = _employees.Any() ? _employees.Max(e => e.EmployeeID) + 1 : 1;
                }
            }
            catch
            {
                // if anything fails, reset list and create file
                _employees.Clear();
                _nextId = 1;
                Save();
            }
        }

        public void Save()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(_filePath, JsonSerializer.Serialize(_employees, options));
        }

        public List<Employee> GetAll() => _employees.Select(e => e).ToList();

        public Employee? FindById(int id) => _employees.FirstOrDefault(e => e.EmployeeID == id);

        public List<Employee> FindByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return new List<Employee>();
            name = name.Trim().ToLowerInvariant();
            return _employees.Where(e => e.FullName.ToLowerInvariant().Contains(name)).ToList();
        }

        public Employee Add(Employee e)
        {
            e.EmployeeID = _nextId++;
            _employees.Add(e);
            Save();
            return e;
        }

        public bool Update(Employee updated)
        {
            var existing = FindById(updated.EmployeeID);
            if (existing == null) return false;
            existing.FullName = updated.FullName;
            existing.Age = updated.Age;
            existing.Position = updated.Position;
            existing.Salary = updated.Salary;
            existing.VacationDays = updated.VacationDays;
            Save();
            return true;
        }

        public bool Delete(int id)
        {
            var existing = FindById(id);
            if (existing == null) return false;
            _employees.Remove(existing);
            Save();
            return true;
        }
    }
}
