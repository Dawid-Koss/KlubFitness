using System;

namespace KlubFitness
{
    public class ZapisNaZajecia
    {
        public int Id { get; set; }
        public int KlubowiczId { get; set; }
        public int ZajeciaId { get; set; }
        public DateTime DataZapisu { get; set; }
        public string NazwaKlubowicza { get; set; } = string.Empty;

        public string DataZapisuTekst => DataZapisu.ToString("dd.MM.yyyy HH:mm");

        public ZapisNaZajecia(int klubowiczId, int zajeciaId, DateTime dataZapisu, int id = 0)
        {
            Id = id;
            KlubowiczId = klubowiczId;
            ZajeciaId = zajeciaId;
            DataZapisu = dataZapisu;
        }
    }
}