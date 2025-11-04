using ConsoleApp1.Expections;
using ConsoleApp1.Models;

namespace ConsoleApp1
{
    public  class Program
    {
        static void Main(string[] args)
        {
            try
            {
                MeetingSchedule meeting = new MeetingSchedule();
                meeting.SetMeeting("Fidan Teymurova",new DateTime (2024,11,04),new DateTime (2024,12,14));
                meeting.SetMeeting("Fidan Djafarli", new DateTime(2024, 11, 05), new DateTime(2024, 11, 10));


            }
            catch(WrongDateIntervalExpection ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch(ReservedDateIntervalExpection ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch(Exception )
            { 
                Console.WriteLine("Xeta bas verdi");
            }
          
            
        }
    }
}
