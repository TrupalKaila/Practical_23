using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeBAL.Services.Interfaces
{
    public interface IOvertimeFactory
    {
        IDepartmentOvertimeCalculator GetOvertimeCalculator(string departmentName);
    }
}
