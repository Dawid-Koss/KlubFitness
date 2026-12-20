using System;

namespace KlubFitness
{
    public class Instruktor : Osoba
    {
        private string _specjalizacja = string.Empty;
        private decimal _stawkaGodzinowa;
        private string _certyfikat = string.Empty;

        public string Specjalizacja
        {
            get => _specjalizacja;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Podaj specjalizację instruktora (np. Joga, CrossFit).");
                _specjalizacja = value.Trim();
            }
        }

        public decimal StawkaGodzinowa
        {
            get => _stawkaGodzinowa;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Stawka godzinowa musi być większa od zera (np. 100).");
                _stawkaGodzinowa = value;
            }
        }

        public string Certyfikat
        {
            get => _certyfikat;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Podaj certyfikat instruktora (np. REPs 4).");
                _certyfikat = value.Trim();
            }
        }

        public string PelnaNazwaZSpecjalizacja => $"{Imie} {Nazwisko} ({Specjalizacja})";

        public override string Rola => "Instruktor";
        public override string DodatkoweInformacje =>
            $"{Specjalizacja}, {StawkaGodzinowa:0.00} zł/h, cert.: {Certyfikat}";

        public Instruktor(string imie, string nazwisko, string email, string telefon, string specjalizacja, decimal stawkaGodzinowa, string certyfikat, int id = 0) : base(imie, nazwisko, email, telefon, id)
        {
            Specjalizacja = specjalizacja;
            StawkaGodzinowa = stawkaGodzinowa;
            Certyfikat = certyfikat;
        }
    }
}