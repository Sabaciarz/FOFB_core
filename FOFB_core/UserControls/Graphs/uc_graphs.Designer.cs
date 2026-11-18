namespace FOFB_core
{
    partial class uc_graphs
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
            plotDelay = new ScottPlot.WinForms.FormsPlot();
            plotConnection = new ScottPlot.WinForms.FormsPlot();
            plotActiveLink = new ScottPlot.WinForms.FormsPlot();
            SuspendLayout();
            // 
            // plotDelay
            // 
            plotDelay.Location = new Point(25, 22);
            plotDelay.Name = "plotDelay";
            plotDelay.Size = new Size(405, 196);
            plotDelay.TabIndex = 0;
            // 
            // plotLoss
            // 
            plotConnection.Location = new Point(458, 22);
            plotConnection.Name = "plotConnection";
            plotConnection.Size = new Size(405, 196);
            plotConnection.TabIndex = 1;
            // 
            // plotActiveLink
            // 
            plotActiveLink.Location = new Point(25, 251);
            plotActiveLink.Name = "plotActiveLink";
            plotActiveLink.Size = new Size(405, 196);
            plotActiveLink.TabIndex = 2;
            // 
            // uc_graphs
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            Controls.Add(plotActiveLink);
            Controls.Add(plotConnection);
            Controls.Add(plotDelay);
            Name = "uc_graphs";
            Size = new Size(900, 625);
            ResumeLayout(false);
        }

        #endregion

        private ScottPlot.WinForms.FormsPlot plotDelay;
        private ScottPlot.WinForms.FormsPlot plotConnection;
        private ScottPlot.WinForms.FormsPlot plotActiveLink;
    }
}
