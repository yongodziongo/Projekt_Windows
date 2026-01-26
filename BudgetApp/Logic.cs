using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace AplikacjaBudzetowaGUI
{
    // --- LOGIKA BIZNESOWA ---
    // Ten plik odpowiada za "myślenie" aplikacji: liczenie, zapisywanie, wczytywanie.

    public class MenedzerFinansow
    {
        public List<Transakcja> Transakcje { get; set; } = new List<Transakcja>();
        public List<Kategoria> Kategorie { get; set; } = new List<Kategoria>();
        
        // Zapis w "Moich Dokumentach" jest bezpieczniejszy niż w folderze Program Files
        private string sciezkaPliku = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "budzet_domowy_data.xml");

        public MenedzerFinansow()
        {
            WczytajDane();
            InicjujKategorieDomyslne();
        }

        private void InicjujKategorieDomyslne()
        {
            if (!Kategorie.Any())
            {
                Kategorie.Add(new Kategoria { Nazwa = "Wynagrodzenie", Typ = TypTransakcji.Przychod });
                Kategorie.Add(new Kategoria { Nazwa = "Premia", Typ = TypTransakcji.Przychod });
                Kategorie.Add(new Kategoria { Nazwa = "Inne Wpływy", Typ = TypTransakcji.Przychod });
                
                Kategorie.Add(new Kategoria { Nazwa = "Jedzenie", Typ = TypTransakcji.Wydatek });
                Kategorie.Add(new Kategoria { Nazwa = "Mieszkanie", Typ = TypTransakcji.Wydatek });
                Kategorie.Add(new Kategoria { Nazwa = "Transport", Typ = TypTransakcji.Wydatek });
                Kategorie.Add(new Kategoria { Nazwa = "Rozrywka", Typ = TypTransakcji.Wydatek });
                Kategorie.Add(new Kategoria { Nazwa = "Inne", Typ = TypTransakcji.Wydatek });
            }
        }

        public void RejestrujTransakcje(decimal kwota, TypTransakcji typ, string opis, Kategoria kat)
        {
            int noweId = Transakcje.Any() ? Transakcje.Max(t => t.Id) + 1 : 1;
            Transakcje.Add(new Transakcja
            {
                Id = noweId,
                Kwota = kwota,
                Data = DateTime.Now,
                Typ = typ,
                Opis = opis,
                KategoriaNazwa = kat != null ? kat.Nazwa : "Inne"
            });
            ZapiszDane();
        }

        public void UsunTransakcje(int id)
        {
            var item = Transakcje.FirstOrDefault(x => x.Id == id);
            if (item != null)
            {
                Transakcje.Remove(item);
                ZapiszDane();
            }
        }
        
        public void EdytujTransakcje(Transakcja zmienionaTransakcja)
        {
            var staryWpis = Transakcje.FirstOrDefault(x => x.Id == zmienionaTransakcja.Id);
            if (staryWpis != null)
            {
                staryWpis.Kwota = zmienionaTransakcja.Kwota;
                staryWpis.Opis = zmienionaTransakcja.Opis;
                staryWpis.KategoriaNazwa = zmienionaTransakcja.KategoriaNazwa;
                staryWpis.Typ = zmienionaTransakcja.Typ;
                // Daty zazwyczaj nie zmieniamy przy prostej edycji, ale można:
                staryWpis.Data = zmienionaTransakcja.Data; 
            
                ZapiszDane();
            }
        }
    
        
        public void EksportujDoCSV(string sciezka)
        {
            using (StreamWriter sw = new StreamWriter(sciezka))
            {
                // Nagłówek kolumn
                sw.WriteLine("ID;Data;Typ;Kategoria;Opis;Kwota");

                // Dane
                foreach (var t in Transakcje)
                {
                    string linia = $"{t.Id};{t.Data:yyyy-MM-dd HH:mm};{t.Typ};{t.KategoriaNazwa};{t.Opis};{t.Kwota}";
                    sw.WriteLine(linia);
                }
            }
        }
        

        public decimal Bilans()
        {
            return Transakcje.Where(t => t.Typ == TypTransakcji.Przychod).Sum(t => t.Kwota) -
                   Transakcje.Where(t => t.Typ == TypTransakcji.Wydatek).Sum(t => t.Kwota);
        }

        private void ZapiszDane()
        {
            // Mechanizm ponawiania zapisu w przypadku blokady pliku
            int proby = 3;
            while (proby > 0)
            {
                try
                {
                    var serializer = new XmlSerializer(typeof(List<Transakcja>));
                    using (var stream = new FileStream(sciezkaPliku, FileMode.Create, FileAccess.Write, FileShare.None))
                    {
                        serializer.Serialize(stream, Transakcje);
                    }
                    return; 
                }
                catch (IOException)
                {
                    proby--;
                    Thread.Sleep(500); // Czekamy pół sekundy
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Błąd zapisu: {ex.Message}", "Ostrzeżenie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            MessageBox.Show("Nie można zapisać danych - plik jest zablokowany przez inny proces.", "Błąd Zapisu", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void WczytajDane()
        {
            if (File.Exists(sciezkaPliku))
            {
                try
                {
                    XmlSerializer xs = new XmlSerializer(typeof(List<Transakcja>));
                    using (StreamReader sr = new StreamReader(sciezkaPliku))
                    {
                        var wczytane = (List<Transakcja>)xs.Deserialize(sr);
                        if (wczytane != null) 
                        {
                            Transakcje = wczytane;
                            // Naprawa danych historycznych
                            foreach(var t in Transakcje)
                            {
                                if (string.IsNullOrEmpty(t.KategoriaNazwa)) t.KategoriaNazwa = "Inne";
                            }
                        }
                    }
                }
                catch 
                { 
                    Transakcje = new List<Transakcja>();
                }
            }
        }
    }
}