using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Net.NetworkInformation;

namespace FOFB_core
{
    public partial class uc_config : UserControl
    {

        public uc_config()
        {
            InitializeComponent();
            RegisterEvents();

            this.Load += uc_config_Load;
        }

        private void RegisterEvents()
        {

            radioMLPhysical.CheckedChanged += (s, e) =>
            {
                if (radioMLPhysical.Checked) { ssid1.Enabled = false; ssid1.Text = ""; linkname1.Text = ""; }
            };
            radioMLWifi.CheckedChanged += (s, e) =>
            {
                if (radioMLWifi.Checked) { ssid1.Enabled = true; linkname1.Text = "Wi-Fi"; }
            };
            radioBLPhysical.CheckedChanged += (s, e) =>
            {
                if (radioBLPhysical.Checked) { ssid2.Enabled = false; ssid2.Text = ""; linkname2.Text = ""; }
            };
            radioBLWifi.CheckedChanged += (s, e) =>
            {
                if (radioBLWifi.Checked) { ssid2.Enabled = true; linkname2.Text = "Wi-Fi"; }
            };


        }


        // LOAD DATA
        private void uc_config_Load(object sender, EventArgs e)
        {
            AppConfig currentConfig = AppConfig.currentConfig;

            // IPs
            ip1.Text = currentConfig.PingIp1;
            ip2.Text = currentConfig.PingIp2;
            ip3.Text = currentConfig.PingIp3;

            // Main Link
            if (currentConfig.MlType) radioMLWifi.Checked = true; else radioMLPhysical.Checked = true;
            linkname1.Text = currentConfig.MlName;
            ssid1.Text = currentConfig.MlSsid;

            // Backup Link
            if (currentConfig.BlType) radioBLWifi.Checked = true; else radioBLPhysical.Checked = true;
            linkname2.Text = currentConfig.BlName;
            ssid2.Text = currentConfig.BlSsid;

            //Pinging
            timeout.Text = currentConfig.Timeout.ToString();


            //Clock
            defaultTime.Text = currentConfig.ClockStartTime.ToString();
            incrementTime.Text = currentConfig.ClockIncrementTime.ToString();
            maxTime.Text = currentConfig.ClockMaxTime.ToString();
            blockTime.Text = currentConfig.ClockGlobalBlockTime.ToString();



            //Mode


            //No admin
            if (!AppConfig.admin)
            {
                radioModeFailback.Enabled = false;
                radioModeFailover.Enabled = false;
                radioModeMonitor.Checked = true;
            }
            else
            {//Mode
                if (currentConfig.Failback == false && currentConfig.Failover == false)
                {
                    radioModeMonitor.Checked = true;
                }
                else if (currentConfig.Failback == false && currentConfig.Failover == true)
                {
                    radioModeFailover.Checked = true;
                }
                else
                {
                    radioModeFailback.Checked = true;
                }
            }
        }

        // SAVE DATA
        private void ButtonSave_Click(object sender, EventArgs e)
        {
            AppConfig currentConfig = AppConfig.currentConfig;

            if (int.TryParse(timeout.Text, out int parsedTimeout) &&
                int.TryParse(defaultTime.Text, out int parsedStartTime) &&
                int.TryParse(incrementTime.Text, out int parsedIncrementTime) &&
                int.TryParse(maxTime.Text, out int parsedMaxTime) &&
                int.TryParse(blockTime.Text, out int parsedBlockTime))
            {
                currentConfig.Timeout = parsedTimeout;
                currentConfig.ClockStartTime = parsedStartTime;
                currentConfig.ClockIncrementTime = parsedIncrementTime;
                currentConfig.ClockMaxTime = parsedMaxTime;
                currentConfig.ClockGlobalBlockTime = parsedBlockTime;
            }
            else
            {
                MessageBox.Show("Invalid values for timeout or failback", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentConfig.PingIp1 = ip1.Text;
            currentConfig.PingIp2 = ip2.Text;
            currentConfig.PingIp3 = ip3.Text;

            currentConfig.MlType = radioMLWifi.Checked; // 0 = physical, 1 = wifi
            currentConfig.MlName = linkname1.Text;
            currentConfig.MlSsid = ssid1.Text;

            currentConfig.BlType = radioBLWifi.Checked; // 0 = physical, 1 = wifi
            currentConfig.BlName = linkname2.Text;
            currentConfig.BlSsid = ssid2.Text;





            if (radioModeMonitor.Checked)
            {
                currentConfig.Failback = false;
                currentConfig.Failover = false;
            }
            else if (radioModeFailover.Checked)
            {
                currentConfig.Failback = false;
                currentConfig.Failover = true;
            }
            else
            {
                currentConfig.Failback = true;
                currentConfig.Failover = true;
            }

            if (AppConfig.SaveConfig())
            {
                MessageBox.Show("Configuratien updated", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LogsHandler.Write("Configuration updated.");
            }
        }

        // TEST SWITCH
        private void ButtonTest_Click(object sender, EventArgs a)
        {
            if (AppConfig.activeLink == 1)
            {
                NetworkManager.SwitchNetwork(2);
            }
            else
            {
                NetworkManager.SwitchNetwork(1);
            }
            string active = null;
            if (AppConfig.activeLink == 1)
            {
                active = "Main";
            }
            else if (AppConfig.activeLink == 2)
            {
                active = "Backup";
            }

            MessageBox.Show($"Switched active link. Currently active: {active}", "TEST", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LogsHandler.Write($"CONFIG - Test. Switched to: {active}");
        }

    }
}
