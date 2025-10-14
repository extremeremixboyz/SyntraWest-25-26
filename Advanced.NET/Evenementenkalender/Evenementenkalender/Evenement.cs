using System;

namespace EvenementenApp
{
    public class Evenement
    {
        public string Naam { get; }
        public DateTime Datum { get; }

        public Evenement(string naam, DateTime datum)
        {
            Naam = naam ?? throw new ArgumentNullException(nameof(naam));
            Datum = datum;
        }

        public override string ToString() => $"{Naam} op {Datum:dd-MM-yyyy HH:mm}";
    }
}
