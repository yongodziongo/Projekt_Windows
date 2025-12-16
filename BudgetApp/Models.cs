using System;

namespace AplikacjaBudzetowaGUI
{
    // --- MODELE DANYCH ---
    // Ten plik zawiera tylko definicje obiektów, na których operujemy.
    
    public enum TypTransakcji 
    { 
        Przychod, 
        Wydatek 
    }

    public class Kategoria
    {
        public string Nazwa { get; set; }
        public TypTransakcji Typ { get; set; }
        
        public override string ToString() => Nazwa;
    }

    public class Transakcja
    {
        public int Id { get; set; }
        public decimal Kwota { get; set; }
        public DateTime Data { get; set; }
        public TypTransakcji Typ { get; set; }
        public string Opis { get; set; }
        // Domyślna wartość "Inne" zapobiega błędom, gdy wczytujemy stare dane bez kategorii
        public string KategoriaNazwa { get; set; } = "Inne"; 
    }
}