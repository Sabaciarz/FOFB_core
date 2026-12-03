using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FOFB_core
{
    public partial class uc_logs : UserControl
    {


        public uc_logs()
        {
            InitializeComponent();

            this.Load += ButtonRefresh_Click;
        }

        private void ButtonRefresh_Click(object sender, EventArgs e)
        {
            ReadLogs();
        }
        private void ButtonClear_Click(object sender, EventArgs e)
        {
            LogsHandler.Clear();
            ReadLogs();
        }

        private void ReadLogs()
        {
            try
            {
                logs.Text = LogsHandler.Read(monitoringLogs.Checked);
              
                // Rolling to the bottom
                logs.SelectionStart = logs.Text.Length;
                logs.ScrollToCaret();
            }
            catch (Exception ex)
            {
                // Error if logs are blocked by another program/task
                logs.Text = $"[-] ERROR READING LOGS FILE, TRY AGAIN {ex.Message}";
            }
        }
    }
}
