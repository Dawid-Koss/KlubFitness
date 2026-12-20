using System;

namespace KlubFitness
{
    public class Recepcjonista : Osoba
    {
        private string _stanowisko = string.Empty;
        private string _zmiana = string.Empty;

        public string Stanowisko
        {
            get => _stanowisko;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Podaj stanowisko (np. Recepcjonista).");
                _stanowisko = value.Trim();
            }
        }

        public string Zmiana
        {
            get => _zmiana;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Wybierz zmianę pracy.");
                _zmiana = value.Trim();
            }
        }

        public override string Rola => "Recepcjonista";
        public override string DodatkoweInformacje => $"{Stanowisko}, zmiana: {Zmiana}";

        public Recepcjonista(string imie, string nazwisko, string email, string telefon, string stanowisko, string zmiana, int id = 0) : base(imie, nazwisko, email, telefon, id)
        {
            Stanowisko = stanowisko;
            Zmiana = zmiana;
        }
    }
}