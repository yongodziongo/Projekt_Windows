using System;
using System.Drawing;
using System.Windows.Forms;

namespace AplikacjaBudzetowaGUI
{
    public class LoginForm : Form
    {
        private TextBox txtLogin, txtHaslo;
        private Button btnLogin;

        public LoginForm()
        {
            StylizujOkno();
            InicjujKontrolki();
        }

        private void StylizujOkno()
        {
            this.Text = "Logowanie";
            this.Size = new Size(350, 280);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Theme.Primary; // Korzystamy z klasy Theme z Program.cs (lub przenieś Theme tutaj)
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
        }

        private void InicjujKontrolki()
        {
            Label lblTitle = new Label 
            { 
                Text = "BUDŻET DOMOWY", 
                Top = 30, Left = 0, Width = 350, Height = 40,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = Theme.HeaderFont,
                ForeColor = Color.White
            };

            Label lblInfo = new Label { Text = "(admin / admin)", Top = 60, Left = 0, Width = 350, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.LightGray };

            Panel panelLogin = CreatePanel(90);
            txtLogin = CreateTextBox("Login", panelLogin);
            
            Panel panelPass = CreatePanel(140);
            txtHaslo = CreateTextBox("Hasło", panelPass, true);

            btnLogin = new Button 
            { 
                Text = "ZALOGUJ", 
                Top = 190, Left = 75, Width = 200, Height = 40,
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.Secondary,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblInfo);
            this.Controls.Add(panelLogin);
            this.Controls.Add(panelPass);
            this.Controls.Add(btnLogin);
            this.AcceptButton = btnLogin;
        }

        private Panel CreatePanel(int top)
        {
            return new Panel { Top = top, Left = 50, Width = 250, Height = 40, BackColor = Color.White, Padding = new Padding(5) };
        }

        private TextBox CreateTextBox(string placeholder, Panel parent, bool password = false)
        {
            TextBox txt = new TextBox 
            { 
                Dock = DockStyle.Fill, 
                BorderStyle = BorderStyle.None, 
                Font = Theme.MainFont,
                TextAlign = HorizontalAlignment.Center
            };
            if (password) txt.PasswordChar = '●';
            parent.Controls.Add(txt);
            return txt;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (txtLogin.Text == "admin" && txtHaslo.Text == "admin")
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Nieprawidłowe dane logowania.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}