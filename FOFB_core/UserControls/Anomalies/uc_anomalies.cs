using System;
using System.CodeDom;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Forms;

namespace FOFB_core
{


    public partial class uc_anomalies : UserControl
    {
        private readonly string anomaliesFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "anomalies.json");
        private anomalies_list configContainer = new anomalies_list();
        private bool isBinding = false; // Flaga blokująca pętlę zdarzeń przy zmianie wiersza

        public uc_anomalies()
        {
            InitializeComponent();
            SetupDataGridView();
            RegisterEvents();

            this.Load += UcAnomalies_Load;
        }

        private void SetupDataGridView()
        {
            DGVAnomalies.AutoGenerateColumns = false;
            DGVAnomalies.Columns.Clear();

            //Printing columns
            DGVAnomalies.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "ID", Width = 30, ReadOnly = true });
            DGVAnomalies.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Type", HeaderText = "Anomaly Type", Width = 150, ReadOnly = true });
            DGVAnomalies.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Value", HeaderText = "Trigger Value", Width = 110, ReadOnly = true });
            DGVAnomalies.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Within", HeaderText = "Packets Analyzed", Width = 130, ReadOnly = true });
            DGVAnomalies.CellFormatting += DGVAnomalies_CellFormatting;

        }
        private void DGVAnomalies_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Formatting radio to bool type of the cell
            if (DGVAnomalies.Columns[e.ColumnIndex].DataPropertyName == "Type" && e.Value != null)
            {
                

                if (e.Value is int anomalyType)
                {
                    // Changing int type to string
                    if (anomalyType == 1)
                    {
                        e.Value = "Delay";
                    }
                    else if (anomalyType == 2)
                    {
                        e.Value = "Connection";
                    }
                    else
                    {
                        e.Value = "Unknown"; // Zabezpieczenie, gdyby wpadła inna liczba
                    }

                    e.FormattingApplied = true;
                }
            }
        }

        private void RegisterEvents()
        {
            // Switching labels for different types of anomalies
            radioDelay.CheckedChanged += (s, e) =>
            {
                if (radioDelay.Checked)
                {
                    labelValue.Text = "Maximum delay [ms]";
                }
            };
            radioPacketLoss.CheckedChanged += (s, e) =>
            {
                if (radioPacketLoss.Checked)
                {
                    labelValue.Text = "Online time [%]";

                }
            };

            
            DGVAnomalies.SelectionChanged += DgvAnomalies_SelectionChanged;

            // Automatic changes
            value.TextChanged += UpdateCurrentRow;
            within.TextChanged += UpdateCurrentRow;
        }

        private void UcAnomalies_Load(object sender, EventArgs e)
        {
            if (File.Exists(anomaliesFilePath))
            {
                try
                {
                    string jsonString = File.ReadAllText(anomaliesFilePath);
                    configContainer = JsonSerializer.Deserialize<anomalies_list>(jsonString) ?? new anomalies_list();
                }
                catch { configContainer = new anomalies_list(); }
            }
            else
            {
                configContainer.Rules.Add(new AnomalyRowModel { Id = 1, Type = 1, Value = 100, Within = 20 });
            }

            DGVAnomalies.DataSource = configContainer.Rules;
        }

        // Adding new rule
        private void ButtonAdd_Click(object sender, EventArgs e)
        {

            // ID generation
            int nextId = configContainer.Rules.Any() ? configContainer.Rules.Max(r => r.Id) + 1 : 1;
            int type;
            if (radioDelay.Checked)
            {
                type = 1;
            }
            else
            {
                type = 2;
            }

                var newRow = new AnomalyRowModel
                {
                    Id = nextId,
                    Type = type,
                    Value = radioDelay.Checked ? 100.0 : 10.0,
                    Within = 20
                };

            configContainer.Rules.Add(newRow);

            // Select new
            //DGVAnomalies.ClearSelection();
            //DGVAnomalies.Rows[DGVAnomalies.Rows.Count - 1].Selected = true;
        }

        // Removing anomalies
        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            if (DGVAnomalies.CurrentRow != null && DGVAnomalies.CurrentRow.Index >= 0)
            {
                configContainer.Rules.RemoveAt(DGVAnomalies.CurrentRow.Index);
                ClearForm();
            }
        }

        // Updating form using data from clicked anomaly
        private void DgvAnomalies_SelectionChanged(object sender, EventArgs e)
        {
            if (DGVAnomalies.CurrentRow == null || DGVAnomalies.CurrentRow.Index < 0) return;

            isBinding = true;
            var selectedRow = (AnomalyRowModel)DGVAnomalies.CurrentRow.DataBoundItem;

            within.Text = selectedRow.Within.ToString();

            if (selectedRow.Type == 1)
            {
                radioDelay.Checked = true;
                value.Text = selectedRow.Value.ToString();
                labelValue.Text = "Maximum delay [ms]";
            }
            else
            {
                radioPacketLoss.Checked = true;
                value.Text = selectedRow.Value.ToString();
                labelValue.Text = "Online time [%]";
            }
            isBinding = false;
        }

        // Updating rows
        private void UpdateCurrentRow(object sender, EventArgs e)
        {
            if (isBinding || DGVAnomalies.CurrentRow == null) return;

            var currentRow = (AnomalyRowModel)DGVAnomalies.CurrentRow.DataBoundItem;


            if (currentRow.Type == 1)
            {
                radioDelay.Checked = true;
            }
            else radioDelay.Checked = false;

            if (radioDelay.Checked && double.TryParse(value.Text, out double delay))
                currentRow.Value = delay;
            else if (radioPacketLoss.Checked && double.TryParse(value.Text, out double loss))
                currentRow.Value = loss;

            if (int.TryParse(within.Text, out int packets))
                currentRow.Within = packets;

            DGVAnomalies.Refresh(); // Refreshing
        }

        private void ClearForm()
        {
            value.Clear();
            within.Text = "20";
        }

        // Saving to file
        private void ButtonSave_Click(object sender, EventArgs e)
        {
            

            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string jsonString = JsonSerializer.Serialize(configContainer, options);
                File.WriteAllText(anomaliesFilePath, jsonString);
                MessageBox.Show("All anomaly rules have been saved", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show($"ERROR: {ex.Message}"); }

            LogsHandler.Write("Anomalies list updated.");
        }

    }
}
