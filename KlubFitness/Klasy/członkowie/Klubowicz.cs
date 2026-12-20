using System;

namespace KlubFitness
{
    public class Klubowicz : Osoba
    {
        private string _numerKarty = string.Empty;

        public string NumerKarty
        {
            get => _numerKarty;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Podaj numer karty klubowicza (np. FIT-1001).");
                _numerKarty = value.Trim().ToUpper();
            }
        }

        public DateTime DataDolaczenia { get; set; }
        public bool CzyAktywny { get; set; }

        public string PelnaNazwaZKarta => $"{Imie} {Nazwisko} ({NumerKarty})";

        public override string Rola => "Klubowicz";
        public override string DodatkoweInformacje =>
            $"Karta: {NumerKarty}, od {DataDolaczenia:dd.MM.yyyy}, {(CzyAktywny ? "Aktywny" : "Nieaktywny")}";

        public Klubowicz(string imie, string nazwisko, string email, string telefon, string numerKarty, DateTime dataDolaczenia, bool czyAktywny = true, int id = 0) : base(imie, nazwisko, email, telefon, id)
        {
            NumerKarty = numerKarty;
            DataDolaczenia = dataDolaczenia.Date;
            CzyAktywny = czyAktywny;
        }
    }
}