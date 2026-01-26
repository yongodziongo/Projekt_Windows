using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace AplikacjaBudzetowaGUI
{
    public class MainForm : Form
    {
        private MenedzerFinansow menedzer = new MenedzerFinansow();
        
        // --- Komponenty UI ---
        private DataGridView grid;
        private Chart chartBilans;      // Prawy dolny (kołowy)
        private Chart chartKategorie;   // Prawy górny (słupkowy)
        private TabControl tabMiesiace;
        
        // Pola formularza
        private TextBox txtKwota, txtOpis;
        private ComboBox cmbKategoria;
        private RadioButton rbPrzychod, rbWydatek;
        private Button btnEksport;
        
        // Statystyki i Etykiety
        private Label lblBilans;
        private Label lblStatusWykresu;
        private Label lblStatLiczba;
        private Label lblStatMax;
        private Label lblStatSrednia;
        private ProgressBar pbBudzet;
        private Label lblBudzetInfo;

        public MainForm()
        {
            this.Text = "Aplikacja Budżetowa Pro - Centrum Dowodzenia";
            this.Size = new Size(1300, 800); 
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = Theme.MainFont;
            this.BackColor = Theme.Background;

            InitializeUI();
            GenerujZakladkiDat();
            OdswiezWidok();
        }

        private void InitializeUI()
        {
            // 1. GŁÓWNY KONTERER (PIONOWY)
            // To realizuje Twoją czerwoną strzałkę LEWO <-> PRAWO
            SplitContainer splitGlowny = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical, // Dzieli ekran na Lewo i Prawo
                SplitterDistance = 800,             // Szerokość lewej części
                SplitterWidth = 8,                  // Grubość paska do chwytania
                BackColor = Theme.Background
            };

            // 2. LEWA STRONA (POZIOMY)
            // Dzieli lewą stronę na: Formularz (Góra) i Tabelę (Dół)
            SplitContainer splitLewy = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 280, // Wysokość formularza
                FixedPanel = FixedPanel.Panel1, // Formularz nie zmienia wysokości przy skalowaniu okna
                SplitterWidth = 6
            };

            // 3. PRAWA STRONA (POZIOMY)
            // To realizuje Twoją czerwoną strzałkę GÓRA <-> DÓŁ (po prawej)
            SplitContainer splitPrawy = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 450, // Wysokość Panelu Statystyk
                SplitterWidth = 6
            };

            // --- KONFIGURACJA LEWEJ STRONY ---

            // A. Góra Lewa: Formularz
            Panel panelForm = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface, Padding = new Padding(10) };
            panelForm.Controls.Add(CreateInputGroup());
            splitLewy.Panel1.Controls.Add(panelForm);

            // B. Dół Lewa: Tabela + Zakładki
            Panel panelGrid = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Background };
            grid = CreateGrid();
            tabMiesiace = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10) };
            tabMiesiace.SelectedIndexChanged += (s, e) => OdswiezWidok();
            
            // Ustawienie zakładek nad gridem
            tabMiesiace.Dock = DockStyle.Top;
            tabMiesiace.Height = 28;
            
            panelGrid.Controls.Add(grid);
            panelGrid.Controls.Add(tabMiesiace);
            grid.BringToFront(); // Grid wypełnia resztę pod zakładkami
            tabMiesiace.SendToBack();

            splitLewy.Panel2.Controls.Add(panelGrid);

            // Menu kontekstowe
            ContextMenuStrip ctxMenu = new ContextMenuStrip();
            ctxMenu.Items.Add("Usuń wybrane").Click += (s, e) => UsunZaznaczone();
            grid.ContextMenuStrip = ctxMenu;

            // --- KONFIGURACJA PRAWEJ STRONY ---

            // C. Góra Prawa: Panel Analityczny (Statystyki + Wykres Top)
            Panel panelDash = CreateDashboardPanel();
            panelDash.BackColor = Theme.Surface;
            splitPrawy.Panel1.Controls.Add(panelDash);

            // D. Dół Prawa: Wykres Kołowy
            Panel panelPie = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface, Padding = new Padding(10) };
            lblStatusWykresu = new Label { Text = "Ładowanie...", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
            panelPie.Controls.Add(lblStatusWykresu);
            try 
            { 
                chartBilans = CreatePieChart(); 
                panelPie.Controls.Add(chartBilans); 
                chartBilans.BringToFront(); 
            } 
            catch { chartBilans = null; }
            splitPrawy.Panel2.Controls.Add(panelPie);


            // --- SKŁADANIE WSZYSTKIEGO ---
            splitGlowny.Panel1.Controls.Add(splitLewy);
            splitGlowny.Panel2.Controls.Add(splitPrawy);

            // Stopka (Stan Konta)
            Panel footerPanel = new Panel { Dock = DockStyle.Bottom, Height = 50, BackColor = Theme.Primary };
            lblBilans = new Label 
            { 
                Dock = DockStyle.Fill, 
                TextAlign = ContentAlignment.MiddleCenter, 
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White 
            };
            footerPanel.Controls.Add(lblBilans);

            this.Controls.Add(splitGlowny);
            this.Controls.Add(footerPanel);

            AktualizujKategorie();
        }

        // --- METODY TWORZĄCE KOMPONENTY (BEZ ZMIAN W LOGICE) ---

        private GroupBox CreateInputGroup()
        {
            GroupBox gb = new GroupBox { Text = "Nowa Transakcja", Dock = DockStyle.Fill, ForeColor = Theme.Primary, Padding = new Padding(15) };
            
            int y = 40;
            // Kwota
            gb.Controls.Add(new Label { Text = "Kwota (PLN):", Location = new Point(20, y), AutoSize = true });
            txtKwota = new TextBox { Location = new Point(20, y + 25), Width = 150, Font = new Font("Segoe UI", 11) };
            gb.Controls.Add(txtKwota);

            // Kategoria
            gb.Controls.Add(new Label { Text = "Kategoria:", Location = new Point(200, y), AutoSize = true });
            cmbKategoria = new ComboBox { Location = new Point(200, y + 25), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            gb.Controls.Add(cmbKategoria);

            y += 70;
            // Opis
            gb.Controls.Add(new Label { Text = "Opis:", Location = new Point(20, y), AutoSize = true });
            txtOpis = new TextBox { Location = new Point(20, y + 25), Width = 400, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            gb.Controls.Add(txtOpis);

            y += 60;
            // Radio
            rbPrzychod = new RadioButton { Text = "Przychód (+)", Location = new Point(20, y), Checked = true, ForeColor = Theme.Secondary, Font = new Font(Theme.MainFont, FontStyle.Bold), AutoSize = true };
            rbWydatek = new RadioButton { Text = "Wydatek (-)", Location = new Point(160, y), ForeColor = Theme.Accent, Font = new Font(Theme.MainFont, FontStyle.Bold), AutoSize = true };
            rbPrzychod.CheckedChanged += (s, e) => AktualizujKategorie();
            gb.Controls.AddRange(new Control[] { rbPrzychod, rbWydatek });

            // Przyciski (zakotwiczone do prawej strony)
            Button btnDodaj = new Button 
            { 
                Text = "DODAJ", Size = new Size(160, 45), 
                Location = new Point(gb.Width - 180, 30), Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Theme.Primary, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand 
            };
            btnDodaj.Click += BtnDodaj_Click;

            btnEksport = new Button 
            { 
                Text = "EKSPORT CSV", Size = new Size(160, 45), 
                Location = new Point(gb.Width - 180, 85), Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand 
            };
            btnEksport.Click += BtnEksport_Click;

            gb.Controls.Add(btnDodaj);
            gb.Controls.Add(btnEksport);
            return gb;
        }

        private Panel CreateDashboardPanel()
        {
            Panel p = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            
            // Używamy TableLayoutPanel żeby ładnie rozciągał wykres
            TableLayoutPanel table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 1
            };
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F)); // Stała wysokość dla kafelków
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // Wykres zajmuje resztę
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F)); // Pasek na dole

            // 1. Kafelki
            FlowLayoutPanel statsPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
            lblStatLiczba = CreateStatLabel("Operacje");
            lblStatMax = CreateStatLabel("Max Wydatek");
            lblStatSrednia = CreateStatLabel("Śr. Wydatki");
            statsPanel.Controls.AddRange(new Control[] { lblStatLiczba, lblStatMax, lblStatSrednia });

            // 2. Wykres Top
            chartKategorie = CreateBarChart();

            // 3. Pasek
            Panel limitPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 5, 0, 0) };
            lblBudzetInfo = new Label { Text = "Wykorzystanie: 0%", Dock = DockStyle.Top, Height = 20, Font = new Font("Segoe UI", 8, FontStyle.Bold) };
            pbBudzet = new ProgressBar { Dock = DockStyle.Top, Height = 20, Value = 0 };
            limitPanel.Controls.Add(pbBudzet);
            limitPanel.Controls.Add(lblBudzetInfo);

            table.Controls.Add(statsPanel, 0, 0);
            table.Controls.Add(chartKategorie, 0, 1);
            table.Controls.Add(limitPanel, 0, 2);

            p.Controls.Add(table);
            return p;
        }

        private Label CreateStatLabel(string title)
        {
            return new Label
            {
                Text = $"{title}\n-",
                AutoSize = false,
                Width = 120, Height = 60,
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.White,
                Margin = new Padding(3),
                Font = new Font("Segoe UI", 9)
            };
        }

        // --- RESZTA LOGIKI (BEZ ZMIAN) ---

        private Chart CreatePieChart()
        {
            var c = new Chart { Dock = DockStyle.Fill };
            ChartArea area = new ChartArea("PieArea");
            c.ChartAreas.Add(area);
            c.Titles.Add(new Title("Struktura Bilansu", Docking.Top, new Font("Segoe UI", 12, FontStyle.Bold), Color.Black));
            Series s = new Series("Bilans") { ChartType = SeriesChartType.Pie, IsValueShownAsLabel = true, LabelForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            c.Series.Add(s);
            c.PaletteCustomColors = new Color[] { Theme.Secondary, Theme.Accent };
            return c;
        }

        private Chart CreateBarChart()
        {
            var c = new Chart { Dock = DockStyle.Fill };
            ChartArea area = new ChartArea("BarArea");
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.Enabled = false;
            area.AxisX.LabelStyle.Enabled = false; 
            c.ChartAreas.Add(area);
            c.Titles.Add(new Title("Top Wydatki", Docking.Top, new Font("Segoe UI", 10, FontStyle.Bold), Color.Gray));
            Series s = new Series("Kategorie") { ChartType = SeriesChartType.Bar, IsValueShownAsLabel = true };
            c.Series.Add(s);
            c.Palette = ChartColorPalette.SeaGreen;
            return c;
        }

        private DataGridView CreateGrid()
        {
            var dg = new DataGridView
            {
                Dock = DockStyle.Fill, BackgroundColor = Theme.Background, BorderStyle = BorderStyle.None,
                AutoGenerateColumns = false, AllowUserToAddRows = false, ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, RowHeadersVisible = false,
                EnableHeadersVisualStyles = false
            };
            dg.ColumnHeadersDefaultCellStyle.BackColor = Theme.Primary;
            dg.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dg.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dg.ColumnHeadersHeight = 35;

            dg.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = "Id", Width = 40 });
            dg.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Data", DataPropertyName = "Data", Width = 110, DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" } });
            dg.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Typ", DataPropertyName = "Typ", Width = 80 });
            dg.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Kategoria", DataPropertyName = "KategoriaNazwa", Width = 140 });
            dg.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Opis", DataPropertyName = "Opis", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dg.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Kwota", DataPropertyName = "Kwota", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2", Alignment = DataGridViewContentAlignment.MiddleRight, Font = new Font("Segoe UI", 9, FontStyle.Bold) } });

            dg.CellFormatting += (s, e) => {
                if (dg.Columns[e.ColumnIndex].HeaderText == "Kwota" && e.Value != null) {
                    var row = dg.Rows[e.RowIndex].DataBoundItem as Transakcja;
                    if (row != null) e.CellStyle.ForeColor = row.Typ == TypTransakcji.Przychod ? Theme.Secondary : Theme.Accent;
                }
            };
            dg.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EdytujWiersz(); };
            return dg;
        }

        private void AktualizujKategorie()
        {
            TypTransakcji typ = rbPrzychod.Checked ? TypTransakcji.Przychod : TypTransakcji.Wydatek;
            cmbKategoria.DataSource = menedzer.Kategorie.Where(k => k.Typ == typ).ToList();
        }

        private void GenerujZakladkiDat()
        {
            string wybrana = tabMiesiace.SelectedTab?.Text;
            tabMiesiace.TabPages.Clear();
            tabMiesiace.TabPages.Add("Wszystkie");
            var miesiace = menedzer.Transakcje.Select(t => t.Data.ToString("yyyy-MM")).Distinct().OrderByDescending(d => d).ToList();
            foreach (var m in miesiace)
            {
                if (DateTime.TryParse(m + "-01", out DateTime dt))
                    tabMiesiace.TabPages.Add(dt.ToString("MMMM yyyy"));
            }
            foreach (TabPage tab in tabMiesiace.TabPages)
            {
                if (tab.Text == wybrana) { tabMiesiace.SelectedTab = tab; break; }
            }
        }

        private void OdswiezWidok()
        {
            var wszystkie = menedzer.Transakcje.OrderByDescending(t => t.Data).ToList();
            var filtrowane = wszystkie;
            string nazwaOkresu = "Wszystkie";

            if (tabMiesiace.SelectedTab != null && tabMiesiace.SelectedTab.Text != "Wszystkie")
            {
                nazwaOkresu = tabMiesiace.SelectedTab.Text;
                filtrowane = wszystkie.Where(t => t.Data.ToString("MMMM yyyy") == nazwaOkresu).ToList();
            }

            grid.DataSource = null;
            grid.DataSource = filtrowane;

            decimal stanKonta = menedzer.Bilans();
            lblBilans.Text = $"Stan konta: {stanKonta:C2}";
            lblBilans.BackColor = stanKonta >= 0 ? Theme.Secondary : Theme.Accent;

            decimal przychody = filtrowane.Where(t => t.Typ == TypTransakcji.Przychod).Sum(t => t.Kwota);
            decimal wydatki = filtrowane.Where(t => t.Typ == TypTransakcji.Wydatek).Sum(t => t.Kwota);

            // Statystyki
            lblStatLiczba.Text = $"Operacje\n{filtrowane.Count}";
            decimal maxWydatek = filtrowane.Where(t => t.Typ == TypTransakcji.Wydatek).Select(t => t.Kwota).DefaultIfEmpty(0).Max();
            lblStatMax.Text = $"Max Wydatek\n{maxWydatek:C0}";
            
            double dni = 30;
            if (nazwaOkresu != "Wszystkie" && DateTime.TryParse("01 " + nazwaOkresu, out DateTime dataMiesiaca))
                dni = DateTime.DaysInMonth(dataMiesiaca.Year, dataMiesiaca.Month);
            
            decimal srednia = wydatki / (decimal)dni;
            lblStatSrednia.Text = $"Śr. Wydatki\n{srednia:C0} / dzień";

            int procent = przychody > 0 ? (int)((wydatki / przychody) * 100) : 0;
            if (procent > 100) procent = 100;
            pbBudzet.Value = procent;
            lblBudzetInfo.Text = $"Wykorzystano {procent}% przychodów";
            lblBudzetInfo.ForeColor = procent > 90 ? Color.Red : (procent > 70 ? Color.Orange : Color.Green);

            AktualizujWykresy(przychody, wydatki, filtrowane, nazwaOkresu);
        }

        private void AktualizujWykresy(decimal p, decimal w, List<Transakcja> dane, string tytul)
        {
            if (chartBilans != null)
            {
                chartBilans.Series[0].Points.Clear();
                chartBilans.Titles[0].Text = $"Bilans: {tytul}";
                if (p > 0 || w > 0)
                {
                    if (p > 0) chartBilans.Series[0].Points.AddXY("Przychody", p);
                    if (w > 0) chartBilans.Series[0].Points.AddXY("Wydatki", w);
                    chartBilans.Series[0].Points[0].Color = Theme.Secondary;
                    if(chartBilans.Series[0].Points.Count > 1) chartBilans.Series[0].Points[1].Color = Theme.Accent;
                    else if (w > 0 && p == 0) chartBilans.Series[0].Points[0].Color = Theme.Accent;
                    chartBilans.Visible = true;
                }
                else chartBilans.Visible = false;
            }

            if (chartKategorie != null)
            {
                var s = chartKategorie.Series[0];
                s.Points.Clear();
                var top = dane.Where(t => t.Typ == TypTransakcji.Wydatek && !string.IsNullOrEmpty(t.KategoriaNazwa))
                              .GroupBy(k => k.KategoriaNazwa)
                              .Select(g => new { Kat = g.Key, Sum = g.Sum(x => x.Kwota) })
                              .OrderBy(x => x.Sum) 
                              .Take(5).ToList();

                foreach(var item in top)
                {
                    int idx = s.Points.AddXY(item.Kat, item.Sum);
                    s.Points[idx].Label = $"{item.Kat}: {item.Sum:C0}";
                }
            }
        }

        private void BtnDodaj_Click(object sender, EventArgs e)
        {
            try
            {
                string kwotaStr = txtKwota.Text.Replace(".", ",");
                if (decimal.TryParse(kwotaStr, out decimal kwota) && cmbKategoria.SelectedItem is Kategoria kat)
                {
                    if (kwota <= 0) { MessageBox.Show("Kwota musi być dodatnia."); return; }
                    TypTransakcji typ = rbPrzychod.Checked ? TypTransakcji.Przychod : TypTransakcji.Wydatek;
                    menedzer.RejestrujTransakcje(kwota, typ, txtOpis.Text, kat);
                    GenerujZakladkiDat();
                    OdswiezWidok();
                    txtKwota.Clear(); txtOpis.Clear(); txtKwota.Focus();
                }
                else MessageBox.Show("Podaj poprawną kwotę i wybierz kategorię.");
            }
            catch (Exception ex) { MessageBox.Show($"Błąd: {ex.Message}"); }
        }

        private void BtnEksport_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV|*.csv", FileName = $"budzet_{DateTime.Now:yyyyMMdd}.csv" };
            if (sfd.ShowDialog() == DialogResult.OK) menedzer.EksportujDoCSV(sfd.FileName);
        }

        private void UsunZaznaczone()
        {
            if (grid.SelectedRows.Count > 0)
            {
                var row = grid.SelectedRows[0].DataBoundItem as Transakcja;
                if (row != null && MessageBox.Show("Usunąć?", "Potwierdź", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    menedzer.UsunTransakcje(row.Id);
                    GenerujZakladkiDat();
                    OdswiezWidok();
                }
            }
        }

        private void EdytujWiersz()
        {
            if (grid.SelectedRows.Count > 0)
            {
                var row = grid.SelectedRows[0].DataBoundItem as Transakcja;
                if (row != null)
                {
                    using (var frm = new EdycjaForm(row, menedzer.Kategorie))
                    {
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            menedzer.EdytujTransakcje(frm.Wynik);
                            GenerujZakladkiDat();
                            OdswiezWidok();
                        }
                    }
                }
            }
        }
    }
}