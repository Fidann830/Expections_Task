using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Expections
{
    public class WrongDateIntervalExpection:ApplicationException
    {
        public WrongDateIntervalExpection(string message):base(message)
        {
            throw new WrongDateIntervalExpection("Duzgun deyil");
            
        }
        public WrongDateIntervalExpection():base("Duzgun tarix deyil")
        {
            throw new WrongDateIntervalExpection();
            
        }
    }
}
