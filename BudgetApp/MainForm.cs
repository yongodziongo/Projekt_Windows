using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
// Ta linia jest kluczowa. Jeśli jest podkreślona na czerwono, musisz zainstalować pakiet NuGet.
using System.Windows.Forms.DataVisualization.Charting; 

namespace AplikacjaBudzetowaGUI
{
    public class MainForm : Form
    {
        private MenedzerFinansow menedzer = new MenedzerFinansow();
        private DataGridView grid;
        private Chart chart; 
        private Label lblBilans;
        private TextBox txtKwota, txtOpis;
        private ComboBox cmbKategoria;
        private RadioButton rbPrzychod, rbWydatek;
        private Label lblStatusWykresu;

        public MainForm()
        {
            this.Text = "Aplikacja Budżetowa Pro";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = Theme.MainFont;
            this.BackColor = Theme.Background;

            InitializeUI();
            OdswiezWidok();
        }

        private void InitializeUI()
        {
            SplitContainer splitMain = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 180, 
                IsSplitterFixed = true
            };

            Panel headerPanel = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface, Padding = new Padding(20) };
            headerPanel.Controls.Add(CreateInputGroup());
            
            SplitContainer splitData = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 600 
            };

            grid = CreateGrid();
            
            ContextMenuStrip ctxMenu = new ContextMenuStrip();
            var deleteItem = ctxMenu.Items.Add("Usuń wybrane");
            deleteItem.Click += (s, e) => UsunZaznaczone();
            grid.ContextMenuStrip = ctxMenu;

            // --- SEKCJA WYKRESU (ZABEZPIECZONA) ---
            lblStatusWykresu = new Label 
            { 
                Text = "Ładowanie wykresu...", 
                Dock = DockStyle.Fill, 
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.Gray
            };
            splitData.Panel2.Controls.Add(lblStatusWykresu);

            try 
            {
                // Próba utworzenia wykresu. Jeśli brakuje biblioteki, tu wystąpi błąd,
                // ale zostanie złapany przez 'catch', dzięki czemu aplikacja się nie wyłączy.
                chart = CreateChart();
                chart.Visible = false; 
                splitData.Panel2.Controls.Add(chart);
                chart.BringToFront();
            }
            catch (Exception)
            {
                lblStatusWykresu.Text = "Wykres niedostępny.\nZainstaluj pakiet NuGet 'System.Windows.Forms.DataVisualization', aby zobaczyć wykres.";
                chart = null;
            }

            Panel footerPanel = new Panel { Dock = DockStyle.Bottom, Height = 50, BackColor = Theme.Primary };
            lblBilans = new Label 
            { 
                Dock = DockStyle.Fill, 
                TextAlign = ContentAlignment.MiddleCenter, 
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White
            };
            footerPanel.Controls.Add(lblBilans);

            splitMain.Panel1.Controls.Add(headerPanel);
            splitMain.Panel2.Controls.Add(splitData);
            splitData.Panel1.Controls.Add(grid);

            this.Controls.Add(splitMain);
            this.Controls.Add(footerPanel);

            AktualizujKategorie();
        }

        private GroupBox CreateInputGroup()
        {
            GroupBox gb = new GroupBox { Text = "Dodaj Nową Transakcję", Dock = DockStyle.Fill, ForeColor = Theme.Primary };
            
            Label lKwota = new Label { Text = "Kwota (PLN):", Location = new Point(20, 30), AutoSize = true };
            txtKwota = new TextBox { Location = new Point(20, 55), Width = 120 };

            Label lOpis = new Label { Text = "Opis transakcji:", Location = new Point(160, 30), AutoSize = true };
            txtOpis = new TextBox { Location = new Point(160, 55), Width = 250 };

            Label lKat = new Label { Text = "Kategoria:", Location = new Point(430, 30), AutoSize = true };
            cmbKategoria = new ComboBox { Location = new Point(430, 55), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };

            rbPrzychod = new RadioButton { Text = "Przychód (+)", Location = new Point(600, 40), Checked = true, ForeColor = Theme.Secondary, Font = new Font(Theme.MainFont, FontStyle.Bold), AutoSize = true };
            rbWydatek = new RadioButton { Text = "Wydatek (-)", Location = new Point(600, 65), ForeColor = Theme.Accent, Font = new Font(Theme.MainFont, FontStyle.Bold), AutoSize = true };
            
            rbPrzychod.CheckedChanged += (s, e) => AktualizujKategorie();

            Button btnDodaj = new Button 
            { 
                Text = "DODAJ WPIS", 
                Location = new Point(750, 40), 
                Width = 150, 
                Height = 40,
                BackColor = Theme.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnDodaj.FlatAppearance.BorderSize = 0;
            btnDodaj.Click += BtnDodaj_Click;

            gb.Controls.AddRange(new Control[] { lKwota, txtKwota, lOpis, txtOpis, lKat, cmbKategoria, rbPrzychod, rbWydatek, btnDodaj });
            return gb;
        }

        private DataGridView CreateGrid()
        {
            var dg = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Theme.Background,
                BorderStyle = BorderStyle.None,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false
            };

            dg.ColumnHeadersDefaultCellStyle.BackColor = Theme.Primary;
            dg.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dg.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dg.ColumnHeadersHeight = 35;

            dg.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = "Id", Width = 40 });
            dg.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Data", DataPropertyName = "Data", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm" } });
            dg.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Typ", DataPropertyName = "Typ", Width = 80 });
            dg.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Kategoria", DataPropertyName = "KategoriaNazwa", Width = 130 });
            dg.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Opis", DataPropertyName = "Opis", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dg.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Kwota", DataPropertyName = "Kwota", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2", Alignment = DataGridViewContentAlignment.MiddleRight, Font = new Font("Segoe UI", 9, FontStyle.Bold) } });

            dg.CellFormatting += (s, e) => 
            {
                if (dg.Columns[e.ColumnIndex].HeaderText == "Kwota" && e.Value != null)
                {
                    var row = dg.Rows[e.RowIndex].DataBoundItem as Transakcja;
                    if (row != null)
                    {
                         e.CellStyle.ForeColor = row.Typ == TypTransakcji.Przychod ? Theme.Secondary : Theme.Accent;
                    }
                }
            };

            return dg;
        }

        private Chart CreateChart()
        {
            var c = new Chart { Dock = DockStyle.Fill };
            ChartArea area = new ChartArea("MainArea");
            c.ChartAreas.Add(area);
            
            Title t = new Title("Struktura Wydatków", Docking.Top, new Font("Segoe UI", 12, FontStyle.Bold), Color.Black);
            c.Titles.Add(t);

            Series s = new Series("Wydatki") 
            { 
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true,
                LabelForeColor = Color.White 
            };
            c.Series.Add(s);
            c.Palette = ChartColorPalette.SeaGreen;
            return c;
        }

        private void AktualizujKategorie()
        {
            TypTransakcji typ = rbPrzychod.Checked ? TypTransakcji.Przychod : TypTransakcji.Wydatek;
            cmbKategoria.DataSource = menedzer.Kategorie.Where(k => k.Typ == typ).ToList();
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
                    
                    OdswiezWidok();
                    
                    txtKwota.Clear();
                    txtOpis.Clear();
                    txtKwota.Focus();
                }
                else
                {
                    MessageBox.Show("Podaj poprawną kwotę (liczba) i wybierz kategorię.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd dodawania: {ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UsunZaznaczone()
        {
            try
            {
                if (grid.SelectedRows.Count > 0)
                {
                    var row = grid.SelectedRows[0].DataBoundItem as Transakcja;
                    if (row != null)
                    {
                        if (MessageBox.Show("Czy usunąć wpis?", "Potwierdzenie", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        {
                            menedzer.UsunTransakcje(row.Id);
                            OdswiezWidok();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd: {ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OdswiezWidok()
        {
            grid.DataSource = null;
            grid.DataSource = menedzer.Transakcje.OrderByDescending(t => t.Data).ToList();
            
            decimal bilans = menedzer.Bilans();
            lblBilans.Text = $"Stan konta: {bilans:C2}";
            lblBilans.BackColor = bilans >= 0 ? Theme.Secondary : Theme.Accent;

            // Logika odświeżania wykresu z obsługą błędów
            if (chart != null)
            {
                try
                {
                    var series = chart.Series[0];
                    series.Points.Clear();

                    var daneWykresu = menedzer.Transakcje
                        .Where(t => t.Typ == TypTransakcji.Wydatek && !string.IsNullOrEmpty(t.KategoriaNazwa))
                        .GroupBy(t => t.KategoriaNazwa)
                        .Select(g => new { Kat = g.Key, Suma = g.Sum(t => t.Kwota) })
                        .ToList();

                    foreach (var d in daneWykresu)
                    {
                        if (d.Suma > 0)
                            series.Points.AddXY(d.Kat, d.Suma);
                    }
                    
                    bool maDane = series.Points.Count > 0;
                    chart.Visible = maDane;
                    lblStatusWykresu.Text = maDane ? "" : "Brak wydatków do wyświetlenia";
                }
                catch
                {
                    chart.Visible = false;
                    lblStatusWykresu.Text = "Błąd rysowania wykresu.";
                }
            }
        }
    }
}