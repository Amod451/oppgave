using System;
using System.Collections.Generic;
using System.Linq;
using ObligatoriskOppgave1;

namespace ObligatoriskOppgave1.Klasser
{
    public class Universitet
    {
        private List<Bruker> brukere = new List<Bruker>();
        private List<Kurs> kursListe = new List<Kurs>();
        private List<Bok> bøker = new List<Bok>();
        private List<Lån> lånListe = new List<Lån>();

        public Universitet()
        {
            LeggTilDummyData(); // 
        }

        public void OpprettKurs()
        {
            Console.Write("Kurskode: ");
            string kode = Console.ReadLine();
            Console.Write("Kursnavn: ");
            string navn = Console.ReadLine();
            Console.Write("Studiepoeng: ");
            double.TryParse(Console.ReadLine(), out double studiepoeng);
            Console.Write("Maks antall plasser: ");
            int.TryParse(Console.ReadLine(), out int kapasitet);

            kursListe.Add(new Kurs { Kode = kode, Navn = navn, Studiepoeng = studiepoeng, MaksKapasitet = kapasitet });
            Console.WriteLine($"Kurs {kode} - {navn} ble opprettet!");
        }

        public void MeldPåStudent()
        {
            Console.Write("Skriv inn StudentID: ");
            string studentId = Console.ReadLine();
            var student = brukere.OfType<Student>().FirstOrDefault(s => s.Id == studentId);

            if (student == null)
            {
                Console.WriteLine("Student ikke funnet. (Tips: Prøv ID 'S01' eller 'S02')");
                return;
            }

            Console.Write("Skriv inn Kurskode: ");
            string kursKode = Console.ReadLine();
            var kurs = kursListe.FirstOrDefault(c => c.Kode.Equals(kursKode, StringComparison.OrdinalIgnoreCase));

            if (kurs == null)
            {
                Console.WriteLine("Kurs ikke funnet.");
                return;
            }

            if (!kurs.HarKapasitet)
            {
                Console.WriteLine("Kurset er dessverre fullt.");
                return;
            }

            if (kurs.PåmeldteStudenter.Contains(student))
            {
                Console.WriteLine("Studenten er allerede meldt på dette kurset.");
                return;
            }

            kurs.PåmeldteStudenter.Add(student);
            student.PåmeldteKurs.Add(kurs);
            Console.WriteLine($"{student.Navn} ble vellykket meldt på {kurs.Navn}.");
        }

        public void PrintKursOgDeltakere()
        {
            if (!kursListe.Any())
            {
                Console.WriteLine("Ingen kurs er registrert ennå.");
                return;
            }

            foreach (var kurs in kursListe)
            {
                Console.WriteLine($"\nKurs: {kurs.Kode} - {kurs.Navn} ({kurs.Studiepoeng} STP) | Kapasitet: {kurs.PåmeldteStudenter.Count}/{kurs.MaksKapasitet}");
                Console.WriteLine("Deltakere:");
                if (kurs.PåmeldteStudenter.Any())
                {
                    foreach (var student in kurs.PåmeldteStudenter)
                    {
                        Console.WriteLine($"  - {student.Id}: {student.Navn}");
                    }
                }
                else
                {
                    Console.WriteLine("  Ingen deltakere registrert.");
                }
            }
        }

        public void SøkPåKurs()
        {
            Console.Write("Søk (kode eller navn): ");
            string query = Console.ReadLine().ToLower();

            var resultater = kursListe.Where(c => c.Kode.ToLower().Contains(query) || c.Navn.ToLower().Contains(query)).ToList();

            if (resultater.Any())
            {
                foreach (var c in resultater)
                    Console.WriteLine($"- {c.Kode}: {c.Navn}");
            }
            else
            {
                Console.WriteLine("Ingen kurs funnet.");
            }
        }

        public void RegistrerBok()
        {
            Console.Write("Bok ID: ");
            string id = Console.ReadLine();
            Console.Write("Tittel: ");
            string tittel = Console.ReadLine();
            Console.Write("Forfatter: ");
            string forfatter = Console.ReadLine();
            Console.Write("Utgivelsesår: ");
            int.TryParse(Console.ReadLine(), out int år);
            Console.Write("Antall eksemplarer: ");
            int.TryParse(Console.ReadLine(), out int kopier);

            bøker.Add(new Bok { Id = id, Tittel = tittel, Forfatter = forfatter, År = år, TotaltAntall = kopier, TilgjengeligeEksemplarer = kopier });
            Console.WriteLine($"Boken '{tittel}' ble registrert!");
        }

        public void SøkPåBok()
        {
            Console.Write("Søk etter bok (tittel eller forfatter): ");
            string query = Console.ReadLine().ToLower();

            var resultater = bøker.Where(b => b.Tittel.ToLower().Contains(query) || b.Forfatter.ToLower().Contains(query)).ToList();

            if (resultater.Any())
            {
                foreach (var b in resultater)
                    Console.WriteLine($"- ID: {b.Id} | {b.Tittel} av {b.Forfatter} | Tilgjengelig: {b.TilgjengeligeEksemplarer}/{b.TotaltAntall}");
            }
            else
            {
                Console.WriteLine("Ingen bøker funnet.");
            }
        }

        public void LånBok()
        {
            Console.Write("BrukerID (Student eller Ansatt): ");
            string brukerId = Console.ReadLine();
            var bruker = brukere.FirstOrDefault(u => u.Id == brukerId);

            if (bruker == null)
            {
                Console.WriteLine("Bruker ikke funnet.");
                return;
            }

            Console.Write("Bok ID: ");
            string bokId = Console.ReadLine();
            var bok = bøker.FirstOrDefault(b => b.Id == bokId);

            if (bok == null)
            {
                Console.WriteLine("Boken finnes ikke.");
                return;
            }

            if (bok.TilgjengeligeEksemplarer <= 0)
            {
                Console.WriteLine("Ingen ledige eksemplarer av denne boken akkurat nå.");
                return;
            }

            bok.TilgjengeligeEksemplarer--;
            var lån = new Lån { Bok = bok, Bruker = bruker };
            lånListe.Add(lån);

            Console.WriteLine($"{bruker.Navn} har lånt '{bok.Tittel}'. Låne-ID: {lån.LåneId}");
        }

        public void ReturnerBok()
        {
            Console.Write("BrukerID: ");
            string brukerId = Console.ReadLine();
            
            var aktiveLån = lånListe.Where(l => l.Bruker.Id == brukerId && !l.ErReturnert).ToList();

            if (!aktiveLån.Any())
            {
                Console.WriteLine("Denne brukeren har ingen aktive lån.");
                return;
            }

            Console.WriteLine("Aktive lån:");
            foreach (var l in aktiveLån)
            {
                Console.WriteLine($"- LåneID: {l.LåneId} | Bok: {l.Bok.Tittel}");
            }

            Console.Write("Skriv inn LåneID for boken som skal returneres: ");
            string låneId = Console.ReadLine();
            
            var lånSomSkalReturneres = aktiveLån.FirstOrDefault(l => l.LåneId == låneId);

            if (lånSomSkalReturneres != null)
            {
                lånSomSkalReturneres.ReturDato = DateTime.Now;
                lånSomSkalReturneres.Bok.TilgjengeligeEksemplarer++;
                Console.WriteLine($"Boken '{lånSomSkalReturneres.Bok.Tittel}' er nå returnert.");
            }
            else
            {
                Console.WriteLine("Ugyldig LåneID.");
            }
        }

        private void LeggTilDummyData()
        {
            brukere.Add(new Student { Id = "S01", Navn = "Ola Nordmann", Epost = "ola@student.no" });
            brukere.Add(new Utvekslingsstudent { Id = "S02", Navn = "John Doe", Epost = "john@student.no", Hjemmeuniversitet = "MIT", Land = "USA", PeriodeFra = DateTime.Now, PeriodeTil = DateTime.Now.AddMonths(6) });
            brukere.Add(new Ansatt { Id = "A01", Navn = "Kari Traa", Epost = "kari@uni.no", Avdeling = "IT", Stilling = Stilling.Foreleser });

            bøker.Add(new Bok { Id = "B01", Tittel = "C# for Beginners", Forfatter = "Microsoft", År = 2023, TotaltAntall = 3, TilgjengeligeEksemplarer = 3 });
            kursListe.Add(new Kurs { Kode = "DAT101", Navn = "Introduksjon til Programmering", Studiepoeng = 10, MaksKapasitet = 2 });
        }
    }
}