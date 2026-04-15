using System;
using System.Collections.Generic;
using System.Linq;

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
            LeggTilDummyData();
        }

        // ================= KURS =================

        public void OpprettKurs()
        {
            Console.Write("Kurskode: ");
            string kode = Console.ReadLine();

            if (kursListe.Any(k => k.Kode == kode))
            {
                Console.WriteLine("Kurs finnes allerede!");
                return;
            }

            Console.Write("Navn: ");
            string navn = Console.ReadLine();

            Console.Write("Studiepoeng: ");
            double stp = double.Parse(Console.ReadLine());

            Console.Write("Maks kapasitet: ");
            int kapasitet = int.Parse(Console.ReadLine());

            kursListe.Add(new Kurs
            {
                Kode = kode,
                Navn = navn,
                Studiepoeng = stp,
                MaksKapasitet = kapasitet
            });

            Console.WriteLine("Kurs opprettet!");
        }

        public void SøkPåKurs()
        {
            Console.Write("Søk: ");
            string query = Console.ReadLine().ToLower();

            var resultater = kursListe
                .Where(k => k.Kode.ToLower().Contains(query) ||
                            k.Navn.ToLower().Contains(query));

            foreach (var k in resultater)
                Console.WriteLine($"{k.Kode} - {k.Navn}");
        }

        public void MeldPåStudent()
        {
            Console.Write("StudentID: ");
            string studentId = Console.ReadLine();

            var student = brukere.OfType<Student>().FirstOrDefault(s => s.Id == studentId);

            Console.Write("Kurskode: ");
            string kode = Console.ReadLine();

            var kurs = kursListe.FirstOrDefault(k => k.Kode == kode);

            if (student == null || kurs == null)
            {
                Console.WriteLine("Fant ikke student eller kurs");
                return;
            }

            if (kurs.PåmeldteStudenter.Contains(student))
            {
                Console.WriteLine("Allerede påmeldt");
                return;
            }

            kurs.PåmeldteStudenter.Add(student);
            student.PåmeldteKurs.Add(kurs);

            Console.WriteLine("Påmeldt!");
        }

        public void PrintKursOgDeltakere()
        {
            foreach (var k in kursListe)
                Console.WriteLine($"{k.Kode} - {k.Navn} ({k.PåmeldteStudenter.Count} studenter)");
        }

        // ================= BOK =================

        public void RegistrerBok()
        {
            Console.Write("ID: ");
            string id = Console.ReadLine();

            Console.Write("Tittel: ");
            string tittel = Console.ReadLine();

            Console.Write("Forfatter: ");
            string forfatter = Console.ReadLine();

            Console.Write("År: ");
            int år = int.Parse(Console.ReadLine());

            Console.Write("Antall: ");
            int antall = int.Parse(Console.ReadLine());

            bøker.Add(new Bok
            {
                Id = id,
                Tittel = tittel,
                Forfatter = forfatter,
                År = år,
                TotaltAntall = antall,
                TilgjengeligeEksemplarer = antall
            });

            Console.WriteLine("Bok registrert!");
        }

        public void SøkPåBok()
        {
            Console.Write("Søk bok: ");
            string query = Console.ReadLine().ToLower();

            var resultater = bøker
                .Where(b => b.Tittel.ToLower().Contains(query) ||
                            b.Forfatter.ToLower().Contains(query));

            foreach (var b in resultater)
                Console.WriteLine($"{b.Id} - {b.Tittel} ({b.Forfatter})");
        }

        // ================= LÅN =================

        public void LånBok()
        {
            Console.Write("BrukerID: ");
            string id = Console.ReadLine();

            var bruker = brukere.FirstOrDefault(b => b.Id == id);

            Console.Write("BokID: ");
            string bokId = Console.ReadLine();

            var bok = bøker.FirstOrDefault(b => b.Id == bokId);

            if (bruker == null || bok == null)
            {
                Console.WriteLine("Feil data");
                return;
            }

            if (bok.TilgjengeligeEksemplarer <= 0)
            {
                Console.WriteLine("Ingen tilgjengelige bøker");
                return;
            }

            bok.TilgjengeligeEksemplarer--;

            lånListe.Add(new Lån
            {
                Bruker = bruker,
                Bok = bok
            });

            Console.WriteLine("Bok lånt!");
        }
        public void SettKarakter()
        {
            Console.Write("Kurskode: ");
            string kode = Console.ReadLine();

            var kurs = kursListe.FirstOrDefault(c => c.Kode == kode);

            if (kurs == null)
            {
                Console.WriteLine("Kurs finnes ikke.");
                return;
            }

            Console.Write("StudentID: ");
            string studentId = Console.ReadLine();

            var student = kurs.PåmeldteStudenter.FirstOrDefault(s => s.Id == studentId);

            if (student == null)
            {
                Console.WriteLine("Student ikke funnet.");
                return;
            }

            Console.Write("Karakter (0-100): ");
            int karakter = int.Parse(Console.ReadLine());

            kurs.Karakterer[student] = karakter;

            Console.WriteLine("Karakter lagret!");
        }
        public void LeggTilPensum()
        {
            Console.Write("Kurskode: ");
            string kode = Console.ReadLine();

            var kurs = kursListe.FirstOrDefault(c => c.Kode == kode);

            if (kurs == null)
            {
                Console.WriteLine("Kurs finnes ikke.");
                return;
            }

            Console.Write("Pensum: ");
            string pensum = Console.ReadLine();

            kurs.Pensum.Add(pensum);

            Console.WriteLine("Pensum lagt til!");
        }
        public void ReturnerBok()
        {
            Console.Write("BrukerID: ");
            string id = Console.ReadLine();

            var lån = lånListe.FirstOrDefault(l => l.Bruker.Id == id && !l.ErReturnert);

            if (lån == null)
            {
                Console.WriteLine("Ingen aktivt lån");
                return;
            }

            lån.ReturDato = DateTime.Now;
            lån.Bok.TilgjengeligeEksemplarer++;

            Console.WriteLine("Bok returnert!");
        }

        // ================= DUMMY DATA =================

        private void LeggTilDummyData()
        {
            brukere.Add(new Student { Id = "S01", Navn = "Ola Nordmann", Epost = "ola@student.no" });

            brukere.Add(new Ansatt
            {
                Id = "A01",
                Navn = "Kari Traa",
                Epost = "kari@uni.no"
            });

            bøker.Add(new Bok
            {
                Id = "B01",
                Tittel = "C# Basics",
                Forfatter = "Microsoft",
                År = 2023,
                TotaltAntall = 3,
                TilgjengeligeEksemplarer = 3
            });

            kursListe.Add(new Kurs
            {
                Kode = "DAT101",
                Navn = "Intro Programmering",
                Studiepoeng = 10,
                MaksKapasitet = 30
            });
        }
    }
}
