using System;
using System.IO;

namespace RadiationProtection
{
    public class ReportGenerator
    {
        private string filePath;

        public ReportGenerator(string fileName = "RadiationReport.txt")
        {
            filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
        }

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
