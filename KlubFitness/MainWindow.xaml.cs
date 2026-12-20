using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace KlubFitness
{
    public partial class MainWindow : Window
    {
        private readonly BazaDanychManager _baza = new BazaDanychManager();
        private readonly DispatcherTimer _zegar = new DispatcherTimer();
        private readonly ObservableCollection<Osoba> _osoby = new();
        private readonly ObservableCollection<Klubowicz> _klubowicze = new();
        private readonly ObservableCollection<Instruktor> _instruktorzy = new();
        private readonly ObservableCollection<Recepcjonista> _recepcjonisci = new();
        private readonly ObservableCollection<Karnet> _karnety = new();
        private readonly ObservableCollection<ZajeciaGrupowe> _zajecia = new();
        private readonly ObservableCollection<ZapisNaZajecia> _zapisy = new();
        private readonly ObservableCollection<RejestrWejsc> _wejscia = new();

        public MainWindow()
        {
            InitializeComponent();

            Tabela_Osob.ItemsSource = _osoby;
            Tabela_Karnetow.ItemsSource = _karnety;
            Tabela_Wejsc.ItemsSource = _wejscia;
            Tabela_Zajec.ItemsSource = _zajecia;
            Tabela_Zapisow.ItemsSource = _zapisy;

            Lista_Klubowiczow_Karnet.ItemsSource = _klubowicze;
            Lista_Klubowiczow_Recepcja.ItemsSource = _klubowicze;
            Lista_Klubowiczow_Zapis.ItemsSource = _klubowicze;
            Lista_Recepcjonistow.ItemsSource = _recepcjonisci;
            Lista_Instruktorow.ItemsSource = _instruktorzy;

            Data_Dolaczenia.SelectedDate = DateTime.Today;
            Data_Karnet_Od.SelectedDate = DateTime.Today;
            Data_Karnet_Do.SelectedDate = DateTime.Today.AddMonths(1);
            Data_Zajecia.SelectedDate = DateTime.Today.AddDays(1);

            try
            {
                _baza.InicjalizujBaze();
                OdswiezDane();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd bazy danych:\n{ex.Message}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            Tekst_Zegar.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            _zegar.Interval = TimeSpan.FromSeconds(1);
            _zegar.Tick += (s, e) => Tekst_Zegar.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            _zegar.Start();
        }

        private void OdswiezDane()
        {
            int? zaznaczoneZajeciaId = (Tabela_Zajec.SelectedItem as ZajeciaGrupowe)?.Id;

            _osoby.Clear();
            _klubowicze.Clear();
            _instruktorzy.Clear();
            _recepcjonisci.Clear();

            foreach (var o in _baza.PobierzOsoby())
            {
                _osoby.Add(o);
                if (o is Klubowicz k) _klubowicze.Add(k);
                else if (o is Instruktor i) _instruktorzy.Add(i);
                else if (o is Recepcjonista r) _recepcjonisci.Add(r);
            }

            _karnety.Clear();
            foreach (var kar in _baza.PobierzKarnety())
            {
                kar.NazwaKlubowicza = ZnajdzNazweOsoby(kar.KlubowiczId);
                _karnety.Add(kar);
            }

            _zajecia.Clear();
            foreach (var z in _baza.PobierzZajecia())
            {
                z.NazwaInstruktora = ZnajdzNazweOsoby(z.InstruktorId);
                z.LiczbaZapisanych = _baza.PobierzZapisy(z.Id).Count;
                _zajecia.Add(z);
            }

            _wejscia.Clear();
            foreach (var w in _baza.PobierzWejscia())
            {
                w.NazwaKlubowicza = ZnajdzNazweOsoby(w.KlubowiczId);
                w.NazwaRecepcjonisty = w.RecepcjonistaId.HasValue ? ZnajdzNazweOsoby(w.RecepcjonistaId.Value) : "System";
                _wejscia.Add(w);
            }

            if (zaznaczoneZajeciaId.HasValue)
            {
                var z = _zajecia.FirstOrDefault(x => x.Id == zaznaczoneZajeciaId.Value);
                if (z != null)
                {
                    Tabela_Zajec.SelectedItem = z;
                    OdswiezZapisy(z.Id);
                }
                else _zapisy.Clear();
            }
            else if (_zajecia.Count > 0)
            {
                OdswiezZapisy(_zajecia[0].Id);
            }
            else _zapisy.Clear();

            Tekst_Statystyka.Text = $"Klubowicze: {_klubowicze.Count} | Karnety: {_karnety.Count} | Zajęcia: {_zajecia.Count}";
        }

        private void OdswiezZapisy(int zajeciaId)
        {
            _zapisy.Clear();
            foreach (var zapis in _baza.PobierzZapisy(zajeciaId))
            {
                zapis.NazwaKlubowicza = ZnajdzNazweOsoby(zapis.KlubowiczId);
                _zapisy.Add(zapis);
            }
        }

        private string ZnajdzNazweOsoby(int id) =>
            _osoby.FirstOrDefault(o => o.Id == id)?.PelneImieINazwisko ?? "-";

        private static decimal ParsujKwote(string tekst)
        {
            string czysty = tekst.Trim().Replace(',', '.');
            if (!decimal.TryParse(czysty, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal wynik))
                throw new ArgumentException("Podaj poprawną kwotę (np. 150,00).");
            return wynik;
        }

        private static TimeSpan ParsujGodzine(string tekst)
        {
            if (!TimeSpan.TryParse(tekst.Trim(), out TimeSpan godzina) || godzina <= TimeSpan.Zero || godzina >= TimeSpan.FromDays(1))
                throw new ArgumentException("Podaj godzinę w formacie HH:mm (np. 14:00).");
            return godzina;
        }

        private void Zakoncz_Program(object sender, RoutedEventArgs e) => Close();
        private void Odswiez_Click(object sender, RoutedEventArgs e) => OdswiezDane();

        // OSOBY

        private void Zmiana_Roli(object sender, SelectionChangedEventArgs e)
        {
            if (Panel_Klubowicz == null || Panel_Instruktor == null || Panel_Recepcjonista == null) return;
            string rola = (Lista_Rol.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";

            Panel_Klubowicz.Visibility = rola == "Klubowicz" ? Visibility.Visible : Visibility.Collapsed;
            Panel_Instruktor.Visibility = rola == "Instruktor" ? Visibility.Visible : Visibility.Collapsed;
            Panel_Recepcjonista.Visibility = rola == "Recepcjonista" ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Zmiana_Zaznaczenia_Osoby(object sender, SelectionChangedEventArgs e)
        {
            if (Tabela_Osob.SelectedItem is not Osoba o) return;

            Lista_Rol.IsEnabled = false;
            Tekst_Imie.Text = o.Imie;
            Tekst_Nazwisko.Text = o.Nazwisko;
            Tekst_Email.Text = o.Email;
            Tekst_Telefon.Text = o.Telefon;

            if (o is Klubowicz k)
            {
                Lista_Rol.SelectedIndex = 0;
                Tekst_Numer_Karty.Text = k.NumerKarty;
                Data_Dolaczenia.SelectedDate = k.DataDolaczenia;
                Pole_Aktywny.IsChecked = k.CzyAktywny;
            }
            else if (o is Instruktor i)
            {
                Lista_Rol.SelectedIndex = 1;
                Tekst_Specjalizacja.Text = i.Specjalizacja;
                Tekst_Stawka.Text = i.StawkaGodzinowa.ToString("0.00");
                Tekst_Certyfikat.Text = i.Certyfikat;
            }
            else if (o is Recepcjonista r)
            {
                Lista_Rol.SelectedIndex = 2;
                Tekst_Stanowisko.Text = r.Stanowisko;
                Lista_Zmian.SelectedIndex = r.Zmiana == "Popołudniowa" ? 1 : r.Zmiana == "Weekendowa" ? 2 : 0;
            }
        }

        private void WyczyscOsobe()
        {
            Tabela_Osob.SelectedItem = null;
            Lista_Rol.IsEnabled = true;
            Tekst_Imie.Text = Tekst_Nazwisko.Text = Tekst_Email.Text = Tekst_Telefon.Text = "";
            Tekst_Numer_Karty.Text = Tekst_Specjalizacja.Text = Tekst_Stawka.Text = Tekst_Certyfikat.Text = Tekst_Stanowisko.Text = "";
            Data_Dolaczenia.SelectedDate = DateTime.Today;
            Pole_Aktywny.IsChecked = true;
            Lista_Zmian.SelectedIndex = 0;
        }

        private void Dodaj_Osobe_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string rola = (Lista_Rol.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Klubowicz";
                Osoba nowa = rola switch
                {
                    "Klubowicz" => new Klubowicz(Tekst_Imie.Text, Tekst_Nazwisko.Text, Tekst_Email.Text, Tekst_Telefon.Text,
                        Tekst_Numer_Karty.Text, Data_Dolaczenia.SelectedDate ?? DateTime.Today, Pole_Aktywny.IsChecked == true),
                    "Instruktor" => new Instruktor(Tekst_Imie.Text, Tekst_Nazwisko.Text, Tekst_Email.Text, Tekst_Telefon.Text,
                        Tekst_Specjalizacja.Text, ParsujKwote(Tekst_Stawka.Text), Tekst_Certyfikat.Text),
                    _ => new Recepcjonista(Tekst_Imie.Text, Tekst_Nazwisko.Text, Tekst_Email.Text, Tekst_Telefon.Text,
                        Tekst_Stanowisko.Text, (Lista_Zmian.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Poranna")
                };

                _baza.DodajOsobe(nowa);
                OdswiezDane();
                WyczyscOsobe();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd danych", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Edytuj_Osobe_Click(object sender, RoutedEventArgs e)
        {
            if (Tabela_Osob.SelectedItem is not Osoba o) return;

            try
            {
                o.Imie = Tekst_Imie.Text;
                o.Nazwisko = Tekst_Nazwisko.Text;
                o.Email = Tekst_Email.Text;
                o.Telefon = Tekst_Telefon.Text;

                if (o is Klubowicz k)
                {
                    k.NumerKarty = Tekst_Numer_Karty.Text;
                    k.DataDolaczenia = Data_Dolaczenia.SelectedDate ?? DateTime.Today;
                    k.CzyAktywny = Pole_Aktywny.IsChecked == true;
                }
                else if (o is Instruktor i)
                {
                    i.Specjalizacja = Tekst_Specjalizacja.Text;
                    i.StawkaGodzinowa = ParsujKwote(Tekst_Stawka.Text);
                    i.Certyfikat = Tekst_Certyfikat.Text;
                }
                else if (o is Recepcjonista r)
                {
                    r.Stanowisko = Tekst_Stanowisko.Text;
                    r.Zmiana = (Lista_Zmian.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Poranna";
                }

                _baza.ZaktualizujOsobe(o);
                OdswiezDane();
                WyczyscOsobe();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd danych", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Usun_Osobe_Click(object sender, RoutedEventArgs e)
        {
            if (Tabela_Osob.SelectedItem is not Osoba o) return;
            _baza.UsunOsobe(o.Id);
            OdswiezDane();
            WyczyscOsobe();
        }

        private void Wyczysc_Osobe_Click(object sender, RoutedEventArgs e) => WyczyscOsobe();

        // KARNETY 

        private void Zmiana_Typu_Karnetu(object sender, SelectionChangedEventArgs e)
        {
            if (Panel_Open == null || Panel_Poranny == null || Panel_Wejsciowy == null) return;
            string typ = (Lista_Typow_Karnetu.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";

            Panel_Open.Visibility = typ == "Open" ? Visibility.Visible : Visibility.Collapsed;
            Panel_Poranny.Visibility = typ == "Poranny" ? Visibility.Visible : Visibility.Collapsed;
            Panel_Wejsciowy.Visibility = typ == "Wejściowy" ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Zmiana_Zaznaczenia_Karnetu(object sender, SelectionChangedEventArgs e)
        {
            if (Tabela_Karnetow.SelectedItem is not Karnet k) return;

            Lista_Typow_Karnetu.IsEnabled = false;
            Lista_Klubowiczow_Karnet.SelectedValue = k.KlubowiczId;
            Data_Karnet_Od.SelectedDate = k.DataRozpoczecia;
            Data_Karnet_Do.SelectedDate = k.DataZakonczenia;
            Tekst_Cena.Text = k.Cena.ToString("0.00");

            if (k is KarnetOpen ko)
            {
                Lista_Typow_Karnetu.SelectedIndex = 0;
                Pole_Sauny.IsChecked = ko.CzyStrefaSaun;
                Pole_Basen.IsChecked = ko.CzyStrefaBasen;
            }
            else if (k is KarnetPoranny kp)
            {
                Lista_Typow_Karnetu.SelectedIndex = 1;
                Tekst_Godzina_Do.Text = kp.GodzinaGranicznaTekst;
            }
            else if (k is KarnetWejsciowy kw)
            {
                Lista_Typow_Karnetu.SelectedIndex = 2;
                Tekst_Pula_Wejsc.Text = kw.LiczbaWejscPoczatkowa.ToString();
                Tekst_Pozostale_Wejscia.Text = kw.PozostaleWejscia.ToString();
            }
        }

        private void WyczyscKarnet()
        {
            Tabela_Karnetow.SelectedItem = null;
            Lista_Typow_Karnetu.IsEnabled = true;
            Lista_Klubowiczow_Karnet.SelectedIndex = -1;
            Data_Karnet_Od.SelectedDate = DateTime.Today;
            Data_Karnet_Do.SelectedDate = DateTime.Today.AddMonths(1);
            Tekst_Cena.Text = "";
            Pole_Sauny.IsChecked = Pole_Basen.IsChecked = false;
            Tekst_Godzina_Do.Text = "14:00";
            Tekst_Pula_Wejsc.Text = Tekst_Pozostale_Wejscia.Text = "10";
        }

        private void Dodaj_Karnet_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Lista_Klubowiczow_Karnet.SelectedItem is not Klubowicz klubowicz)
                    throw new ArgumentException("Wybierz klubowicza.");

                DateTime od = Data_Karnet_Od.SelectedDate ?? DateTime.Today;
                DateTime doD = Data_Karnet_Do.SelectedDate ?? DateTime.Today.AddMonths(1);
                decimal cena = ParsujKwote(Tekst_Cena.Text);
                string typ = (Lista_Typow_Karnetu.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Open";

                Karnet nowy = typ switch
                {
                    "Open" => new KarnetOpen(klubowicz.Id, od, doD, cena, Pole_Sauny.IsChecked == true, Pole_Basen.IsChecked == true),
                    "Poranny" => new KarnetPoranny(klubowicz.Id, od, doD, cena, ParsujGodzine(Tekst_Godzina_Do.Text)),
                    _ => new KarnetWejsciowy(klubowicz.Id, od, doD, cena, int.Parse(Tekst_Pula_Wejsc.Text), int.Parse(Tekst_Pozostale_Wejscia.Text))
                };

                _baza.DodajKarnet(nowy);
                OdswiezDane();
                WyczyscKarnet();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd danych", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Edytuj_Karnet_Click(object sender, RoutedEventArgs e)
        {
            if (Tabela_Karnetow.SelectedItem is not Karnet k) return;

            try
            {
                if (Lista_Klubowiczow_Karnet.SelectedItem is not Klubowicz klubowicz)
                    throw new ArgumentException("Wybierz klubowicza.");

                k.KlubowiczId = klubowicz.Id;
                k.DataRozpoczecia = Data_Karnet_Od.SelectedDate ?? DateTime.Today;
                k.DataZakonczenia = Data_Karnet_Do.SelectedDate ?? DateTime.Today;
                k.Cena = ParsujKwote(Tekst_Cena.Text);

                if (k is KarnetOpen ko)
                {
                    ko.CzyStrefaSaun = Pole_Sauny.IsChecked == true;
                    ko.CzyStrefaBasen = Pole_Basen.IsChecked == true;
                }
                else if (k is KarnetPoranny kp)
                {
                    kp.GodzinaGraniczna = ParsujGodzine(Tekst_Godzina_Do.Text);
                }
                else if (k is KarnetWejsciowy kw)
                {
                    kw.LiczbaWejscPoczatkowa = int.Parse(Tekst_Pula_Wejsc.Text);
                    kw.PozostaleWejscia = int.Parse(Tekst_Pozostale_Wejscia.Text);
                }

                _baza.ZaktualizujKarnet(k);
                OdswiezDane();
                WyczyscKarnet();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd danych", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Usun_Karnet_Click(object sender, RoutedEventArgs e)
        {
            if (Tabela_Karnetow.SelectedItem is not Karnet k) return;
            _baza.UsunKarnet(k.Id);
            OdswiezDane();
            WyczyscKarnet();
        }

        private void Wyczysc_Karnet_Click(object sender, RoutedEventArgs e) => WyczyscKarnet();

        // ZAKŁADKA 3: RECEPCJA

        private void Zarejestruj_Wejscie_Click(object sender, RoutedEventArgs e)
        {
            if (Lista_Klubowiczow_Recepcja.SelectedItem is not Klubowicz klubowicz)
            {
                MessageBox.Show("Wybierz klubowicza.", "Informacja");
                return;
            }

            var recepcjonista = Lista_Recepcjonistow.SelectedItem as Recepcjonista;
            DateTime teraz = DateTime.Now;

            if (!klubowicz.CzyAktywny)
            {
                _baza.DodajWejscie(new RejestrWejsc(klubowicz.Id, recepcjonista?.Id, teraz, "Odmowa", "Konto nieaktywne"));
                OdswiezDane();
                MessageBox.Show("Odmowa: konto klubowicza jest nieaktywne.", "Odmowa", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var karnetyKlubowicza = _karnety.Where(k => k.KlubowiczId == klubowicz.Id).ToList();
            var wazny = karnetyKlubowicza.FirstOrDefault(k => k.CzyWazny(teraz));

            if (wazny != null)
            {
                if (wazny.ZarejestrujUzycie())
                    _baza.ZaktualizujKarnet(wazny);

                string opis = $"Karnet {wazny.TypKarnetu} ({wazny.DodatkoweInformacje})";
                _baza.DodajWejscie(new RejestrWejsc(klubowicz.Id, recepcjonista?.Id, teraz, "Zaakceptowano", opis));
                OdswiezDane();
                MessageBox.Show($"Wejście zaakceptowane!\n{opis}", "OK", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                string powod = karnetyKlubowicza.Count == 0
                    ? "Brak karnetu"
                    : karnetyKlubowicza.OrderByDescending(k => k.DataZakonczenia).First().PowodBrakuWaznosci(teraz);

                _baza.DodajWejscie(new RejestrWejsc(klubowicz.Id, recepcjonista?.Id, teraz, "Odmowa", powod));
                OdswiezDane();
                MessageBox.Show($"Odmowa wejścia:\n{powod}", "Odmowa", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Usun_Wejscie_Click(object sender, RoutedEventArgs e)
        {
            if (Tabela_Wejsc.SelectedItem is not RejestrWejsc w) return;
            _baza.UsunWejscie(w.Id);
            OdswiezDane();
        }

        // ZAJĘCIA I ZAPISY 

        private void Zmiana_Zaznaczenia_Zajec(object sender, SelectionChangedEventArgs e)
        {
            if (Tabela_Zajec.SelectedItem is not ZajeciaGrupowe z) return;

            Tekst_Zajecia_Nazwa.Text = z.Nazwa;
            Lista_Instruktorow.SelectedValue = z.InstruktorId;
            Tekst_Sala.Text = z.Sala;
            Data_Zajecia.SelectedDate = z.DataICzas.Date;
            Tekst_Zajecia_Godzina.Text = z.DataICzas.ToString("HH:mm");
            Tekst_Limit_Miejsc.Text = z.LimitMiejsc.ToString();

            OdswiezZapisy(z.Id);
        }

        private void WyczyscZajecia()
        {
            Tabela_Zajec.SelectedItem = null;
            Tekst_Zajecia_Nazwa.Text = "";
            Lista_Instruktorow.SelectedIndex = -1;
            Tekst_Sala.Text = "Sala A";
            Data_Zajecia.SelectedDate = DateTime.Today.AddDays(1);
            Tekst_Zajecia_Godzina.Text = "18:00";
            Tekst_Limit_Miejsc.Text = "12";
        }

        private void Dodaj_Zajecia_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Lista_Instruktorow.SelectedItem is not Instruktor instr)
                    throw new ArgumentException("Wybierz instruktora.");

                DateTime termin = (Data_Zajecia.SelectedDate ?? DateTime.Today) + ParsujGodzine(Tekst_Zajecia_Godzina.Text);
                int limit = int.Parse(Tekst_Limit_Miejsc.Text);

                _baza.DodajZajecia(new ZajeciaGrupowe(Tekst_Zajecia_Nazwa.Text, instr.Id, Tekst_Sala.Text, termin, limit));
                OdswiezDane();
                WyczyscZajecia();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd danych", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Edytuj_Zajecia_Click(object sender, RoutedEventArgs e)
        {
            if (Tabela_Zajec.SelectedItem is not ZajeciaGrupowe z) return;

            try
            {
                if (Lista_Instruktorow.SelectedItem is not Instruktor instr)
                    throw new ArgumentException("Wybierz instruktora.");

                z.Nazwa = Tekst_Zajecia_Nazwa.Text;
                z.InstruktorId = instr.Id;
                z.Sala = Tekst_Sala.Text;
                z.DataICzas = (Data_Zajecia.SelectedDate ?? DateTime.Today) + ParsujGodzine(Tekst_Zajecia_Godzina.Text);
                z.LimitMiejsc = int.Parse(Tekst_Limit_Miejsc.Text);

                _baza.ZaktualizujZajecia(z);
                OdswiezDane();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd danych", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Usun_Zajecia_Click(object sender, RoutedEventArgs e)
        {
            if (Tabela_Zajec.SelectedItem is not ZajeciaGrupowe z) return;
            _baza.UsunZajecia(z.Id);
            OdswiezDane();
            WyczyscZajecia();
        }

        private void Wyczysc_Zajecia_Click(object sender, RoutedEventArgs e) => WyczyscZajecia();

        private void Zapisz_Na_Zajecia_Click(object sender, RoutedEventArgs e)
        {
            if (Tabela_Zajec.SelectedItem is not ZajeciaGrupowe z)
            {
                MessageBox.Show("Zaznacz zajęcia w górnej tabeli.", "Informacja");
                return;
            }
            if (Lista_Klubowiczow_Zapis.SelectedItem is not Klubowicz k)
            {
                MessageBox.Show("Wybierz klubowicza.", "Informacja");
                return;
            }
            if (!z.CzySaWolneMiejsca)
            {
                MessageBox.Show("Brak wolnych miejsc na te zajęcia.", "Brak miejsc", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!_karnety.Any(kar => kar.KlubowiczId == k.Id && kar.CzyWazny(z.DataICzas)))
            {
                MessageBox.Show("Klubowicz nie ma karnetu ważnego w terminie zajęć.", "Brak karnetu", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (_zapisy.Any(zap => zap.KlubowiczId == k.Id))
            {
                MessageBox.Show("Ten klubowicz jest już zapisany na te zajęcia.", "Duplikat", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _baza.DodajZapis(new ZapisNaZajecia(k.Id, z.Id, DateTime.Now));
            OdswiezDane();
        }

        private void Wypisz_Z_Zajec_Click(object sender, RoutedEventArgs e)
        {
            if (Tabela_Zapisow.SelectedItem is not ZapisNaZajecia zapis) return;
            _baza.UsunZapis(zapis.Id);
            OdswiezDane();
        }
    }
}