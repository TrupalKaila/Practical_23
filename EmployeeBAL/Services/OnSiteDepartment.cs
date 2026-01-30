using EmployeeBAL.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeBAL.Services
{
    public class OnSiteDepartment : IDepartmentOvertimeCalculator
    {
        public decimal CalculateOvertime(int hours) => hours * 180;
    }
}
