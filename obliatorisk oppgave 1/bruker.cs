namespace ObligatoriskOppgave1.Klasser
{
    public abstract class Bruker
    {
        public string Id { get; set; } = "";
        public string Navn { get; set; } = "";
        public string Epost { get; set; } = "";
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public string Rolle { get; set; }
    }
}