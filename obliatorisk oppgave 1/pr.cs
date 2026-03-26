using System;
using ObligatoriskOppgave1.Klasser;

namespace ObligatoriskOppgave1
{
    class Program
    {
        static void Main(string[] args)
        {
            Universitet uni = new Universitet(); 
            bool kjører = true;

            while (kjører)
            {
                Console.Clear();
                Console.WriteLine("=== UNIVERSITETSSYSTEM ===");
                Console.WriteLine("[1] Opprett kurs");
                Console.WriteLine("[2] Meld student til kurs");
                Console.WriteLine("[3] Print kurs og deltagere");
                Console.WriteLine("[4] Søk på kurs");
                Console.WriteLine("[5] Søk på bok");
                Console.WriteLine("[6] Lån bok");
                Console.WriteLine("[7] Returner bok");
                Console.WriteLine("[8] Registrer bok");
                Console.WriteLine("[0] Avslutt");
                Console.Write("\nVelg en handling: ");

                string valg = Console.ReadLine();
                Console.WriteLine();

                switch (valg)
                {
                    case "1": uni.OpprettKurs(); break;
                    case "2": uni.MeldPåStudent(); break;
                    case "3": uni.PrintKursOgDeltakere(); break;
                    case "4": uni.SøkPåKurs(); break;
                    case "5": uni.SøkPåBok(); break;
                    case "6": uni.LånBok(); break;
                    case "7": uni.ReturnerBok(); break;
                    case "8": uni.RegistrerBok(); break;
                    case "0": kjører = false; break;
                    default: Console.WriteLine("Ugyldig valg. Prøv igjen."); break;
                }

                if (kjører)
                {
                    Console.WriteLine("\nTrykk en tast for å returnere til menyen...");
                    Console.ReadKey();
                }
            }
        }
    }
}
