namespace FOFB_core
{
    partial class uc_logs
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
            logs = new RichTextBox();
            buttonRefresh = new Button();
            buttonClear = new Button();
            monitoringLogs = new CheckBox();
            SuspendLayout();
            // 
            // logs
            // 
            logs.BackColor = SystemColors.ControlDark;
            logs.BorderStyle = BorderStyle.None;
            logs.Font = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point, 238);
            logs.Location = new Point(20, 20);
            logs.Margin = new Padding(20);
            logs.Name = "logs";
            logs.ReadOnly = true;
            logs.Size = new Size(860, 527);
            logs.TabIndex = 0;
            logs.Text = "";
            // 
            // buttonRefresh
            // 
            buttonRefresh.Location = new Point(780, 570);
            buttonRefresh.Name = "buttonRefresh";
            buttonRefresh.Size = new Size(75, 23);
            buttonRefresh.TabIndex = 1;
            buttonRefresh.Text = "Refresh";
            buttonRefresh.UseVisualStyleBackColor = true;
            buttonRefresh.Click += ButtonRefresh_Click;
            // 
            // buttonClear
            // 
            buttonClear.Location = new Point(685, 570);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(75, 23);
            buttonClear.TabIndex = 2;
            buttonClear.Text = "Clear";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += ButtonClear_Click;
            // 
            // monitoringLogs
            // 
            monitoringLogs.AutoSize = true;
            monitoringLogs.Location = new Point(65, 570);
            monitoringLogs.Name = "monitoringLogs";
            monitoringLogs.Size = new Size(118, 19);
            monitoringLogs.TabIndex = 3;
            monitoringLogs.Text = "Show monitoring";
            monitoringLogs.UseVisualStyleBackColor = true;
            // 
            // uc_logs
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            Controls.Add(monitoringLogs);
            Controls.Add(buttonClear);
            Controls.Add(buttonRefresh);
            Controls.Add(logs);
            Name = "uc_logs";
            Size = new Size(900, 625);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox logs;
        private Button buttonRefresh;
        private Button buttonClear;
        private CheckBox monitoringLogs;
    }
}
