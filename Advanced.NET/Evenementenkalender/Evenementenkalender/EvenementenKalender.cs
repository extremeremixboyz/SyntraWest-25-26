using System;
using System.Collections.Generic;

namespace EvenementenApp
{
    public class EvenementenKalender
    {
        // Delegate: void returntype, één Evenement-parameter
        public delegate void EvenementToegevoegdHandler(Evenement e);
        public delegate void EvenementVerwijderdHandler(Evenement e);

        // Events gebaseerd op die delegates
        public event EvenementToegevoegdHandler? EvenementToegevoegd;
        public event EvenementVerwijderdHandler? EvenementVerwijderd;

        // Lijst om evenementen bij te houden
        private readonly List<Evenement> _evenementen = new();

        // Add: voegt toe en activeert EvenementToegevoegd
        public void VoegEvenementToe(Evenement e)
        {
            if (e == null) throw new ArgumentNullException(nameof(e));
            _evenementen.Add(e);

            // Veilig event triggeren met null-conditional invoke
            EvenementToegevoegd?.Invoke(e);
        }

        // Remove: verwijdert en activeert EvenementVerwijderd
        public bool VerwijderEvenement(Evenement e)
        {
            if (e == null) throw new ArgumentNullException(nameof(e));

            var removed = _evenementen.Remove(e);
            if (removed)
            {
                EvenementVerwijderd?.Invoke(e);
            }

            return removed;
        }

        // Hulpmethode: lijst met huidige evenementen (optioneel)
        public IReadOnlyList<Evenement> HuidigeEvenementen() => _evenementen.AsReadOnly();
    }
}
