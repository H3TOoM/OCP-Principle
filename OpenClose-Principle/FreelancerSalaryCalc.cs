using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenClose_Principle
{
    internal class FreelancerSalaryCalc : SalaryCalc
    {
        // Open for extension, closed for modification == OCP principle
        public override decimal CalculateAnnualSalary( Employee employee )
        {
            // Assuming freelancers are paid hourly and work 20 hours a week for 50 weeks a year

            return employee.Salary * 20 * 50;
        }
    }
}
