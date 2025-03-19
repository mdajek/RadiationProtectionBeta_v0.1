using System;
using System.Windows.Forms;

namespace RadiationProtection
{
    public partial class ProgramForm : Form
    {
        public ProgramForm()
        {
            InitializeComponent();
        }

        private void ButtonCalculateDose_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBoxExposure.Text, out double exposure) ||
                !double.TryParse(textBoxDoseRate.Text, out double doseRate) ||
                !double.TryParse(textBoxTime.Text, out double time) ||
                !double.TryParse(textBoxRadiationFactor.Text, out double radiationFactor) ||
                !double.TryParse(textBoxTissueFactor.Text, out double tissueFactor))
            {
                MessageBox.Show("Niepoprawne dane wejœciowe!", "B³¹d", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            RadiationParameters radiationParams = new RadiationParameters(exposure, doseRate, time, radiationFactor);
            radiationParams.CalculateAbsorbedDose();
            double equivalentDose = radiationParams.CalculateEquivalentDose() * tissueFactor;

            textBoxAbsorbedDose.Text = $"{radiationParams.AbsorbedDose:F4} Gy";
            textBoxEquivalentDose.Text = $"{equivalentDose:F4} Sv";

            if (checkBoxConvertUnits.Checked)
            {
                double absorbedDoseRad = UnitConverter.GrayToRad(radiationParams.AbsorbedDose);
                double equivalentDoseRem = UnitConverter.SievertToRem(equivalentDose);

                textBoxAbsorbedDose.Text += $" ({absorbedDoseRad:F2} rad)";
                textBoxEquivalentDose.Text += $" ({equivalentDoseRem:F2} rem)";
            }
        }

        private void InfoIconTissue_MouseHover(object sender, EventArgs e)
        {
            toolTipInfo.SetToolTip(infoIconTissue, WeightingFactors.GetTissueFactorsInfo());
        }

        private void InfoIconRadiation_MouseHover(object sender, EventArgs e)
        {
            toolTipInfo.SetToolTip(infoIconRadiation, WeightingFactors.GetRadiationFactorsInfo());
        }

        private void CheckBoxConvertUnits_CheckedChanged(object sender, EventArgs e)
        {
            ButtonCalculateDose_Click(sender, e);
        }

        private void ButtonGenerateReport_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBoxExposure.Text, out double exposure) ||
                !double.TryParse(textBoxDoseRate.Text, out double doseRate) ||
                !double.TryParse(textBoxTime.Text, out double time) ||
                !double.TryParse(textBoxRadiationFactor.Text, out double radiationFactor) ||
                !double.TryParse(textBoxTissueFactor.Text, out double tissueFactor))
            {
                MessageBox.Show("Niepoprawne dane wejœciowe!", "B³¹d", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Person person = new Person(
                textBoxFirstName.Text,
                textBoxLastName.Text,
                int.TryParse(textBoxAge.Text, out int age) ? age : 0,
                double.TryParse(textBoxWeight.Text, out double weight) ? weight : 0,
                double.TryParse(textBoxHeight.Text, out double height) ? height : 0
            );

            RadiationParameters radiationParams = new RadiationParameters(exposure, doseRate, time, radiationFactor);
            radiationParams.CalculateAbsorbedDose();
            double equivalentDose = radiationParams.CalculateEquivalentDose() * tissueFactor;

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Pliki tekstowe (*.txt)|*.txt",
                Title = "Zapisz raport",
                FileName = "RaportRadiologiczny.txt"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                ReportGenerator reportGenerator = new ReportGenerator(saveFileDialog.FileName);
                reportGenerator.SaveReport(person, radiationParams);
                MessageBox.Show("Raport zosta³ zapisany!", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
