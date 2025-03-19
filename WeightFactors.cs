using System;
using System.Collections.Generic;

namespace RadiationProtection
{
    // Klasa przechowująca współczynniki wagowe dla tkanek i promieniowania.
    public static class WeightingFactors
    {
        // Współczynniki wagowe dla różnych tkanek.
        public static readonly Dictionary<string, double> TissueFactors = new Dictionary<string, double>
        {
            { "Gonady", 0.2 },
            { "Gruczoły piersiowe", 0.05 },
            { "Tarczyca", 0.05 },
            { "Pęcherz moczowy", 0.05 },
            { "Wątroba", 0.05 },
            { "Przełyk", 0.05 },
            { "Czerwony szpik kostny", 0.12 },
            { "Płuca", 0.12 },
            { "Żołądek", 0.12 },
            { "Jelito grube", 0.12 },
            { "Skóra", 0.01 },
            { "Powierzchnia kości", 0.01 },
            { "Mózg", 0.01 },
            { "Gruczoły ślinowe", 0.01 },
            { "Pozostałe", 0.05 }
        };

        // Współczynniki wagowe dla różnych rodzajów promieniowania.
        public static readonly Dictionary<string, double> RadiationFactors = new Dictionary<string, double>
        {
            { "X, gamma, beta", 1 },
            { "Neutrony 5", 5 },
            { "Neutrony 10", 10 },
            { "Neutrony 20", 20 },
            { "Protony", 5 },
            { "Alfa, fragmenty rozszczepień, ciężkie nukleony", 20 }
        };

        // Generuje tekstowy opis współczynników wagowych tkanek.
        public static string GetTissueFactorsInfo()
        {
            string info = "Współczynniki wagowe dla różnych tkanek:\n";
            foreach (var factor in TissueFactors)
            {
                info += $"{factor.Key}: {factor.Value}\n";
            }
            return info;
        }

        // Generuje tekstowy opis współczynników wagowych promieniowania.
        public static string GetRadiationFactorsInfo()
        {
            string info = "Współczynniki wagowe dla różnych rodzajów promieniowania:\n";
            foreach (var factor in RadiationFactors)
            {
                info += $"{factor.Key}: {factor.Value}\n";
            }
            return info;
        }
    }
}
