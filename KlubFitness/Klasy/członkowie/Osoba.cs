using System;
using System.Linq;

namespace KlubFitness
{
    public abstract class Osoba
    {
        private string _imie = string.Empty;
        private string _nazwisko = string.Empty;
        private string _email = string.Empty;
        private string _telefon = string.Empty;

        public int Id { get; set; }

        public string Imie
        {
            get => _imie;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Podaj imię (np. Jan).");
                _imie = value.Trim();
            }
        }

        public string Nazwisko
        {
            get => _nazwisko;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Podaj nazwisko (np. Kowalski).");
                _nazwisko = value.Trim();
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Podaj poprawny adres e-mail (np. jan.kowalski@wp.pl).");

                string tekst = value.Trim();
                int malpa = tekst.IndexOf('@');
                int kropka = tekst.LastIndexOf('.');

                if (tekst.Contains(' ') || malpa < 1 || malpa != tekst.LastIndexOf('@') || kropka <= malpa + 1 || kropka == tekst.Length - 1)
                    throw new ArgumentException("Podaj poprawny adres e-mail (np. jan.kowalski@wp.pl).");

                _email = tekst;
            }
        }

        public string Telefon
        {
            get => _telefon;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Podaj poprawny numer telefonu - od 9 do 15 cyfr (np. 601-202-303 lub 601202303).");

                string tekst = value.Trim();
                bool tylkoDozwolone = tekst.All(c => char.IsDigit(c) || c == '-' || c == ' ' || c == '+');
                int liczbaCyfr = tekst.Count(char.IsDigit);

                if (!tylkoDozwolone || liczbaCyfr < 9 || liczbaCyfr > 15)
                    throw new ArgumentException("Podaj poprawny numer telefonu - od 9 do 15 cyfr (np. 601-202-303 lub 601202303).");

                _telefon = tekst;
            }
        }

        public string PelneImieINazwisko => $"{Imie} {Nazwisko}";
        public string PelnaNazwaZId => $"[{Id}] {Imie} {Nazwisko}";

        public abstract string Rola { get; }
        public abstract string DodatkoweInformacje { get; }

        protected Osoba(string imie, string nazwisko, string email, string telefon, int id = 0)
        {
            Id = id;
            Imie = imie;
            Nazwisko = nazwisko;
            Email = email;
            Telefon = telefon;
        }

        public override string ToString() => PelnaNazwaZId;
    }
}