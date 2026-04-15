using ObligatoriskOppgave1.Klasser;

public class Kurs
{
    public string Kode { get; set; }
    public string Navn { get; set; }
    public double Studiepoeng { get; set; }
    public int MaksKapasitet { get; set; }
    public List<Student> PåmeldteStudenter { get; set; } = new List<Student>();

    public Dictionary<Student, int> Karakterer { get; set; } = new();
    public List<string> Pensum { get; set; } = new();

    public bool HarKapasitet => PåmeldteStudenter.Count < MaksKapasitet;
}
