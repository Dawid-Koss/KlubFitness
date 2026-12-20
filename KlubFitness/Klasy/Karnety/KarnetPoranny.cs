using System;

namespace KlubFitness
{
    public class KarnetPoranny : Karnet
    {
        private TimeSpan _godzinaGraniczna;

        public TimeSpan GodzinaGraniczna
        {
            get => _godzinaGraniczna;
            set
            {
                if (value <= TimeSpan.Zero || value >= TimeSpan.FromDays(1))
                    throw new ArgumentException("Podaj poprawną godzinę graniczną (np. 14:00).");
                _godzinaGraniczna = value;
            }
        }

        public string GodzinaGranicznaTekst => GodzinaGraniczna.ToString(@"hh\:mm");

        public override string TypKarnetu => "Poranny";
        public override string DodatkoweInformacje => $"Wejście do godz. {GodzinaGranicznaTekst}";

        public KarnetPoranny(int klubowiczId, DateTime dataRozpoczecia, DateTime dataZakonczenia, decimal cena, TimeSpan godzinaGraniczna, string nazwaKlubowicza = "", int id = 0) : base(klubowiczId, dataRozpoczecia, dataZakonczenia, cena, nazwaKlubowicza, id)
        {
            GodzinaGraniczna = godzinaGraniczna;
        }

        public override bool CzyWazny(DateTime chwila)
        {
            return CzyWZakresieDat(chwila) && chwila.TimeOfDay <= GodzinaGraniczna;
        }

        public override string PowodBrakuWaznosci(DateTime chwila)
        {
            if (!CzyWZakresieDat(chwila))
                return base.PowodBrakuWaznosci(chwila);

            return $"Karnet poranny obowiązuje tylko do godz. {GodzinaGranicznaTekst}.";
        }
    }
}