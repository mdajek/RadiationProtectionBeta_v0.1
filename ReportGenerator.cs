using System;
using System.IO;

namespace RadiationProtectionBeta_v0._1
{
    /// <summary>
    /// Klasa odpowiedzialna za generowanie raportu w pliku tekstowym.
    /// </summary>
    public class ReportGenerator
    {
        private string filePath;

        public ReportGenerator(string fileName = "RadiationReport.txt")
        {
            filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
        }

        /// <summary>
        /// Zapisuje raport do pliku tekstowego.
        /// </summary>
        /// <param name="person">Obiekt klasy Person zawierający dane osobowe.</param>
        /// <param name="radiationParams">Obiekt klasy RadiationParameters zawierający obliczenia dawki.</param>
        public void SaveReport(Person person, RadiationParameters radiationParams)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(filePath, true))
                {
                    writer.WriteLine("==== RAPORT DAWKI PROMIENIOWANIA ====");
                    writer.WriteLine($"Data raportu: {DateTime.Now}");
                    writer.WriteLine("\nDane osoby:");
                    writer.WriteLine(person.ToString());
                    writer.WriteLine("\nParametry promieniowania:");
                    writer.WriteLine(radiationParams.ToString());
                    writer.WriteLine("\n======================================\n");
                }
                Console.WriteLine($"Raport zapisany pomyślnie w {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Błąd podczas zapisu raportu: {ex.Message}");
            }
        }
    }
}
