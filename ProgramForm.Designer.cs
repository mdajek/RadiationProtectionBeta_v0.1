using System;
using System.Drawing;
using System.Windows.Forms;

namespace RadiationProtection
{
    partial class ProgramForm
    {
        private System.Windows.Forms.GroupBox groupBoxPersonalData;
        private System.Windows.Forms.GroupBox groupBoxRadiationData;

        private System.Windows.Forms.Label labelFirstName, labelLastName, labelAge, labelWeight, labelHeight;
        private System.Windows.Forms.TextBox textBoxFirstName, textBoxLastName, textBoxAge, textBoxWeight, textBoxHeight;

        private System.Windows.Forms.Label labelExposure, labelDoseRate, labelTime, labelWeightingFactor, labelAbsorbedDose, labelEquivalentDose, labelRadiationFactor;
        private System.Windows.Forms.TextBox textBoxExposure, textBoxDoseRate, textBoxTime, textBoxWeightingFactor, textBoxAbsorbedDose, textBoxEquivalentDose, textBoxRadiationFactor;
        private System.Windows.Forms.Button buttonCalculateDose;
        private System.Windows.Forms.Button buttonGenerateReport;
        private System.Windows.Forms.CheckBox checkBoxConvertUnits;

        private System.Windows.Forms.PictureBox infoIconTissue;
        private System.Windows.Forms.PictureBox infoIconRadiation;
        private System.Windows.Forms.ToolTip toolTipInfo;

        private void InitializeComponent()
        {
            // === okno główne programu ===
            this.ClientSize = new Size(750, 650);
            this.Text = "Ochrona Radiologiczna - Dane i Obliczenia";

            // === Grupa danych osobowych ===
            groupBoxPersonalData = new GroupBox();
            groupBoxPersonalData.Text = "Dane osobowe";
            groupBoxPersonalData.Location = new Point(20, 20);
            groupBoxPersonalData.Size = new Size(450, 200);

            labelFirstName = new Label() { Text = "Imię:", Location = new Point(20, 30), AutoSize = true };
            textBoxFirstName = new TextBox() { Location = new Point(150, 30), Width = 200 };

            labelLastName = new Label() { Text = "Nazwisko:", Location = new Point(20, 60), AutoSize = true };
            textBoxLastName = new TextBox() { Location = new Point(150, 60), Width = 200 };

            labelAge = new Label() { Text = "Wiek:", Location = new Point(20, 90), AutoSize = true };
            textBoxAge = new TextBox() { Location = new Point(150, 90), Width = 200 };

            labelWeight = new Label() { Text = "Masa (kg):", Location = new Point(20, 120), AutoSize = true };
            textBoxWeight = new TextBox() { Location = new Point(150, 120), Width = 200 };

            labelHeight = new Label() { Text = "Wzrost (cm):", Location = new Point(20, 150), AutoSize = true };
            textBoxHeight = new TextBox() { Location = new Point(150, 150), Width = 200 };

            groupBoxPersonalData.Controls.Add(labelFirstName);
            groupBoxPersonalData.Controls.Add(textBoxFirstName);
            groupBoxPersonalData.Controls.Add(labelLastName);
            groupBoxPersonalData.Controls.Add(textBoxLastName);
            groupBoxPersonalData.Controls.Add(labelAge);
            groupBoxPersonalData.Controls.Add(textBoxAge);
            groupBoxPersonalData.Controls.Add(labelWeight);
            groupBoxPersonalData.Controls.Add(textBoxWeight);
            groupBoxPersonalData.Controls.Add(labelHeight);
            groupBoxPersonalData.Controls.Add(textBoxHeight);

            // === Grupa obliczeń dawki promieniowania ===
            groupBoxRadiationData = new GroupBox();
            groupBoxRadiationData.Text = "Obliczenia dawki promieniowania";
            groupBoxRadiationData.Location = new Point(20, 250);
            groupBoxRadiationData.Size = new Size(650, 300);

            labelExposure = new Label() { Text = "Ekspozycja (C/kg):", Location = new Point(20, 30), AutoSize = true };
            textBoxExposure = new TextBox() { Location = new Point(220, 30), Width = 200 };

            labelDoseRate = new Label() { Text = "Moc dawki (Gy/h):", Location = new Point(20, 60), AutoSize = true };
            textBoxDoseRate = new TextBox() { Location = new Point(220, 60), Width = 200 };

            labelTime = new Label() { Text = "Czas ekspozycji (h):", Location = new Point(20, 90), AutoSize = true };
            textBoxTime = new TextBox() { Location = new Point(220, 90), Width = 200 };

            labelWeightingFactor = new Label() { Text = "Współczynnik wagowy tkanek:", Location = new Point(20, 120), AutoSize = true };
            textBoxWeightingFactor = new TextBox() { Location = new Point(220, 120), Width = 200 };

            // Ikona informacji dla współczynnika tkanek
            infoIconTissue = new PictureBox();
            infoIconTissue.Image = SystemIcons.Information.ToBitmap();
            infoIconTissue.Location = new Point(430, 120);
            infoIconTissue.Size = new Size(20, 20);
            infoIconTissue.SizeMode = PictureBoxSizeMode.StretchImage;
            infoIconTissue.MouseHover += new EventHandler(this.InfoIconTissue_MouseHover);

            labelRadiationFactor = new Label() { Text = "Współczynnik wagowy\npromieniowania:", Location = new Point(20, 150), AutoSize = true };
            textBoxRadiationFactor = new TextBox() { Location = new Point(220, 150), Width = 200 };

            // Ikona informacji dla współczynnika promieniowania
            infoIconRadiation = new PictureBox();
            infoIconRadiation.Image = SystemIcons.Information.ToBitmap();
            infoIconRadiation.Location = new Point(430, 150);
            infoIconRadiation.Size = new Size(20, 20);
            infoIconRadiation.SizeMode = PictureBoxSizeMode.StretchImage;
            infoIconRadiation.MouseHover += new EventHandler(this.InfoIconRadiation_MouseHover);

            // Dodajemy elementy do formularza
            groupBoxRadiationData.Controls.Add(labelExposure);
            groupBoxRadiationData.Controls.Add(textBoxExposure);
            groupBoxRadiationData.Controls.Add(labelDoseRate);
            groupBoxRadiationData.Controls.Add(textBoxDoseRate);
            groupBoxRadiationData.Controls.Add(labelTime);
            groupBoxRadiationData.Controls.Add(textBoxTime);
            groupBoxRadiationData.Controls.Add(labelWeightingFactor);
            groupBoxRadiationData.Controls.Add(textBoxWeightingFactor);
            groupBoxRadiationData.Controls.Add(infoIconTissue);
            groupBoxRadiationData.Controls.Add(labelRadiationFactor);
            groupBoxRadiationData.Controls.Add(textBoxRadiationFactor);
            groupBoxRadiationData.Controls.Add(infoIconRadiation);

            // Inicjalizacja toolTip
            toolTipInfo = new ToolTip();

            // Pole do wyświetlania dawki pochłoniętej
            labelAbsorbedDose = new Label() { Text = "Dawka pochłonięta (Gy):", Location = new Point(20, 180), AutoSize = true };
            textBoxAbsorbedDose = new TextBox() { Location = new Point(220, 180), Width = 200, ReadOnly = true };

            // Pole do wyświetlania równoważnika dawki
            labelEquivalentDose = new Label() { Text = "Równoważnik dawki (Sv):", Location = new Point(20, 210), AutoSize = true };
            textBoxEquivalentDose = new TextBox() { Location = new Point(220, 210), Width = 200, ReadOnly = true };

            // CheckBox do konwersji jednostek
            checkBoxConvertUnits = new CheckBox() { Text = "Pokaż jednostki alternatywne", Location = new Point(20, 240), AutoSize = true };
            checkBoxConvertUnits.CheckedChanged += new EventHandler(this.CheckBoxConvertUnits_CheckedChanged);

            // Dodanie kontrolek do groupBoxRadiationData
            groupBoxRadiationData.Controls.Add(labelAbsorbedDose);
            groupBoxRadiationData.Controls.Add(textBoxAbsorbedDose);
            groupBoxRadiationData.Controls.Add(labelEquivalentDose);
            groupBoxRadiationData.Controls.Add(textBoxEquivalentDose);
            groupBoxRadiationData.Controls.Add(checkBoxConvertUnits);


            // Dodanie grup do formularza
            this.Controls.Add(groupBoxPersonalData);
            this.Controls.Add(groupBoxRadiationData);
        }
    }
}
