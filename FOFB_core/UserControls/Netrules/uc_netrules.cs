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


    public partial class uc_netrules : UserControl
    {
        private readonly string netrulesFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "netrules.json");
        private netrules_list configContainer = new netrules_list();
        private bool isBinding = false; // Flaga blokująca pętlę zdarzeń przy zmianie wiersza

        public uc_netrules()
        {
            InitializeComponent();
            SetupDataGridView();
            RegisterEvents();

            this.Load += UcNetrules_Load;
        }

        private void SetupDataGridView()
        {
            DGVNetrules.AutoGenerateColumns = false;
            DGVNetrules.Columns.Clear();

            //Printing columns
            DGVNetrules.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "ID", Width = 30, ReadOnly = true });
            DGVNetrules.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Type", HeaderText = "Netrule Type", Width = 150, ReadOnly = true });
            DGVNetrules.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Value", HeaderText = "Trigger Value", Width = 110, ReadOnly = true });
            DGVNetrules.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Within", HeaderText = "Packets Analyzed", Width = 130, ReadOnly = true });
            DGVNetrules.CellFormatting += DGVNetrules_CellFormatting;

        }
        private void DGVNetrules_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Formatting radio to bool type of the cell
            if (DGVNetrules.Columns[e.ColumnIndex].DataPropertyName == "Type" && e.Value != null)
            {
                

                if (e.Value is int netruleType)
                {
                    // Changing int type to string
                    if (netruleType == 1)
                    {
                        e.Value = "Delay";
                    }
                    else if (netruleType == 2)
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
            // Switching labels for different types of netrules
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

            
            DGVNetrules.SelectionChanged += DGVNetrules_SelectionChanged;

            // Automatic changes
            value.TextChanged += UpdateCurrentRow;
            within.TextChanged += UpdateCurrentRow;
        }

        private void UcNetrules_Load(object sender, EventArgs e)
        {
            if (File.Exists(netrulesFilePath))
            {
                try
                {
                    string jsonString = File.ReadAllText(netrulesFilePath);
                    configContainer = JsonSerializer.Deserialize<netrules_list>(jsonString) ?? new netrules_list();
                }
                catch { configContainer = new netrules_list(); }
            }
            else
            {
                configContainer.Rules.Add(new NetruleRowModel { Id = 1, Type = 1, Value = 100, Within = 20 });
            }

            DGVNetrules.DataSource = configContainer.Rules;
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

                var newRow = new NetruleRowModel
                {
                    Id = nextId,
                    Type = type,
                    Value = radioDelay.Checked ? 100.0 : 10.0,
                    Within = 20
                };

            configContainer.Rules.Add(newRow);

        }

        // Removing netrules
        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            if (DGVNetrules.CurrentRow != null && DGVNetrules.CurrentRow.Index >= 0)
            {
                configContainer.Rules.RemoveAt(DGVNetrules.CurrentRow.Index);
                ClearForm();
            }
        }

        // Updating form using data from clicked netrule
        private void DGVNetrules_SelectionChanged(object sender, EventArgs e)
        {
            if (DGVNetrules.CurrentRow == null || DGVNetrules.CurrentRow.Index < 0) return;

            isBinding = true;
            var selectedRow = (NetruleRowModel)DGVNetrules.CurrentRow.DataBoundItem;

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
            if (isBinding || DGVNetrules.CurrentRow == null) return;

            var currentRow = (NetruleRowModel)DGVNetrules.CurrentRow.DataBoundItem;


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

            DGVNetrules.Refresh(); // Refreshing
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
                File.WriteAllText(netrulesFilePath, jsonString);
                MessageBox.Show("All Netrules rules have been saved", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show($"ERROR: {ex.Message}"); }

            LogsHandler.Write("Netrules list updated.");
        }

    }
}
