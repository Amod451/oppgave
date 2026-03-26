
using ObligatoriskOppgave1;

namespace ObligatoriskOppgave1.Klasser
{
    public class Kurs
    {
        public string Kode { get; set; }
        public string Navn { get; set; }
        public double Studiepoeng { get; set; }
        public int MaksKapasitet { get; set; }
        public List<Student> PåmeldteStudenter { get; set; } = new List<Student>();

        // Kalkulert egenskap som sjekker om kurset har ledig plass
        public bool HarKapasitet => PåmeldteStudenter.Count < MaksKapasitet;
    }
}
