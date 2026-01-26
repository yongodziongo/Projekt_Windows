using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
// Ten using jest konieczny do naprawy błędu WFO1000
using System.ComponentModel;

namespace AplikacjaBudzetowaGUI
{
    // Słowo "partial" jest konieczne do naprawy błędu CS0260
    public partial class EdycjaForm : Form
    {
        // Ten atrybut naprawia błąd WFO1000 (blokuje próbę zapisu tej właściwości przez Designera)
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Transakcja Wynik { get; private set; }
        
        private TextBox txtKwota, txtOpis;
        private ComboBox cmbKategoria;
        private DateTimePicker dtpData;
        private Button btnZapisz, btnAnuluj;
        
        public EdycjaForm(Transakcja t, List<Kategoria> kategorie)
        {
            this.Text = "Edycja Transakcji";
            this.Size = new Size(400, 350);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Theme.Surface;

            // Kopia obiektu, żeby nie modyfikować oryginału póki nie klikniemy Zapisz
            Wynik = new Transakcja 
            { 
                Id = t.Id, 
                Kwota = t.Kwota, 
                Opis = t.Opis, 
                KategoriaNazwa = t.KategoriaNazwa, 
                Typ = t.Typ,
                Data = t.Data 
            };

            InitializeUI(kategorie);
        }

        private void InitializeUI(List<Kategoria> kategorie)
        {
            int y = 20;
            int lblW = 100;
            int ctrlW = 200;
            int x = 40;

            // Pole Data
            Controls.Add(new Label { Text = "Data:", Left = x, Top = y, Width = lblW });
            dtpData = new DateTimePicker { Left = x + lblW, Top = y - 3, Width = ctrlW, Format = DateTimePickerFormat.Short, Value = Wynik.Data };
            Controls.Add(dtpData);
            y += 40;

            // Pole Kwota
            Controls.Add(new Label { Text = "Kwota:", Left = x, Top = y, Width = lblW });
            txtKwota = new TextBox { Left = x + lblW, Top = y - 3, Width = ctrlW, Text = Wynik.Kwota.ToString("0.00") };
            Controls.Add(txtKwota);
            y += 40;

            // Pole Kategoria
            Controls.Add(new Label { Text = "Kategoria:", Left = x, Top = y, Width = lblW });
            cmbKategoria = new ComboBox { Left = x + lblW, Top = y - 3, Width = ctrlW, DropDownStyle = ComboBoxStyle.DropDownList };
            foreach(var k in kategorie) 
            {
                // Dodajemy tylko kategorie pasujące do typu (przychód/wydatek) edytowanej transakcji
                if (k.Typ == Wynik.Typ) cmbKategoria.Items.Add(k.Nazwa);
            }
            if (cmbKategoria.Items.Contains(Wynik.KategoriaNazwa))
                cmbKategoria.SelectedItem = Wynik.KategoriaNazwa;
            else if (cmbKategoria.Items.Count > 0)
                cmbKategoria.SelectedIndex = 0;
            Controls.Add(cmbKategoria);
            y += 40;

            // Pole Opis
            Controls.Add(new Label { Text = "Opis:", Left = x, Top = y, Width = lblW });
            txtOpis = new TextBox { Left = x + lblW, Top = y - 3, Width = ctrlW, Text = Wynik.Opis };
            Controls.Add(txtOpis);
            y += 60;

            // Przyciski
            btnZapisz = new Button { Text = "ZAPISZ", Left = 50, Top = y, Width = 120, Height = 40, BackColor = Theme.Primary, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.OK };
            btnAnuluj = new Button { Text = "Anuluj", Left = 200, Top = y, Width = 120, Height = 40, BackColor = Color.Gray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.Cancel };
            
            btnZapisz.Click += BtnZapisz_Click;

            Controls.Add(btnZapisz);
            Controls.Add(btnAnuluj);
            this.AcceptButton = btnZapisz;
            this.CancelButton = btnAnuluj;
        }

        private void BtnZapisz_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtKwota.Text.Replace(".", ","), out decimal k) && k > 0)
            {
                Wynik.Kwota = k;
                Wynik.Opis = txtOpis.Text;
                Wynik.KategoriaNazwa = cmbKategoria.SelectedItem?.ToString() ?? "Inne";
                Wynik.Data = dtpData.Value;
            }
            else
            {
                MessageBox.Show("Podaj poprawną kwotę.");
                this.DialogResult = DialogResult.None; // Nie zamykaj okna
            }
        }
    }
}