using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Data.Sqlite;

namespace KlubFitness
{
    public class BazaDanychManager
    {
        private readonly string _connectionString = "Data Source=KlubFitness.db";
        private SqliteConnection OtworzPolaczenie()
        {
            var polaczenie = new SqliteConnection(_connectionString);
            polaczenie.Open();

            using var pragma = polaczenie.CreateCommand();
            pragma.CommandText = "PRAGMA foreign_keys = ON;";
            pragma.ExecuteNonQuery();

            return polaczenie;
        }

        public void InicjalizujBaze()
        {
            using var polaczenie = OtworzPolaczenie();
            using var cmd = polaczenie.CreateCommand();
            cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Osoby (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Rola TEXT NOT NULL,
    Imie TEXT NOT NULL,
    Nazwisko TEXT NOT NULL,
    Email TEXT NOT NULL,
    Telefon TEXT NOT NULL,
    Numer_Karty TEXT UNIQUE,
    Data_Dolaczenia TEXT,
    Czy_Aktywny INTEGER,
    Specjalizacja TEXT,
    Stawka_Godzinowa REAL,
    Certyfikat TEXT,
    Stanowisko TEXT,
    Zmiana TEXT
);

CREATE TABLE IF NOT EXISTS Karnety (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Klubowicz_Id INTEGER NOT NULL,
    Typ_Karnetu TEXT NOT NULL,
    Data_Rozpoczecia TEXT NOT NULL,
    Data_Zakonczenia TEXT NOT NULL,
    Cena REAL NOT NULL,
    Czy_Strefa_Saun INTEGER,
    Czy_Strefa_Basen INTEGER,
    Godzina_Graniczna TEXT,
    Liczba_Wejsc_Poczatkowa INTEGER,
    Pozostale_Wejscia INTEGER,
    FOREIGN KEY (Klubowicz_Id) REFERENCES Osoby(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Zajecia (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Nazwa TEXT NOT NULL,
    Instruktor_Id INTEGER NOT NULL,
    Sala TEXT NOT NULL,
    Data_I_Czas TEXT NOT NULL,
    Limit_Miejsc INTEGER NOT NULL,
    FOREIGN KEY (Instruktor_Id) REFERENCES Osoby(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Zapisy (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Klubowicz_Id INTEGER NOT NULL,
    Zajecia_Id INTEGER NOT NULL,
    Data_Zapisu TEXT NOT NULL,
    UNIQUE(Klubowicz_Id, Zajecia_Id),
    FOREIGN KEY (Klubowicz_Id) REFERENCES Osoby(Id) ON DELETE CASCADE,
    FOREIGN KEY (Zajecia_Id) REFERENCES Zajecia(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Wejscia (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Klubowicz_Id INTEGER NOT NULL,
    Recepcjonista_Id INTEGER NULL,
    Data_Wejscia TEXT NOT NULL,
    Status_Wejscia TEXT NOT NULL,
    Komentarz TEXT NOT NULL,
    FOREIGN KEY (Klubowicz_Id) REFERENCES Osoby(Id) ON DELETE CASCADE,
    FOREIGN KEY (Recepcjonista_Id) REFERENCES Osoby(Id) ON DELETE SET NULL
);";
            cmd.ExecuteNonQuery();

            DodajDaneStartoweJesliPusta();
        }

        private void DodajDaneStartoweJesliPusta()
        {
            using (var polaczenie = OtworzPolaczenie())
            using (var cmd = polaczenie.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Osoby;";
                if ((long)(cmd.ExecuteScalar() ?? 0L) > 0)
                    return;
            }

            var dzis = DateTime.Today;

            var k1 = new Klubowicz("Anna", "Kowalska", "anna@example.pl", "601-202-303", "FIT-1001", dzis.AddMonths(-2), true);
            var k2 = new Klubowicz("Piotr", "Nowak", "piotr@example.pl", "602-303-404", "FIT-1002", dzis.AddMonths(-1), true);
            var k3 = new Klubowicz("Marta", "Zielińska", "marta@example.pl", "603-404-505", "FIT-1003", dzis.AddDays(-5), true);
            var i1 = new Instruktor("Tomasz", "Wójcik", "tomasz@klub.pl", "501-111-222", "CrossFit", 120M, "REPs 4");
            var i2 = new Instruktor("Karolina", "Mazur", "karolina@klub.pl", "502-222-333", "Joga", 105M, "RYT 500");
            var r1 = new Recepcjonista("Kamil", "Kaczmarek", "recepcja@klub.pl", "509-900-800", "Recepcjonista", "Poranna");

            DodajOsobe(k1); DodajOsobe(k2); DodajOsobe(k3);
            DodajOsobe(i1); DodajOsobe(i2); DodajOsobe(r1);

            DodajKarnet(new KarnetOpen(k1.Id, dzis.AddDays(-5), dzis.AddDays(25), 189M, true, false));
            DodajKarnet(new KarnetWejsciowy(k2.Id, dzis.AddDays(-2), dzis.AddDays(58), 140M, 10, 8));
            DodajKarnet(new KarnetPoranny(k3.Id, dzis.AddDays(-1), dzis.AddDays(29), 119M, new TimeSpan(14, 0, 0)));

            var z1 = new ZajeciaGrupowe("Poranna Joga", i2.Id, "Sala A", dzis.AddDays(1).AddHours(9), 12);
            var z2 = new ZajeciaGrupowe("CrossFit", i1.Id, "Strefa Cross", dzis.AddDays(1).AddHours(18), 10);
            DodajZajecia(z1); DodajZajecia(z2);

            DodajZapis(new ZapisNaZajecia(k1.Id, z1.Id, DateTime.Now));
            DodajWejscie(new RejestrWejsc(k1.Id, r1.Id, DateTime.Now.AddHours(-1), "Zaakceptowano", "Karnet Open"));
        }

        // OSOBY

        public List<Osoba> PobierzOsoby()
        {
            var lista = new List<Osoba>();
            using var polaczenie = OtworzPolaczenie();
            using var cmd = polaczenie.CreateCommand();
            cmd.CommandText = "SELECT * FROM Osoby ORDER BY Id;";

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                int id = r.GetInt32(0);
                string rola = r.GetString(1), imie = r.GetString(2), nazwisko = r.GetString(3), email = r.GetString(4), tel = r.GetString(5);

                if (rola == "Klubowicz")
                    lista.Add(new Klubowicz(imie, nazwisko, email, tel, r.GetString(6), DateTime.ParseExact(r.GetString(7), "yyyy-MM-dd", CultureInfo.InvariantCulture), r.GetInt32(8) == 1, id));
                else if (rola == "Instruktor")
                    lista.Add(new Instruktor(imie, nazwisko, email, tel, r.GetString(9), Convert.ToDecimal(r.GetDouble(10)), r.GetString(11), id));
                else if (rola == "Recepcjonista")
                    lista.Add(new Recepcjonista(imie, nazwisko, email, tel, r.GetString(12), r.GetString(13), id));
            }
            return lista;
        }

        public void DodajOsobe(Osoba osoba)
        {
            using var polaczenie = OtworzPolaczenie();
            using var cmd = polaczenie.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Osoby (Rola, Imie, Nazwisko, Email, Telefon, Numer_Karty, Data_Dolaczenia, Czy_Aktywny, Specjalizacja, Stawka_Godzinowa, Certyfikat, Stanowisko, Zmiana)
                VALUES (@Rola, @Imie, @Nazwisko, @Email, @Telefon, @Karta, @DataDol, @Aktywny, @Spec, @Stawka, @Cert, @Stanowisko, @Zmiana);
                SELECT last_insert_rowid();";

            UstawParametryOsoby(cmd, osoba);
            osoba.Id = (int)(long)(cmd.ExecuteScalar() ?? 0L);
        }

        public void ZaktualizujOsobe(Osoba osoba)
        {
            using var polaczenie = OtworzPolaczenie();
            using var cmd = polaczenie.CreateCommand();
            cmd.CommandText = @"
                UPDATE Osoby SET Imie=@Imie, Nazwisko=@Nazwisko, Email=@Email, Telefon=@Telefon,
                    Numer_Karty=@Karta, Data_Dolaczenia=@DataDol, Czy_Aktywny=@Aktywny,
                    Specjalizacja=@Spec, Stawka_Godzinowa=@Stawka, Certyfikat=@Cert,
                    Stanowisko=@Stanowisko, Zmiana=@Zmiana
                WHERE Id=@Id;";

            cmd.Parameters.AddWithValue("@Id", osoba.Id);
            UstawParametryOsoby(cmd, osoba);
            cmd.ExecuteNonQuery();
        }

        private static void UstawParametryOsoby(SqliteCommand cmd, Osoba osoba)
        {
            var k = osoba as Klubowicz;
            var i = osoba as Instruktor;
            var r = osoba as Recepcjonista;

            cmd.Parameters.AddWithValue("@Rola", osoba.Rola);
            cmd.Parameters.AddWithValue("@Imie", osoba.Imie);
            cmd.Parameters.AddWithValue("@Nazwisko", osoba.Nazwisko);
            cmd.Parameters.AddWithValue("@Email", osoba.Email);
            cmd.Parameters.AddWithValue("@Telefon", osoba.Telefon);

            cmd.Parameters.AddWithValue("@Karta", (object?)k?.NumerKarty ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DataDol", k != null ? k.DataDolaczenia.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : DBNull.Value);
            cmd.Parameters.AddWithValue("@Aktywny", k != null ? (k.CzyAktywny ? 1 : 0) : DBNull.Value);

            cmd.Parameters.AddWithValue("@Spec", (object?)i?.Specjalizacja ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Stawka", i != null ? (double)i.StawkaGodzinowa : DBNull.Value);
            cmd.Parameters.AddWithValue("@Cert", (object?)i?.Certyfikat ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@Stanowisko", (object?)r?.Stanowisko ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Zmiana", (object?)r?.Zmiana ?? DBNull.Value);
        }

        public void UsunOsobe(int id) => Usun("DELETE FROM Osoby WHERE Id = @Id;", id);

        // KARNETY

        public List<Karnet> PobierzKarnety()
        {
            var lista = new List<Karnet>();
            using var polaczenie = OtworzPolaczenie();
            using var cmd = polaczenie.CreateCommand();
            cmd.CommandText = "SELECT * FROM Karnety ORDER BY Id;";

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                int id = r.GetInt32(0), klubowiczId = r.GetInt32(1);
                string typ = r.GetString(2);
                DateTime od = DateTime.ParseExact(r.GetString(3), "yyyy-MM-dd", CultureInfo.InvariantCulture);
                DateTime doD = DateTime.ParseExact(r.GetString(4), "yyyy-MM-dd", CultureInfo.InvariantCulture);
                decimal cena = Convert.ToDecimal(r.GetDouble(5));

                if (typ == "Open")
                    lista.Add(new KarnetOpen(klubowiczId, od, doD, cena, r.GetInt32(6) == 1, r.GetInt32(7) == 1, "", id));
                else if (typ == "Poranny")
                    lista.Add(new KarnetPoranny(klubowiczId, od, doD, cena, TimeSpan.ParseExact(r.GetString(8), @"hh\:mm", CultureInfo.InvariantCulture), "", id));
                else if (typ == "Wejściowy")
                    lista.Add(new KarnetWejsciowy(klubowiczId, od, doD, cena, r.GetInt32(9), r.GetInt32(10), "", id));
            }
            return lista;
        }

        public void DodajKarnet(Karnet karnet)
        {
            using var polaczenie = OtworzPolaczenie();
            using var cmd = polaczenie.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Karnety (Klubowicz_Id, Typ_Karnetu, Data_Rozpoczecia, Data_Zakonczenia, Cena, Czy_Strefa_Saun, Czy_Strefa_Basen, Godzina_Graniczna, Liczba_Wejsc_Poczatkowa, Pozostale_Wejscia)
                VALUES (@KlubowiczId, @Typ, @Od, @Do, @Cena, @Sauny, @Basen, @Godzina, @Pula, @Pozostale);
                SELECT last_insert_rowid();";

            UstawParametryKarnetu(cmd, karnet);
            karnet.Id = (int)(long)(cmd.ExecuteScalar() ?? 0L);
        }

        public void ZaktualizujKarnet(Karnet karnet)
        {
            using var polaczenie = OtworzPolaczenie();
            using var cmd = polaczenie.CreateCommand();
            cmd.CommandText = @"
                UPDATE Karnety SET Klubowicz_Id=@KlubowiczId, Data_Rozpoczecia=@Od, Data_Zakonczenia=@Do, Cena=@Cena,
                    Czy_Strefa_Saun=@Sauny, Czy_Strefa_Basen=@Basen, Godzina_Graniczna=@Godzina,
                    Liczba_Wejsc_Poczatkowa=@Pula, Pozostale_Wejscia=@Pozostale
                WHERE Id=@Id;";

            cmd.Parameters.AddWithValue("@Id", karnet.Id);
            UstawParametryKarnetu(cmd, karnet);
            cmd.ExecuteNonQuery();
        }

        private static void UstawParametryKarnetu(SqliteCommand cmd, Karnet karnet)
        {
            var ko = karnet as KarnetOpen;
            var kp = karnet as KarnetPoranny;
            var kw = karnet as KarnetWejsciowy;

            cmd.Parameters.AddWithValue("@KlubowiczId", karnet.KlubowiczId);
            cmd.Parameters.AddWithValue("@Typ", karnet.TypKarnetu);
            cmd.Parameters.AddWithValue("@Od", karnet.DataRozpoczecia.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@Do", karnet.DataZakonczenia.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@Cena", (double)karnet.Cena);

            cmd.Parameters.AddWithValue("@Sauny", ko != null ? (ko.CzyStrefaSaun ? 1 : 0) : DBNull.Value);
            cmd.Parameters.AddWithValue("@Basen", ko != null ? (ko.CzyStrefaBasen ? 1 : 0) : DBNull.Value);
            cmd.Parameters.AddWithValue("@Godzina", (object?)kp?.GodzinaGranicznaTekst ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Pula", kw != null ? kw.LiczbaWejscPoczatkowa : DBNull.Value);
            cmd.Parameters.AddWithValue("@Pozostale", kw != null ? kw.PozostaleWejscia : DBNull.Value);
        }

        public void UsunKarnet(int id) => Usun("DELETE FROM Karnety WHERE Id = @Id;", id);

        // ZAJĘCIA

        public List<ZajeciaGrupowe> PobierzZajecia()
        {
            var lista = new List<ZajeciaGrupowe>();
            using var polaczenie = OtworzPolaczenie();
            using var cmd = polaczenie.CreateCommand();
            cmd.CommandText = "SELECT * FROM Zajecia ORDER BY Data_I_Czas;";

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                lista.Add(new ZajeciaGrupowe(
                    r.GetString(1), r.GetInt32(2), r.GetString(3),
                    DateTime.ParseExact(r.GetString(4), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                    r.GetInt32(5), r.GetInt32(0)));
            }
            return lista;
        }

        public void DodajZajecia(ZajeciaGrupowe z)
        {
            using var polaczenie = OtworzPolaczenie();
            using var cmd = polaczenie.CreateCommand();
            cmd.CommandText = "INSERT INTO Zajecia (Nazwa, Instruktor_Id, Sala, Data_I_Czas, Limit_Miejsc) VALUES (@Nazwa, @Instr, @Sala, @Data, @Limit); SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("@Nazwa", z.Nazwa);
            cmd.Parameters.AddWithValue("@Instr", z.InstruktorId);
            cmd.Parameters.AddWithValue("@Sala", z.Sala);
            cmd.Parameters.AddWithValue("@Data", z.DataICzas.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@Limit", z.LimitMiejsc);
            z.Id = (int)(long)(cmd.ExecuteScalar() ?? 0L);
        }

        public void ZaktualizujZajecia(ZajeciaGrupowe z)
        {
            using var polaczenie = OtworzPolaczenie();
            using var cmd = polaczenie.CreateCommand();
            cmd.CommandText = "UPDATE Zajecia SET Nazwa=@Nazwa, Instruktor_Id=@Instr, Sala=@Sala, Data_I_Czas=@Data, Limit_Miejsc=@Limit WHERE Id=@Id;";
            cmd.Parameters.AddWithValue("@Id", z.Id);
            cmd.Parameters.AddWithValue("@Nazwa", z.Nazwa);
            cmd.Parameters.AddWithValue("@Instr", z.InstruktorId);
            cmd.Parameters.AddWithValue("@Sala", z.Sala);
            cmd.Parameters.AddWithValue("@Data", z.DataICzas.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@Limit", z.LimitMiejsc);
            cmd.ExecuteNonQuery();
        }

        public void UsunZajecia(int id) => Usun("DELETE FROM Zajecia WHERE Id = @Id;", id);

        // ZAPISY

        public List<ZapisNaZajecia> PobierzZapisy(int zajeciaId)
        {
            var lista = new List<ZapisNaZajecia>();
            using var polaczenie = OtworzPolaczenie();
            using var cmd = polaczenie.CreateCommand();
            cmd.CommandText = "SELECT * FROM Zapisy WHERE Zajecia_Id = @ZajeciaId ORDER BY Id;";
            cmd.Parameters.AddWithValue("@ZajeciaId", zajeciaId);

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                lista.Add(new ZapisNaZajecia(
                    r.GetInt32(1), r.GetInt32(2),
                    DateTime.ParseExact(r.GetString(3), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                    r.GetInt32(0)));
            }
            return lista;
        }

        public void DodajZapis(ZapisNaZajecia zapis)
        {
            using var polaczenie = OtworzPolaczenie();
            using var cmd = polaczenie.CreateCommand();
            cmd.CommandText = "INSERT INTO Zapisy (Klubowicz_Id, Zajecia_Id, Data_Zapisu) VALUES (@K, @Z, @Data); SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("@K", zapis.KlubowiczId);
            cmd.Parameters.AddWithValue("@Z", zapis.ZajeciaId);
            cmd.Parameters.AddWithValue("@Data", zapis.DataZapisu.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture));
            zapis.Id = (int)(long)(cmd.ExecuteScalar() ?? 0L);
        }

        public void UsunZapis(int id) => Usun("DELETE FROM Zapisy WHERE Id = @Id;", id);

        //  WEJŚCIA

        public List<RejestrWejsc> PobierzWejscia()
        {
            var lista = new List<RejestrWejsc>();
            using var polaczenie = OtworzPolaczenie();
            using var cmd = polaczenie.CreateCommand();
            cmd.CommandText = "SELECT * FROM Wejscia ORDER BY Id DESC;";

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                lista.Add(new RejestrWejsc(
                    r.GetInt32(1),
                    r.IsDBNull(2) ? null : r.GetInt32(2),
                    DateTime.ParseExact(r.GetString(3), "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                    r.GetString(4),
                    r.GetString(5),
                    r.GetInt32(0)));
            }
            return lista;
        }

        public void DodajWejscie(RejestrWejsc wpis)
        {
            using var polaczenie = OtworzPolaczenie();
            using var cmd = polaczenie.CreateCommand();
            cmd.CommandText = "INSERT INTO Wejscia (Klubowicz_Id, Recepcjonista_Id, Data_Wejscia, Status_Wejscia, Komentarz) VALUES (@K, @R, @Data, @Status, @Kom); SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("@K", wpis.KlubowiczId);
            cmd.Parameters.AddWithValue("@R", (object?)wpis.RecepcjonistaId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Data", wpis.DataWejscia.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@Status", wpis.StatusWejscia);
            cmd.Parameters.AddWithValue("@Kom", wpis.Komentarz);
            wpis.Id = (int)(long)(cmd.ExecuteScalar() ?? 0L);
        }

        public void UsunWejscie(int id) => Usun("DELETE FROM Wejscia WHERE Id = @Id;", id);

        private void Usun(string sql, int id)
        {
            using var polaczenie = OtworzPolaczenie();
            using var cmd = polaczenie.CreateCommand();
            cmd.CommandText = sql;
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }
    }
}