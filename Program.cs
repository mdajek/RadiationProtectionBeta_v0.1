using System;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace RadiationProtectionBeta_v0._1
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new ProgramForm()); // Uruchamia formularz g³ówny
        }
    }
}
