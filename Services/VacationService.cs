using System;
using EmployeeManagementSystem.Data;

namespace EmployeeManagementSystem.Services
{
    public class VacationService
    {
        private readonly Database _db;

        public VacationService(Database db)
        {
            _db = db;
        }

        public bool AddVacationDays(int employeeId, int days)
        {
            var e = _db.FindById(employeeId);
            if (e == null) return false;
            if (days <= 0) return false;
            e.VacationDays += days;
            return _db.Update(e);
        }

        public int? GetVacationDays(int employeeId)
        {
            var e = _db.FindById(employeeId);
            if (e == null) return null;
            return e.VacationDays;
        }
    }
}
