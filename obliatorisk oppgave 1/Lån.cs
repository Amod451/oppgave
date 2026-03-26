using System;

namespace ObligatoriskOppgave1.Klasser
{
    public class Lån
    {
        public string LåneId { get; set; } = Guid.NewGuid().ToString().Substring(0, 8);
        public Bok Bok { get; set; }
        public Bruker Bruker { get; set; }
        public DateTime LåneDato { get; set; } = DateTime.Now;
        public DateTime? ReturDato { get; set; }
        
        public bool ErReturnert => ReturDato.HasValue;
    }
}