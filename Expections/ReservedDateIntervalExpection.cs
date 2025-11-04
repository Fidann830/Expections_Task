using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Expections
{
    public class ReservedDateIntervalExpection : ApplicationException
    {
        public ReservedDateIntervalExpection(string message) : base(message)
        {
            throw new ReservedDateIntervalExpection("Reserv olunub");

        }

    }
}
