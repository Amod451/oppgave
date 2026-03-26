namespace ObligatoriskOppgave1.Klasser
{
    public enum Stilling { Foreleser, Bibliotekar, Administrasjon }

    public class Ansatt : Bruker
    {
        public Stilling Stilling { get; set; }
        public string Avdeling { get; set; } = "";
    }
}
