using System;
using System.Windows.Forms;

namespace RadiationProtectionBeta_v0._1
{
    public partial class ProgramForm : Form
    {
        public ProgramForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Obs³uga klikniêcia przycisku "Zapisz" dla danych osobowych.
        /// </summary>
        private void ButtonSubmit_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Dane osobowe zapisane!", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Obs³uga klikniêcia przycisku "Oblicz dawkê".
        /// </summary>
        private void ButtonCalculateDose_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBoxExposure.Text, out double exposure) ||
                !double.TryParse(textBoxDoseRate.Text, out double doseRate) ||
                !double.TryParse(textBoxTime.Text, out double time) ||
                !double.TryParse(textBoxWeightingFactor.Text, out double weightingFactor))
            {
                MessageBox.Show("Niepoprawne dane wejœciowe!", "B³¹d", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Obliczanie dawki
            RadiationParameters radiationParams = new RadiationParameters(exposure, doseRate, time, weightingFactor);
            radiationParams.CalculateAbsorbedDose();
            double equivalentDose = radiationParams.CalculateEquivalentDose();

            // Wyœwietlenie wartoœci podstawowych
            textBoxAbsorbedDose.Text = radiationParams.AbsorbedDose.ToString("F4") + " Gy";
            textBoxEquivalentDose.Text = equivalentDose.ToString("F4") + " Sv";

            // Jeœli konwersja jest w³¹czona, pokazujemy dodatkowe jednostki
            if (checkBoxConvertUnits.Checked)
            {
                double absorbedDoseRad = UnitConverter.GrayToRad(radiationParams.AbsorbedDose);
                double equivalentDoseRem = UnitConverter.SievertToRem(equivalentDose);
                double exposureR = UnitConverter.CkgToR(exposure);

                textBoxAbsorbedDose.Text += $" ({absorbedDoseRad:F2} rad)";
                textBoxEquivalentDose.Text += $" ({equivalentDoseRem:F2} rem)";
            }
        }

        /// <summary>
        /// Obs³uga klikniêcia przycisku "Generuj raport".
        /// </summary>
        private void ButtonGenerateReport_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBoxExposure.Text, out double exposure) ||
                !double.TryParse(textBoxDoseRate.Text, out double doseRate) ||
                !double.TryParse(textBoxTime.Text, out double time) ||
                !double.TryParse(textBoxWeightingFactor.Text, out double weightingFactor))
            {
                MessageBox.Show("Niepoprawne dane wejœciowe!", "B³¹d", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Pobranie danych osoby
            Person person = new Person(
                textBoxFirstName.Text,
                textBoxLastName.Text,
                int.TryParse(textBoxAge.Text, out int age) ? age : 0,
                double.TryParse(textBoxWeight.Text, out double weight) ? weight : 0,
                double.TryParse(textBoxHeight.Text, out double height) ? height : 0,
                textBoxJob.Text
            );

            // Tworzenie obiektu RadiationParameters i obliczanie dawki
            RadiationParameters radiationParams = new RadiationParameters(exposure, doseRate, time, weightingFactor);
            radiationParams.CalculateAbsorbedDose();
            double equivalentDose = radiationParams.CalculateEquivalentDose();

            // Generowanie raportu
            ReportGenerator reportGenerator = new ReportGenerator();
            reportGenerator.SaveReport(person, radiationParams);

            MessageBox.Show("Raport zosta³ zapisany!", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Obs³uga zmiany stanu checkboxa konwersji jednostek.
        /// </summary>
        private void CheckBoxConvertUnits_CheckedChanged(object sender, EventArgs e)
        {
            ButtonCalculateDose_Click(sender, e); // Automatyczne przeliczenie po zmianie
        }
    }
}
