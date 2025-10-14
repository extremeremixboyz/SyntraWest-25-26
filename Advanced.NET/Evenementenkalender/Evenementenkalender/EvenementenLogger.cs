using System;

namespace EvenementenApp
{
    public class EvenementenLogger
    {
        // Constructor: abonneer op de kalender-events
        public EvenementenLogger(EvenementenKalender kalender)
        {
            if (kalender == null) throw new ArgumentNullException(nameof(kalender));

            kalender.EvenementToegevoegd += Kalender_EvenementToegevoegd;
            kalender.EvenementVerwijderd += Kalender_EvenementVerwijderd;
        }

        // Handler voor toegevoegd
        private void Kalender_EvenementToegevoegd(Evenement e)
        {
            Console.WriteLine($"[Toegevoegd] {e.Naam} — Datum: {e.Datum:dd-MM-yyyy HH:mm}");
        }

        // Handler voor verwijderd
        private void Kalender_EvenementVerwijderd(Evenement e)
        {
            Console.WriteLine($"[Verwijderd] {e.Naam} — Datum: {e.Datum:dd-MM-yyyy HH:mm}");
        }
    }
}
