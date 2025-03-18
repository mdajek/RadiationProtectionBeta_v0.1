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
                !double.TryParse(textBoxWeightingFactor.Text, out double weightingFactor))
            {
                MessageBox.Show("Niepoprawne dane wejœciowe!", "B³¹d", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            RadiationParameters radiationParams = new RadiationParameters(exposure, doseRate, time, weightingFactor);
            radiationParams.CalculateAbsorbedDose();
            double equivalentDose = radiationParams.CalculateEquivalentDose();

            textBoxAbsorbedDose.Text = radiationParams.AbsorbedDose.ToString("F4") + " Gy";
            textBoxEquivalentDose.Text = equivalentDose.ToString("F4") + " Sv";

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

        private void CheckBoxConvertUnits_CheckedChanged(object sender, EventArgs e)
        {
            ButtonCalculateDose_Click(sender, e);
        }
        private void InfoIconRadiation_MouseHover(object sender, EventArgs e)
        {
            toolTipInfo.SetToolTip(infoIconRadiation, WeightingFactors.GetRadiationFactorsInfo());
        }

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

            Person person = new Person(
                textBoxFirstName.Text,
                textBoxLastName.Text,
                int.TryParse(textBoxAge.Text, out int age) ? age : 0,
                double.TryParse(textBoxWeight.Text, out double weight) ? weight : 0,
                double.TryParse(textBoxHeight.Text, out double height) ? height : 0
            );

            RadiationParameters radiationParams = new RadiationParameters(exposure, doseRate, time, weightingFactor);
            radiationParams.CalculateAbsorbedDose();

            ReportGenerator reportGenerator = new ReportGenerator();
            reportGenerator.SaveReport(person, radiationParams);

            MessageBox.Show("Raport zosta³ zapisany!", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
