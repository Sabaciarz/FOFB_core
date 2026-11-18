namespace FOFB_core
{
    partial class uc_anomalies
    {
        /// <summary> 
        /// Wymagana zmienna projektanta.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Wyczyść wszystkie używane zasoby.
        /// </summary>
        /// <param name="disposing">prawda, jeżeli zarządzane zasoby powinny zostać zlikwidowane; Fałsz w przeciwnym wypadku.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kod wygenerowany przez Projektanta składników

        /// <summary> 
        /// Metoda wymagana do obsługi projektanta — nie należy modyfikować 
        /// jej zawartości w edytorze kodu.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            within = new TextBox();
            value = new TextBox();
            radioPacketLoss = new RadioButton();
            radioDelay = new RadioButton();
            labelWithin = new Label();
            labelValue = new Label();
            labelType = new Label();
            buttonDelete = new Button();
            DGVAnomalies = new DataGridView();
            panel2 = new Panel();
            buttonSave = new Button();
            buttonAdd = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DGVAnomalies).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(within);
            panel1.Controls.Add(value);
            panel1.Controls.Add(radioPacketLoss);
            panel1.Controls.Add(radioDelay);
            panel1.Controls.Add(labelWithin);
            panel1.Controls.Add(labelValue);
            panel1.Controls.Add(labelType);
            panel1.Controls.Add(buttonDelete);
            panel1.Controls.Add(DGVAnomalies);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(900, 536);
            panel1.TabIndex = 0;
            // 
            // within
            // 
            within.Font = new Font("Segoe UI", 14F);
            within.Location = new Point(458, 68);
            within.Name = "within";
            within.Size = new Size(115, 32);
            within.TabIndex = 23;
            // 
            // value
            // 
            value.Font = new Font("Segoe UI", 14F);
            value.Location = new Point(216, 68);
            value.Name = "value";
            value.Size = new Size(115, 32);
            value.TabIndex = 21;
            // 
            // radioPacketLoss
            // 
            radioPacketLoss.AutoSize = true;
            radioPacketLoss.Font = new Font("Segoe UI", 14F);
            radioPacketLoss.Location = new Point(54, 89);
            radioPacketLoss.Name = "radioPacketLoss";
            radioPacketLoss.Size = new Size(127, 29);
            radioPacketLoss.TabIndex = 20;
            radioPacketLoss.TabStop = true;
            radioPacketLoss.Text = "Connection";
            radioPacketLoss.UseVisualStyleBackColor = true;
            // 
            // radioDelay
            // 
            radioDelay.AutoSize = true;
            radioDelay.Font = new Font("Segoe UI", 14F);
            radioDelay.Location = new Point(54, 54);
            radioDelay.Name = "radioDelay";
            radioDelay.Size = new Size(77, 29);
            radioDelay.TabIndex = 19;
            radioDelay.TabStop = true;
            radioDelay.Text = "Delay";
            radioDelay.UseVisualStyleBackColor = true;
            // 
            // labelWithin
            // 
            labelWithin.AutoSize = true;
            labelWithin.Font = new Font("Segoe UI", 12F);
            labelWithin.Location = new Point(458, 27);
            labelWithin.Name = "labelWithin";
            labelWithin.Size = new Size(199, 21);
            labelWithin.TabIndex = 18;
            labelWithin.Text = "Within [number of packets]";
            // 
            // labelValue
            // 
            labelValue.AutoSize = true;
            labelValue.Font = new Font("Segoe UI", 12F);
            labelValue.Location = new Point(216, 27);
            labelValue.Name = "labelValue";
            labelValue.Size = new Size(48, 21);
            labelValue.TabIndex = 16;
            labelValue.Text = "Value";
            // 
            // labelType
            // 
            labelType.AutoSize = true;
            labelType.Font = new Font("Segoe UI", 12F);
            labelType.Location = new Point(54, 27);
            labelType.Name = "labelType";
            labelType.Size = new Size(45, 21);
            labelType.TabIndex = 15;
            labelType.Text = "Type:";
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(779, 89);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(75, 23);
            buttonDelete.TabIndex = 14;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += ButtonDelete_Click;
            // 
            // DGVAnomalies
            // 
            DGVAnomalies.AllowUserToAddRows = false;
            DGVAnomalies.AllowUserToDeleteRows = false;
            DGVAnomalies.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGVAnomalies.Location = new Point(54, 134);
            DGVAnomalies.Name = "DGVAnomalies";
            DGVAnomalies.Size = new Size(800, 350);
            DGVAnomalies.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Location = new Point(0, 901);
            panel2.Name = "panel2";
            panel2.Size = new Size(900, 100);
            panel2.TabIndex = 1;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(780, 570);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(75, 23);
            buttonSave.TabIndex = 13;
            buttonSave.Text = "Save";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += ButtonSave_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(658, 570);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(107, 23);
            buttonAdd.TabIndex = 15;
            buttonAdd.Text = "Add anomaly";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += ButtonAdd_Click;
            // 
            // uc_anomalies
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            Controls.Add(buttonAdd);
            Controls.Add(buttonSave);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "uc_anomalies";
            Size = new Size(900, 625);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DGVAnomalies).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private DataGridView DGVAnomalies;
        private Button buttonSave;
        private Button buttonAdd;
        private Label labelValue;
        private Label labelType;
        private Button buttonDelete;
        private TextBox value;
        private RadioButton radioPacketLoss;
        private RadioButton radioDelay;
        private Label labelWithin;
        private TextBox within;
    }
}
