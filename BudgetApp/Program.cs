using System;
using System.Drawing;
using System.Windows.Forms;

namespace AplikacjaBudzetowaGUI
{
    // --- DEFINICJA MOTYWU GRAFICZNEGO ---
    public static class Theme
    {
        public static Color Primary = Color.FromArgb(52, 73, 94);      
        public static Color Secondary = Color.FromArgb(26, 188, 156);  
        public static Color Accent = Color.FromArgb(231, 76, 60);      
        public static Color Background = Color.FromArgb(236, 240, 241); 
        public static Color Surface = Color.White;                     
        public static Font MainFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        public static Font HeaderFont = new Font("Segoe UI", 14F, FontStyle.Bold);
    }

    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Globalna obsługa nieoczekiwanych błędów
            Application.ThreadException += (s, e) => 
                ShowError("Wystąpił nieoczekiwany błąd aplikacji", e.Exception);

            // Uruchomienie okna logowania
            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Dopiero po udanym logowaniu uruchamiamy główne okno
                        Application.Run(new MainForm());
                    }
                    catch (Exception ex)
                    {
                         ShowError("Krytyczny błąd uruchamiania Głównego Okna", ex);
                    }
                }
            }
        }

        // Metoda pomocnicza do wyświetlania szczegółów błędu
        private static void ShowError(string title, Exception ex)
        {
            string message = $"{title}.\n\n" +
                             $"Treść błędu: {ex.Message}\n" +
                             $"Typ błędu: {ex.GetType().Name}\n\n";

            if (ex.InnerException != null)
            {
                message += $"Przyczyna wewnętrzna (Inner Exception): {ex.InnerException.Message}\n";
            }
            
            // Sugestia dla typowego błędu z wykresem
            if (ex.Message.Contains("System.Windows.Forms.DataVisualization") || 
                (ex.InnerException?.Message.Contains("System.Windows.Forms.DataVisualization") ?? false))
            {
                message += "\nSUGESTIA: Brakuje biblioteki wykresów. Upewnij się, że plik 'System.Windows.Forms.DataVisualization.dll' znajduje się w folderze bin/Debug/net9.0-windows.";
            }

            MessageBox.Show(message, "Diagnostyka Błędu", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}