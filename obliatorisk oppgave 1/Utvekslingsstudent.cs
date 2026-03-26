using System;

namespace ObligatoriskOppgave1.Klasser
{
    public class Utvekslingsstudent : Student
    {
        public string Hjemmeuniversitet { get; set; }
        public string Land { get; set; }
        public DateTime PeriodeFra { get; set; }
        public DateTime PeriodeTil { get; set; }
    }
}