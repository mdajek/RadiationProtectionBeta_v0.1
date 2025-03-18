using System;
using System.Drawing;
using System.Windows.Forms;

namespace RadiationProtectionBeta_v0._1
{
    partial class ProgramForm
    {
        private System.Windows.Forms.GroupBox groupBoxPersonalData;
        private System.Windows.Forms.GroupBox groupBoxRadiationData;

        private System.Windows.Forms.Label labelFirstName, labelLastName, labelAge, labelWeight, labelHeight, labelJob;
        private System.Windows.Forms.TextBox textBoxFirstName, textBoxLastName, textBoxAge, textBoxWeight, textBoxHeight, textBoxJob;
        private System.Windows.Forms.Button buttonSubmit;

        private System.Windows.Forms.Label labelExposure, labelDoseRate, labelTime, labelWeightingFactor, labelAbsorbedDose, labelEquivalentDose;
        private System.Windows.Forms.TextBox textBoxExposure, textBoxDoseRate, textBoxTime, textBoxWeightingFactor, textBoxAbsorbedDose, textBoxEquivalentDose;
        private System.Windows.Forms.Button buttonCalculateDose;
        private System.Windows.Forms.Button buttonGenerateReport;
        private System.Windows.Forms.CheckBox checkBoxConvertUnits;

        private void InitializeComponent()
        {
            // === Powiększamy okno ===
            this.ClientSize = new Size(750, 600);
            this.Text = "Ochrona Radiologiczna - Dane i Obliczenia";

            // === Grupa danych osobowych ===
            groupBoxPersonalData = new GroupBox();
            groupBoxPersonalData.Text = "Dane osobowe";
            groupBoxPersonalData.Location = new Point(20, 20);
            groupBoxPersonalData.Size = new Size(450, 250);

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

            labelJob = new Label() { Text = "Zawód:", Location = new Point(20, 180), AutoSize = true };
            textBoxJob = new TextBox() { Location = new Point(150, 180), Width = 200 };

            buttonSubmit = new Button() { Text = "Zapisz", Location = new Point(150, 220), Width = 150 };
            buttonSubmit.Click += new EventHandler(this.ButtonSubmit_Click);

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
            groupBoxPersonalData.Controls.Add(labelJob);
            groupBoxPersonalData.Controls.Add(textBoxJob);
            groupBoxPersonalData.Controls.Add(buttonSubmit);

            // === Grupa obliczeń dawki promieniowania ===
            groupBoxRadiationData = new GroupBox();
            groupBoxRadiationData.Text = "Obliczenia dawki promieniowania";
            groupBoxRadiationData.Location = new Point(20, 280);
            groupBoxRadiationData.Size = new Size(650, 250);

            labelExposure = new Label() { Text = "Ekspozycja (C/kg):", Location = new Point(20, 30), AutoSize = true };
            textBoxExposure = new TextBox() { Location = new Point(220, 30), Width = 200 };

            labelDoseRate = new Label() { Text = "Moc dawki (Gy/h):", Location = new Point(20, 60), AutoSize = true };
            textBoxDoseRate = new TextBox() { Location = new Point(220, 60), Width = 200 };

            labelTime = new Label() { Text = "Czas ekspozycji (h):", Location = new Point(20, 90), AutoSize = true };
            textBoxTime = new TextBox() { Location = new Point(220, 90), Width = 200 };

            labelWeightingFactor = new Label() { Text = "Współczynnik wagowy:", Location = new Point(20, 120), AutoSize = true };
            textBoxWeightingFactor = new TextBox() { Location = new Point(220, 120), Width = 200 };

            buttonCalculateDose = new Button() { Text = "Oblicz dawkę", Location = new Point(150, 160), Width = 150 };
            buttonCalculateDose.Click += new EventHandler(this.ButtonCalculateDose_Click);

            labelAbsorbedDose = new Label() { Text = "Dawka pochłonięta (Gy):", Location = new Point(20, 190), AutoSize = true };
            textBoxAbsorbedDose = new TextBox() { Location = new Point(220, 190), Width = 200, ReadOnly = true };

            labelEquivalentDose = new Label() { Text = "Równoważnik dawki (Sv):", Location = new Point(20, 220), AutoSize = true };
            textBoxEquivalentDose = new TextBox() { Location = new Point(220, 220), Width = 200, ReadOnly = true };

            // === CheckBox do konwersji jednostek ===
            checkBoxConvertUnits = new CheckBox();
            checkBoxConvertUnits.Location = new System.Drawing.Point(450, 190);
            checkBoxConvertUnits.Name = "checkBoxConvertUnits";
            checkBoxConvertUnits.Size = new System.Drawing.Size(200, 40); // Wyższy, by pomieścić dwie linie
            checkBoxConvertUnits.Text = "Pokaż wyniki w jednostkach\nalternatywnych"; // Podział na dwie linie
            checkBoxConvertUnits.AutoSize = false;
            checkBoxConvertUnits.CheckedChanged += new System.EventHandler(this.CheckBoxConvertUnits_CheckedChanged);


            groupBoxRadiationData.Controls.Add(labelExposure);
            groupBoxRadiationData.Controls.Add(textBoxExposure);
            groupBoxRadiationData.Controls.Add(labelDoseRate);
            groupBoxRadiationData.Controls.Add(textBoxDoseRate);
            groupBoxRadiationData.Controls.Add(labelTime);
            groupBoxRadiationData.Controls.Add(textBoxTime);
            groupBoxRadiationData.Controls.Add(labelWeightingFactor);
            groupBoxRadiationData.Controls.Add(textBoxWeightingFactor);
            groupBoxRadiationData.Controls.Add(buttonCalculateDose);
            groupBoxRadiationData.Controls.Add(labelAbsorbedDose);
            groupBoxRadiationData.Controls.Add(textBoxAbsorbedDose);
            groupBoxRadiationData.Controls.Add(labelEquivalentDose);
            groupBoxRadiationData.Controls.Add(textBoxEquivalentDose);
            groupBoxRadiationData.Controls.Add(checkBoxConvertUnits);

            // === Przycisk Generuj Raport ===
            buttonGenerateReport = new Button();
            buttonGenerateReport.Text = "Generuj raport";
            buttonGenerateReport.Location = new Point(20, 540);
            buttonGenerateReport.Size = new Size(150, 30);
            buttonGenerateReport.Click += new EventHandler(ButtonGenerateReport_Click);
            Controls.Add(buttonGenerateReport);

            // Dodanie grup do formularza
            this.Controls.Add(groupBoxPersonalData);
            this.Controls.Add(groupBoxRadiationData);
        }
    }
}
