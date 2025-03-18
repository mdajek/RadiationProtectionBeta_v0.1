using System;

namespace RadiationProtectionBeta_v0._1
{
    /// Klasa przechowująca parametry promieniowania i obliczająca dawkę pochłoniętą.
    public class RadiationParameters
    {
        public double Exposure { get; set; } // Ekspozycja (C/kg)
        public double AbsorbedDose { get; private set; } // Dawka pochłonięta (Gy)
        public double DoseRate { get; set; } // Moc dawki (Gy/h)
        public double Time { get; set; } // Czas ekspozycji (h)
        public double RadiationWeightingFactor { get; set; } // Współczynnik wagowy promieniowania

        /// Konstruktor inicjalizujący parametry promieniowania.
        public RadiationParameters(double exposure, double doseRate, double time, double radiationWeightingFactor)
        {
            Exposure = exposure;
            DoseRate = doseRate;
            Time = time;
            RadiationWeightingFactor = radiationWeightingFactor;
        }

        /// Metoda obliczająca dawkę pochłoniętą na podstawie mocy dawki i czasu.
        public void CalculateAbsorbedDose()
        {
            AbsorbedDose = DoseRate * Time;
        }

        /// Metoda obliczająca równoważnik dawki (Sv).
        ///Zwraca równoważnik dawki w siwertach.
        public double CalculateEquivalentDose()
        {
            return AbsorbedDose * RadiationWeightingFactor;
        }

        public override string ToString()
        {
            return $"Ekspozycja: {Exposure} C/kg, Moc dawki: {DoseRate} Gy/h, Czas: {Time} h, Dawka pochłonięta: {AbsorbedDose} Gy, Współczynnik wagowy: {RadiationWeightingFactor}";
        }
    }
}
