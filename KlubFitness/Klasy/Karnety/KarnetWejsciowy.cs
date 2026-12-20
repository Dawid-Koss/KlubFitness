using System;

namespace KlubFitness
{
    public class KarnetWejsciowy : Karnet
    {
        private int _liczbaWejscPoczatkowa;
        private int _pozostaleWejscia;

        public int LiczbaWejscPoczatkowa
        {
            get => _liczbaWejscPoczatkowa;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Liczba wejść musi być większa od zera (np. 10).");
                _liczbaWejscPoczatkowa = value;
            }
        }

        public int PozostaleWejscia
        {
            get => _pozostaleWejscia;
            set
            {
                if (value < 0 || value > _liczbaWejscPoczatkowa)
                    throw new ArgumentException("Liczba pozostałych wejść musi być od 0 do puli początkowej.");
                _pozostaleWejscia = value;
            }
        }

        public override string TypKarnetu => "Wejściowy";
        public override string DodatkoweInformacje => $"Pozostałe wejścia: {PozostaleWejscia} / {LiczbaWejscPoczatkowa}";

        public KarnetWejsciowy(int klubowiczId, DateTime dataRozpoczecia, DateTime dataZakonczenia, decimal cena, int liczbaWejscPoczatkowa, int pozostaleWejscia, string nazwaKlubowicza = "", int id = 0) : base(klubowiczId, dataRozpoczecia, dataZakonczenia, cena, nazwaKlubowicza, id)
        {
            LiczbaWejscPoczatkowa = liczbaWejscPoczatkowa;
            PozostaleWejscia = pozostaleWejscia;
        }

        public override bool CzyWazny(DateTime chwila)
        {
            return CzyWZakresieDat(chwila) && PozostaleWejscia > 0;
        }

        public override bool ZarejestrujUzycie()
        {
            if (PozostaleWejscia <= 0)
                return false;

            PozostaleWejscia--;
            return true;
        }

        public override string PowodBrakuWaznosci(DateTime chwila)
        {
            if (!CzyWZakresieDat(chwila))
                return base.PowodBrakuWaznosci(chwila);

            return "Wykorzystano wszystkie wejścia z karnetu.";
        }
    }
}