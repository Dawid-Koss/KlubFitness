using System;

namespace KlubFitness
{
    public abstract class Karnet
    {
        private DateTime _dataRozpoczecia;
        private DateTime _dataZakonczenia;
        private decimal _cena;

        public int Id { get; set; }
        public int KlubowiczId { get; set; }
        public string NazwaKlubowicza { get; set; } = string.Empty;

        public DateTime DataRozpoczecia
        {
            get => _dataRozpoczecia;
            set => _dataRozpoczecia = value.Date;
        }

        public DateTime DataZakonczenia
        {
            get => _dataZakonczenia;
            set
            {
                if (value.Date < _dataRozpoczecia)
                    throw new ArgumentException("Data zakończenia karnetu nie może być wcześniejsza niż data rozpoczęcia.");
                _dataZakonczenia = value.Date;
            }
        }

        public decimal Cena
        {
            get => _cena;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Cena karnetu musi być większa od zera (np. 150).");
                _cena = value;
            }
        }

        public abstract string TypKarnetu { get; }
        public abstract string DodatkoweInformacje { get; }

        public string OkresWaznosciTekst => $"{DataRozpoczecia:dd.MM.yyyy} - {DataZakonczenia:dd.MM.yyyy}";
        public string CenaTekst => $"{Cena:0.00} zł";
        public string StatusWaznosciTekst => CzyWazny(DateTime.Now) ? "Ważny" : "Nieważny";

        protected Karnet(int klubowiczId, DateTime dataRozpoczecia, DateTime dataZakonczenia, decimal cena, string nazwaKlubowicza = "", int id = 0)
        {
            Id = id;
            KlubowiczId = klubowiczId;
            DataRozpoczecia = dataRozpoczecia;
            DataZakonczenia = dataZakonczenia;
            Cena = cena;
            NazwaKlubowicza = nazwaKlubowicza;
        }

        protected bool CzyWZakresieDat(DateTime chwila)
        {
            return chwila.Date >= DataRozpoczecia && chwila.Date <= DataZakonczenia;
        }

        public abstract bool CzyWazny(DateTime chwila);

        public virtual bool ZarejestrujUzycie()
        {
            return false;
        }

        public virtual string PowodBrakuWaznosci(DateTime chwila)
        {
            if (chwila.Date < DataRozpoczecia)
                return $"Karnet zacznie obowiązywać dopiero od {DataRozpoczecia:dd.MM.yyyy}.";
            if (chwila.Date > DataZakonczenia)
                return $"Karnet wygasł dnia {DataZakonczenia:dd.MM.yyyy}.";
            return "Karnet jest nieważny.";
        }
    }
}