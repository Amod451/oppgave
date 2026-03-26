using System.Collections.Generic;

namespace ObligatoriskOppgave1.Klasser
{
    public class Student : Bruker
    {
        public List<Kurs> PåmeldteKurs { get; set; } = new List<Kurs>();
    }
}