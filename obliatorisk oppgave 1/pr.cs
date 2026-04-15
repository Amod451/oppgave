using System;
using System.Collections.Generic;
using System.Linq;
using ObligatoriskOppgave1.Klasser;

namespace ObligatoriskOppgave1
{
    public enum Role
    {
        Student,
        Teacher,
        Librarian
    }

    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public Role Role { get; set; }
    }

    class Program
    {
        static List<User> users = new List<User>();

        static void Main(string[] args)
        {
            Universitet uni = new Universitet();
            User currentUser = null;

            while (currentUser == null)
            {
                Console.Clear();
                Console.WriteLine("1. Logg inn");
                Console.WriteLine("2. Registrer");

                string valg = Console.ReadLine();

                if (valg == "1")
                    currentUser = Login();
                else if (valg == "2")
                    Register();
            }

            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine($"Innlogget som: {currentUser.Username} ({currentUser.Role})");

                Console.WriteLine("\nVelg handling:");

                if (currentUser.Role == Role.Student)
                {
                    Console.WriteLine("1. Meld på kurs");
                    Console.WriteLine("2. Søk kurs");
                    Console.WriteLine("3. Søk bok");
                    Console.WriteLine("4. Lån bok");
                    Console.WriteLine("5. Returner bok");
                }
                else if (currentUser.Role == Role.Teacher)
                {
                    Console.WriteLine("[1] Opprett kurs");
                    Console.WriteLine("[2] Gi karakter");
                    Console.WriteLine("[3] Legg til pensum");
                    Console.WriteLine("[4] Søk på kurs");
                    Console.WriteLine("[5] Lån bok");
                    Console.WriteLine("[6] Returner bok");
                }
                else if (currentUser.Role == Role.Librarian)
                {
                    Console.WriteLine("1. Registrer bok");
                    Console.WriteLine("2. Søk bok");
                }

                Console.WriteLine("0. Logg ut");
                Console.Write("\nValg: ");

                string valg = Console.ReadLine();

                try
                {
                    if (valg == "0")
                    {
                        currentUser = null;
                        continue;
                    }

                    switch (currentUser.Role)
                    {
                        case Role.Student:
                            if (valg == "1") uni.MeldPåStudent();
                            else if (valg == "2") uni.SøkPåKurs();
                            else if (valg == "3") uni.SøkPåBok();
                            else if (valg == "4") uni.LånBok();
                            else if (valg == "5") uni.ReturnerBok();
                            break;

                        case Role.Teacher:
                            if (valg == "1") uni.OpprettKurs();
                            else if (valg == "2") uni.SettKarakter();
                            else if (valg == "3") uni.LeggTilPensum();
                            else if (valg == "4") uni.SøkPåKurs();
                            else if (valg == "5") uni.LånBok();
                            else if (valg == "6") uni.ReturnerBok();
                            break;

                        case Role.Librarian:
                            if (valg == "1") uni.RegistrerBok();
                            else if (valg == "2") uni.SøkPåBok();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Feil: " + ex.Message);
                }

                Console.WriteLine("\nTrykk en tast...");
                Console.ReadKey();
            }
        }

        static User Login()
        {
            Console.Write("Brukernavn: ");
            string username = Console.ReadLine();

            Console.Write("Passord: ");
            string password = Console.ReadLine();

            return users.FirstOrDefault(u =>
                u.Username == username && u.Password == password);
        }

        static void Register()
        {
            Console.Write("Brukernavn: ");
            string username = Console.ReadLine();

            if (users.Any(u => u.Username == username))
            {
                Console.WriteLine("Bruker finnes allerede!");
                return;
            }

            Console.Write("Passord: ");
            string password = Console.ReadLine();

            Console.WriteLine("1=Student, 2=Teacher, 3=Librarian");
            int roleChoice = int.Parse(Console.ReadLine());

            users.Add(new User
            {
                Username = username,
                Password = password,
                Role = (Role)(roleChoice - 1)
            });

            Console.WriteLine("Registrert!");
        }
    }
}