using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaraunt
{
    public class PaymentService
    {
        public decimal PayChef(IPayable chef)
        {
            decimal salary = chef.CalculateSalary();

            return salary;
        }
    }
}
