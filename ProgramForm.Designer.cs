using System;
using System.Drawing;
using System.Windows.Forms;

namespace RadiationProtection
{
    partial class ProgramForm
    {
        private System.Windows.Forms.GroupBox groupBoxPersonalData, groupBoxRadiationData, groupBoxCalculationPanel;

        private System.Windows.Forms.Label labelFirstName, labelLastName, labelAge, labelWeight, labelHeight, labelGender;
        private System.Windows.Forms.TextBox textBoxFirstName, textBoxLastName, textBoxAge, textBoxWeight, textBoxHeight;
        private System.Windows.Forms.ComboBox comboBoxGender;

        private System.Windows.Forms.Label labelDoseRate, labelExposure, labelTime, labelRadiationFactor, labelTissueFactor;
        private System.Windows.Forms.TextBox textBoxDoseRate, textBoxExposure, textBoxTime, textBoxRadiationFactor, textBoxTissueFactor;
        private System.Windows.Forms.PictureBox infoIconRadiation, infoIconTissue;
        private System.Windows.Forms.ToolTip toolTipInfo;

        private System.Windows.Forms.Button buttonCalculate, buttonGenerateReport;
        private System.Windows.Forms.Label labelAbsorbedDose, labelEquivalentDose;
        private System.Windows.Forms.TextBox textBoxAbsorbedDose, textBoxEquivalentDose;
        private System.Windows.Forms.CheckBox checkBoxConvertUnits;

        private void InitializeComponent()
        {
            this.ClientSize = new Size(800, 600);
            this.Text = "Ochrona Radiologiczna - Obliczenia Dawki";

            toolTipInfo = new ToolTip();

            // === Inicjalizacja ToolTip ===
            toolTipInfo = new ToolTip();
            toolTipInfo.AutoPopDelay = 20000;
            toolTipInfo.InitialDelay = 250;
            toolTipInfo.ReshowDelay = 250;
            toolTipInfo.ShowAlways = true;

            // === Grupa "Dane osoby" ===
            groupBoxPersonalData = new GroupBox() { Text = "Dane osoby", Location = new Point(20, 20), Size = new Size(300, 220) };

            labelFirstName = new Label() { Text = "Imię:", Location = new Point(20, 30), AutoSize = true };
            textBoxFirstName = new TextBox() { Location = new Point(150, 30), Width = 120 };

            labelLastName = new Label() { Text = "Nazwisko:", Location = new Point(20, 60), AutoSize = true };
            textBoxLastName = new TextBox() { Location = new Point(150, 60), Width = 120 };

            labelAge = new Label() { Text = "Wiek:", Location = new Point(20, 90), AutoSize = true };
            textBoxAge = new TextBox() { Location = new Point(150, 90), Width = 120 };

            labelHeight = new Label() { Text = "Wzrost (cm):", Location = new Point(20, 120), AutoSize = true };
            textBoxHeight = new TextBox() { Location = new Point(150, 120), Width = 120 };

            labelWeight = new Label() { Text = "Waga (kg):", Location = new Point(20, 150), AutoSize = true };
            textBoxWeight = new TextBox() { Location = new Point(150, 150), Width = 120 };

            labelGender = new Label() { Text = "Płeć:", Location = new Point(20, 180), AutoSize = true };
            comboBoxGender = new ComboBox() { Location = new Point(150, 180), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            comboBoxGender.Items.AddRange(new string[] { "Mężczyzna", "Kobieta" });

            groupBoxPersonalData.Controls.AddRange(new Control[] {
                labelFirstName, textBoxFirstName, labelLastName, textBoxLastName, labelAge, textBoxAge,
                labelHeight, textBoxHeight, labelWeight, textBoxWeight, labelGender, comboBoxGender
            });

            // === Grupa "Dane dotyczące promieniowania" ===
            groupBoxRadiationData = new GroupBox();
            groupBoxRadiationData.Text = "Dane dotyczące promieniowania";
            groupBoxRadiationData.Location = new Point(20, 260);
            groupBoxRadiationData.Size = new Size(350, 250);

            labelDoseRate = new Label()
            {
                Text = "Moc dawki (Gy/h):",
                Location = new Point(20, 30),
                AutoSize = true
            };
            textBoxDoseRate = new TextBox()
            {
                Location = new Point(230, 30),
                Width = 80
            };

            labelExposure = new Label()
            {
                Text = "Dawka ekspozycyjna (C/kg):",
                Location = new Point(20, 65),
                AutoSize = true
            };
            textBoxExposure = new TextBox()
            {
                Location = new Point(230, 65),
                Width = 80
            };

            labelTime = new Label()
            {
                Text = "Czas ekspozycji (h):",
                Location = new Point(20, 100),
                AutoSize = true
            };
            textBoxTime = new TextBox()
            {
                Location = new Point(230, 100),
                Width = 80
            };

            labelRadiationFactor = new Label()
            {
                Text = "Współczynnik wagowy\npromieniowania:",
                Location = new Point(20, 135),
                Width = 200,
                Height = 35,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = false
            };
            textBoxRadiationFactor = new TextBox()
            {
                Location = new Point(230, 135),
                Width = 80
            };

            infoIconRadiation = new PictureBox()
            {
                Image = SystemIcons.Information.ToBitmap(),
                Location = new Point(320, 135),
                Size = new Size(20, 20),
                SizeMode = PictureBoxSizeMode.StretchImage
            };
            infoIconRadiation.MouseHover += new EventHandler(this.InfoIconRadiation_MouseHover);

            labelTissueFactor = new Label()
            {
                Text = "Współczynnik wagowy\ntkanek:",
                Location = new Point(20, 170),
                Width = 200,
                Height = 35,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = false
            };
            textBoxTissueFactor = new TextBox()
            {
                Location = new Point(230, 170),
                Width = 80
            };

            infoIconTissue = new PictureBox()
            {
                Image = SystemIcons.Information.ToBitmap(),
                Location = new Point(320, 170),
                Size = new Size(20, 20),
                SizeMode = PictureBoxSizeMode.StretchImage
            };
            infoIconTissue.MouseHover += new EventHandler(this.InfoIconTissue_MouseHover);

            groupBoxRadiationData.Controls.AddRange(new Control[]
            {
                labelDoseRate, textBoxDoseRate, labelExposure, textBoxExposure,
                labelTime, textBoxTime, labelRadiationFactor, textBoxRadiationFactor, infoIconRadiation,
                labelTissueFactor, textBoxTissueFactor, infoIconTissue
            });

            // === Panel obliczeń ===
            groupBoxCalculationPanel = new GroupBox();
            groupBoxCalculationPanel.Text = "Panel obliczeń";
            groupBoxCalculationPanel.Location = new Point(350, 20);
            groupBoxCalculationPanel.Size = new Size(400, 300);

            buttonCalculate = new Button()
            {
                Text = "Oblicz wartości",
                Location = new Point(20, 30),
                Width = 150,
                Height = 30
            };
            buttonCalculate.Click += new EventHandler(this.ButtonCalculateDose_Click);

            labelAbsorbedDose = new Label()
            {
                Text = "Dawka pochłonięta (Gy):",
                Location = new Point(20, 70),
                Width = 200,
                Height = 30,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = false
            };
            textBoxAbsorbedDose = new TextBox()
            {
                Location = new Point(230, 70),
                Width = 120,
                ReadOnly = true
            };

            labelEquivalentDose = new Label()
            {
                Text = "Równoważnik dawki (Sv):",
                Location = new Point(20, 110),
                Width = 200,
                Height = 30,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = false
            };
            textBoxEquivalentDose = new TextBox()
            {
                Location = new Point(230, 110),
                Width = 120,
                ReadOnly = true
            };

            checkBoxConvertUnits = new CheckBox()
            {
                Text = "Pokaż jednostki alternatywne",
                Location = new Point(20, 150),
                Width = 250,
                Height = 30,
                AutoSize = false
            };
            checkBoxConvertUnits.CheckedChanged += new EventHandler(this.CheckBoxConvertUnits_CheckedChanged);

            buttonGenerateReport = new Button()
            {
                Text = "Generuj i zapisz raport",
                Location = new Point(20, 190),
                Width = 150,
                Height = 30
            };
            buttonGenerateReport.Click += new EventHandler(this.ButtonGenerateReport_Click);

            groupBoxCalculationPanel.Controls.AddRange(new Control[]
            {
                buttonCalculate, labelAbsorbedDose, textBoxAbsorbedDose,
                labelEquivalentDose, textBoxEquivalentDose, checkBoxConvertUnits,
                buttonGenerateReport
            });

            this.Controls.Add(groupBoxPersonalData);
            this.Controls.Add(groupBoxRadiationData);
            this.Controls.Add(groupBoxCalculationPanel);
        }
    }
}