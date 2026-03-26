namespace ObligatoriskOppgave1.Klasser
{
    public class Bok
    {
        public string Id { get; set; }
        public string Tittel { get; set; }
        public string Forfatter { get; set; }
        public int År { get; set; }
        public int TotaltAntall { get; set; }
        public int TilgjengeligeEksemplarer { get; set; }
    }
}