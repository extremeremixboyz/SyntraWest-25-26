using System;

namespace EvenementenApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var kalender = new EvenementenKalender();

            // Logger maakt zich direct op de kalender bekend
            var logger = new EvenementenLogger(kalender);

            // Voeg evenementen toe
            var e1 = new Evenement("Workshop C#", new DateTime(2025, 10, 10, 18, 0, 0));
            var e2 = new Evenement("Hackathon", new DateTime(2025, 11, 5, 9, 0, 0));
            var e3 = new Evenement("Netwerkborrel", DateTime.Now.AddDays(7));

            kalender.VoegEvenementToe(e1);
            kalender.VoegEvenementToe(e2);
            kalender.VoegEvenementToe(e3);

            // Verwijder een evenement
            kalender.VerwijderEvenement(e2);

            Console.WriteLine();
            Console.WriteLine("Druk op een toets om af te sluiten...");
            Console.ReadKey();
        }
    }
}
