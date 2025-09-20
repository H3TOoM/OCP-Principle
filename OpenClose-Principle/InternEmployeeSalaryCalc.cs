using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenClose_Principle
{
    internal class InternEmployeeSalaryCalc : SalaryCalc
    {
        public override decimal CalculateAnnualSalary( Employee employee )
        {
            // Assuming interns are paid a fixed stipend monthly
            return employee.Salary * 12;
        }


    }
}
