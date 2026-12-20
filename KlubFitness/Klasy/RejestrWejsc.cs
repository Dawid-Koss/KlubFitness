using System;

namespace KlubFitness
{
    public class RejestrWejsc
    {
        public int Id { get; set; }
        public int KlubowiczId { get; set; }
        public string NazwaKlubowicza { get; set; } = string.Empty;
        public int? RecepcjonistaId { get; set; }
        public string NazwaRecepcjonisty { get; set; } = "System";
        public DateTime DataWejscia { get; set; }
        public string StatusWejscia { get; set; } = string.Empty;
        public string Komentarz { get; set; } = string.Empty;

        public string DataWejsciaTekst => DataWejscia.ToString("dd.MM.yyyy HH:mm:ss");

        public RejestrWejsc(int klubowiczId, int? recepcjonistaId, DateTime dataWejscia, string statusWejscia, string komentarz, int id = 0)
        {
            Id = id;
            KlubowiczId = klubowiczId;
            RecepcjonistaId = recepcjonistaId;
            DataWejscia = dataWejscia;
            StatusWejscia = statusWejscia;
            Komentarz = komentarz;
        }
    }
}