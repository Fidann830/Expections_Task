using ConsoleApp1.Expections;
using ConsoleApp1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp1.Models
{
    public class MeetingSchedule
    {
        public Meeting[] Meetings;
        int count = 0;

        public MeetingSchedule(int capacity = 10)
        {
            Meetings = new Meeting[capacity];
        }

        public void SetMeeting(string fullName, DateTime from, DateTime to)
        {
            if (from >= to)
                throw new WrongDateIntervalExpection();

            for (int i = 0; i < count; i++)
            {
                
                if (from < Meetings[i].ToDate && to > Meetings[i].FromDate)
                    throw new ReservedDateIntervalExpection("Bu intervalda meeting var");
            }

            Meetings[count] = new Meeting(fullName, from, to);
            count++;

            Console.WriteLine("Meeting elave olundu");
        }

    }
}
