using System;

namespace KlubFitness
{
    public class ZajeciaGrupowe
    {
        private string _nazwa = string.Empty;
        private string _sala = string.Empty;
        private int _limitMiejsc;

        public int Id { get; set; }

        public string Nazwa
        {
            get => _nazwa;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Podaj nazwę zajęć (np. Poranna Joga).");
                _nazwa = value.Trim();
            }
        }

        public int InstruktorId { get; set; }
        public string NazwaInstruktora { get; set; } = string.Empty;

        public string Sala
        {
            get => _sala;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Podaj nazwę sali (np. Sala A).");
                _sala = value.Trim();
            }
        }

        public DateTime DataICzas { get; set; }

        public int LimitMiejsc
        {
            get => _limitMiejsc;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Limit miejsc musi być większy od zera (np. 12).");
                _limitMiejsc = value;
            }
        }

        public int LiczbaZapisanych { get; set; }

        public string DataICzasTekst => DataICzas.ToString("dd.MM.yyyy HH:mm");
        public string MiejscaTekst => $"{LiczbaZapisanych} / {LimitMiejsc}";
        public bool CzySaWolneMiejsca => LiczbaZapisanych < LimitMiejsc;

        public ZajeciaGrupowe(string nazwa, int instruktorId, string sala, DateTime dataICzas, int limitMiejsc, int id = 0)
        {
            Id = id;
            Nazwa = nazwa;
            InstruktorId = instruktorId;
            Sala = sala;
            DataICzas = dataICzas;
            LimitMiejsc = limitMiejsc;
        }
    }
}