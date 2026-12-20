using System;

namespace KlubFitness
{
    public class KarnetOpen : Karnet
    {
        public bool CzyStrefaSaun { get; set; }
        public bool CzyStrefaBasen { get; set; }

        public override string TypKarnetu => "Open";
        public override string DodatkoweInformacje => $"Bez limitu | Sauny: {(CzyStrefaSaun ? "Tak" : "Nie")}, Basen: {(CzyStrefaBasen ? "Tak" : "Nie")}";

        public KarnetOpen(int klubowiczId, DateTime dataRozpoczecia, DateTime dataZakonczenia, decimal cena, bool czyStrefaSaun, bool czyStrefaBasen, string nazwaKlubowicza = "", int id = 0) : base(klubowiczId, dataRozpoczecia, dataZakonczenia, cena, nazwaKlubowicza, id)
        {
            CzyStrefaSaun = czyStrefaSaun;
            CzyStrefaBasen = czyStrefaBasen;
        }

        public override bool CzyWazny(DateTime chwila)
        {
            return CzyWZakresieDat(chwila);
        }
    }
}