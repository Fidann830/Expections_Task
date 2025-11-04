using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models
{
    public class Meeting
    {
        public string FullName { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public Meeting(string fullName, DateTime fromDate, DateTime toDate)
        {
            FullName = fullName;
            FromDate = fromDate;
            ToDate = toDate;
        }
        public Meeting()
        {
            
        }
    }
}
