using System;
using System.Linq;

namespace TextCheckerApp
{
    public static class TextChecker
    {
        public static void ReadText(string input)
        {
            if (input is null) throw new ArgumentNullException(nameof(input));

            if (input.Any(char.IsDigit))
                throw new ContainsNumberException("Tekst bevat een cijfer.");

            if (input.IndexOf('f', StringComparison.OrdinalIgnoreCase) >= 0)
                throw new ContainsLetterFException("Tekst bevat de letter 'f'.");

            if (input.Length > 50)
                throw new ContainsAlotException($"Tekst te lang: {input.Length} tekens (max 50).");
        }
    }
}
