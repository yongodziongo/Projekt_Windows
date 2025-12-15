using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace AplikacjaBudzetowaGUI
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }

    public enum TypTransakcji { Przychod, Wydatek }

    public class Kategoria
    {
        public int Id { get; set; }
        public string Nazwa { get; set; }
        public TypTransakcji Typ { get; set; }

        public override string ToString()
        {
            return Nazwa;
        }
    }

    public class Transakcja
    {
        public int Id { get; set; }
        public decimal Kwota { get; set; }
        public DateTime Data { get; set; }
        public TypTransakcji Typ { get; set; }
        public string Opis { get; set; }
        public Kategoria Kategoria { get; set; }
    }

    public class Uzytkownik
    {
        public string Login { get; set; } = "admin";
        public string Haslo { get; set; } = "admin";

        public bool Zaloguj(string l, string h) => l == Login && h == Haslo;
    }

    public class MenedzerFinansow
    {
        public List<Transakcja> Transakcje { get; private set; } = new List<Transakcja>();
        public List<Kategoria> Kategorie { get; private set; } = new List<Kategoria>();
        private int _idCounter = 1;

        public MenedzerFinansow()
        {
            Kategorie.Add(new Kategoria { Id = 1, Nazwa = "Wynagrodzenie", Typ = TypTransakcji.Przychod });
            Kategorie.Add(new Kategoria { Id = 2, Nazwa = "Jedzenie", Typ = TypTransakcji.Wydatek });
            Kategorie.Add(new Kategoria { Id = 3, Nazwa = "Mieszkanie", Typ = TypTransakcji.Wydatek });
            Kategorie.Add(new Kategoria { Id = 4, Nazwa = "Inne", Typ = TypTransakcji.Wydatek });
        }

        public void RejestrujTransakcje(decimal kwota, TypTransakcji typ, string opis, Kategoria kat)
        {
            Transakcje.Add(new Transakcja
            {
                Id = _idCounter++,
                Kwota = kwota,
                Data = DateTime.Now,
                Typ = typ,
                Opis = opis,
                Kategoria = kat
            });
        }

        public decimal WyswietlBilans()
        {
            return Transakcje.Where(t => t.Typ == TypTransakcji.Przychod).Sum(t => t.Kwota) -
                   Transakcje.Where(t => t.Typ == TypTransakcji.Wydatek).Sum(t => t.Kwota);
        }
    }

    public class LoginForm : Form
    {
        private TextBox txtLogin, txtHaslo;
        private Button btnLogin;
        private Uzytkownik user = new Uzytkownik();

        public LoginForm()
        {
            this.Text = "Logowanie";
            this.Size = new Size(300, 200);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblL = new Label { Text = "Login:", Left = 50, Top = 30, Width = 50 };
            txtLogin = new TextBox { Left = 110, Top = 30, Width = 120 };
            
            Label lblH = new Label { Text = "Hasło:", Left = 50, Top = 70, Width = 50 };
            txtHaslo = new TextBox { Left = 110, Top = 70, Width = 120, PasswordChar = '*' };

            btnLogin = new Button { Text = "Zaloguj", Left = 100, Top = 110, Width = 100 };
            btnLogin.Click += BtnLogin_Click;

            this.Controls.Add(lblL); this.Controls.Add(txtLogin);
            this.Controls.Add(lblH); this.Controls.Add(txtHaslo);
            this.Controls.Add(btnLogin);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (user.Zaloguj(txtLogin.Text, txtHaslo.Text))
            {
                this.Hide();
                new MainForm().ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Błędne dane (admin/admin)");
            }
        }
    }

    public class MainForm : Form
    {
        private MenedzerFinansow menedzer = new MenedzerFinansow();
        private DataGridView grid;
        private Label lblBilans;
        private TextBox txtKwota, txtOpis;
        private ComboBox cmbKategoria;
        private RadioButton rbPrzychod, rbWydatek;

        public MainForm()
        {
            this.Text = "Aplikacja do analizy wydatków domowych";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            InitializeUI();
            OdswiezWidok();
        }

        private void InitializeUI()
        {
            GroupBox gbInput = new GroupBox { Text = "Nowa Transakcja", Left = 10, Top = 10, Width = 760, Height = 100 };
            
            Label l1 = new Label { Text = "Kwota:", Left = 10, Top = 25, Width = 50 };
            txtKwota = new TextBox { Left = 60, Top = 22, Width = 80 };

            Label l2 = new Label { Text = "Opis:", Left = 150, Top = 25, Width = 40 };
            txtOpis = new TextBox { Left = 190, Top = 22, Width = 150 };

            Label l3 = new Label { Text = "Kategoria:", Left = 350, Top = 25, Width = 60 };
            cmbKategoria = new ComboBox { Left = 410, Top = 22, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            
            rbPrzychod = new RadioButton { Text = "Przychód", Left = 550, Top = 20, Checked = true };
            rbWydatek = new RadioButton { Text = "Wydatek", Left = 630, Top = 20 };
            rbPrzychod.CheckedChanged += (s, e) => AktualizujKategorie();

            Button btnDodaj = new Button { Text = "Dodaj", Left = 650, Top = 60, Width = 100, Height = 30 };
            btnDodaj.Click += BtnDodaj_Click;

            gbInput.Controls.Add(l1); gbInput.Controls.Add(txtKwota);
            gbInput.Controls.Add(l2); gbInput.Controls.Add(txtOpis);
            gbInput.Controls.Add(l3); gbInput.Controls.Add(cmbKategoria);
            gbInput.Controls.Add(rbPrzychod); gbInput.Controls.Add(rbWydatek);
            gbInput.Controls.Add(btnDodaj);

            grid = new DataGridView { Left = 10, Top = 120, Width = 760, Height = 350, AutoGenerateColumns = false, AllowUserToAddRows = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = "Id", Width = 50 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Data", DataPropertyName = "Data", Width = 100 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Typ", DataPropertyName = "Typ", Width = 80 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Kategoria", DataPropertyName = "Kategoria", Width = 120 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Opis", DataPropertyName = "Opis", Width = 250 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Kwota", DataPropertyName = "Kwota", Width = 100 });

            lblBilans = new Label { Text = "Bilans: 0.00 PLN", Left = 10, Top = 480, Width = 300, Font = new Font("Arial", 14, FontStyle.Bold) };
            
            Button btnWykres = new Button { Text = "Pokaż Wykresy", Left = 600, Top = 480, Width = 150, Height = 40 };
            btnWykres.Click += (s, e) => new ChartForm(menedzer).ShowDialog();

            this.Controls.Add(gbInput);
            this.Controls.Add(grid);
            this.Controls.Add(lblBilans);
            this.Controls.Add(btnWykres);

            AktualizujKategorie();
        }

        private void AktualizujKategorie()
        {
            TypTransakcji typ = rbPrzychod.Checked ? TypTransakcji.Przychod : TypTransakcji.Wydatek;
            cmbKategoria.DataSource = menedzer.Kategorie.Where(k => k.Typ == typ).ToList();
        }

        private void BtnDodaj_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtKwota.Text, out decimal kwota) && cmbKategoria.SelectedItem is Kategoria kat)
            {
                TypTransakcji typ = rbPrzychod.Checked ? TypTransakcji.Przychod : TypTransakcji.Wydatek;
                menedzer.RejestrujTransakcje(kwota, typ, txtOpis.Text, kat);
                OdswiezWidok();
                txtKwota.Clear();
                txtOpis.Clear();
            }
            else
            {
                MessageBox.Show("Podaj poprawną kwotę i wybierz kategorię.");
            }
        }

        private void OdswiezWidok()
        {
            grid.DataSource = null;
            grid.DataSource = menedzer.Transakcje;
            
            decimal bilans = menedzer.WyswietlBilans();
            lblBilans.Text = $"Bilans: {bilans:C}";
            lblBilans.ForeColor = bilans >= 0 ? Color.Green : Color.Red;
        }
    }

    public class ChartForm : Form
    {
        public ChartForm(MenedzerFinansow menedzer)
        {
            this.Text = "Analiza Wydatków";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterParent;

            Chart chart = new Chart();
            chart.Dock = DockStyle.Fill;
            ChartArea area = new ChartArea("MainArea");
            chart.ChartAreas.Add(area);
            Series series = new Series("Wydatki");
            series.ChartType = SeriesChartType.Pie;
            chart.Series.Add(series);

            var dane = menedzer.Transakcje
                .Where(t => t.Typ == TypTransakcji.Wydatek)
                .GroupBy(t => t.Kategoria.Nazwa)
                .Select(g => new { Kat = g.Key, Suma = g.Sum(t => t.Kwota) });

            foreach (var d in dane)
            {
                if (d.Suma > 0)
                    series.Points.AddXY(d.Kat, d.Suma);
            }

            this.Controls.Add(chart);
        }
    }
}